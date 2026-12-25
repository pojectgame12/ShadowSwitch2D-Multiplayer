using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Unity.Services.Authentication;
using Unity.Services.CloudSave;
using Unity.Services.CloudSave.Models;
using Unity.Services.Core;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace ShadowHomework8
{
    /// <summary>
    /// A persistent account panel. Guest play is supported, but never uploaded.
    /// Progress is checkpointed at the end of an attempt, not during gameplay.
    /// </summary>
    public sealed class CloudAccount : MonoBehaviour
    {
        private const int UsernameLimit = 20;
        private const int PasswordLimit = 30;
        private const int MinimumUsername = 3;
        private const int MinimumPassword = 8;
        private const float ReferenceWidth = 1280f;
        private const float ReferenceHeight = 720f;
        private const float ReferencePanelWidth = 700f;
        private const float ReferencePanelHeight = 480f;
        private const float Margin = 20f;
        private const float SmallButtonWidth = 255f;
        private const float SmallButtonHeight = 42f;
        private const int FrontDepth = -100;
        private const int NoActiveMission = -1;
        private static readonly string[] MissionNames = { "Tutorial", "Easy", "Medium", "Hard" };

        private static CloudAccount instance;
        private CloudProgressData progress;
        private CloudAttempt activeAttempt;
        private float runStarted;
        private string accountId = "";
        private string username = "";
        private string password = "";
        private string status = "Guest - sign in to save progress.";
        private bool dialog;
        private bool authenticating;
        private bool saving;
        private int revision;
        private int savedRevision;

        public static bool DialogOpen => instance != null && instance.dialog;
        public static string LocalCampaignScope => instance != null && instance.progress != null &&
            !string.IsNullOrEmpty(instance.accountId) ? instance.accountId : "guest";
        private bool IsReady => progress != null && !string.IsNullOrEmpty(accountId) &&
            UnityServices.State == ServicesInitializationState.Initialized &&
            AuthenticationService.Instance.IsSignedIn &&
            AuthenticationService.Instance.PlayerId == accountId;
        private bool HasUnsavedData => revision != savedRevision;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
        private static void Bootstrap()
        {
            if (instance != null)
            {
                return;
            }

            GameObject root = new GameObject("Homework8 Cloud Account");
            DontDestroyOnLoad(root);
            instance = root.AddComponent<CloudAccount>();
        }

        private void OnEnable()
        {
            SceneManager.activeSceneChanged += SceneChanged;
        }

        private void OnDisable()
        {
            SceneManager.activeSceneChanged -= SceneChanged;
        }

        private void OnDestroy()
        {
            if (instance == this)
            {
                instance = null;
            }
        }

        private void SceneChanged(Scene oldScene, Scene newScene)
        {
            dialog = false;
            password = "";
            // Normal result transitions have already called Finish. A scene reload or
            // menu exit without a result is an abandoned attempt, not a loss or win.
            if (activeAttempt != null)
            {
                Finish(CloudProgressData.Abandoned);
            }
        }

        public static void Begin(int mission, string profile, int required, float energy, int seed)
        {
            if (instance == null || !instance.IsReady || instance.authenticating ||
                mission <= NoActiveMission || mission >= CloudProgressData.MissionCount)
            {
                return;
            }

            Finish(CloudProgressData.Abandoned);
            instance.activeAttempt = new CloudAttempt
            {
                id = Guid.NewGuid().ToString("N"),
                missionIndex = mission,
                mission = MissionNames[mission],
                profile = profile,
                build = Application.version,
                required = required,
                seed = seed,
                minimumEnergy = energy,
                finalEnergy = energy
            };
            instance.runStarted = Time.time;
        }

        public static void Observe(int crystals, int recoveries, float energy)
        {
            if (instance == null || instance.activeAttempt == null)
            {
                return;
            }

            CloudAttempt run = instance.activeAttempt;
            run.crystals = crystals;
            run.recoveries = recoveries;
            if (energy >= 0f)
            {
                run.minimumEnergy = Mathf.Min(run.minimumEnergy, energy);
                run.finalEnergy = energy;
            }

            run.seconds = Mathf.Max(0f, Time.time - instance.runStarted);
        }

        public static void BridgeActivated()
        {
            if (instance != null && instance.activeAttempt != null)
            {
                instance.activeAttempt.bridgeActivations++;
            }
        }

        public static void Finish(string outcome)
        {
            if (instance == null || instance.activeAttempt == null)
            {
                return;
            }

            CloudAttempt run = instance.activeAttempt;
            instance.activeAttempt = null;
            if (instance.progress == null)
            {
                return;
            }

            run.seconds = Mathf.Max(0f, Time.time - instance.runStarted);
            run.outcome = outcome;
            run.finishedUtc = DateTime.UtcNow.ToString("o");
            instance.progress.Add(run);
            instance.revision++;
            _ = instance.SavePendingAsync();
        }

        private async Task LoginAsync(bool createAccount)
        {
            if (authenticating || saving || HasUnsavedData || IsReady)
            {
                return;
            }

            string user = username.Trim();
            string secret = password;
            if (user.Length < MinimumUsername || user.Length > UsernameLimit ||
                secret.Length < MinimumPassword || secret.Length > PasswordLimit)
            {
                status = "Use 3-20 username characters and 8-30 password characters.";
                return;
            }

            authenticating = true;
            password = "";
            status = createAccount ? "Creating account..." : "Signing in...";
            progress = null;
            accountId = "";
            try
            {
                if (UnityServices.State != ServicesInitializationState.Initialized)
                {
                    await UnityServices.InitializeAsync();
                }

                // Explicit account selection: never silently reuse another player's session.
                if (AuthenticationService.Instance.IsSignedIn)
                {
                    AuthenticationService.Instance.SignOut(true);
                }
                else if (AuthenticationService.Instance.SessionTokenExists)
                {
                    AuthenticationService.Instance.ClearSessionToken();
                }

                if (createAccount)
                {
                    await AuthenticationService.Instance.SignUpWithUsernamePasswordAsync(user, secret);
                }
                else
                {
                    await AuthenticationService.Instance.SignInWithUsernamePasswordAsync(user, secret);
                }

                string newAccount = AuthenticationService.Instance.PlayerId;
                var loaded = await CloudSaveService.Instance.Data.Player.LoadAsync(
                    new HashSet<string> { Homework8Game.SaveKey });
                CloudProgressData restored = new CloudProgressData();
                if (loaded.TryGetValue(Homework8Game.SaveKey, out var item))
                {
                    restored = JsonUtility.FromJson<CloudProgressData>(item.Value.GetAs<string>());
                    if (restored == null || !restored.IsValid())
                    {
                        throw new InvalidOperationException("Invalid progress record.");
                    }
                }

                // Do not mark ready until loading succeeds. A failed read must never
                // be mistaken for a new player, which could overwrite existing saves.
                progress = restored;
                accountId = newAccount;
                revision = 0;
                savedRevision = 0;
                status = (createAccount ? "Account created. " : "Signed in. ") +
                    "Cloud progress loaded.";
            }
            catch (Exception)
            {
                progress = null;
                accountId = "";
                if (UnityServices.State == ServicesInitializationState.Initialized)
                {
                    if (AuthenticationService.Instance.IsSignedIn)
                    {
                        AuthenticationService.Instance.SignOut(true);
                    }
                    else if (AuthenticationService.Instance.SessionTokenExists)
                    {
                        AuthenticationService.Instance.ClearSessionToken();
                    }
                }

                status = "Account or cloud load failed. Check credentials, project and network. " +
                    "If account creation succeeded, try Sign in.";
            }
            finally
            {
                secret = "";
                authenticating = false;
            }
        }

        private async Task ReconnectAsync()
        {
            if (authenticating || saving || progress == null || IsReady)
            {
                return;
            }

            string secret = password;
            if (secret.Length < MinimumPassword)
            {
                status = "Enter the original account password to reconnect.";
                return;
            }

            string expectedPlayerId = accountId;
            authenticating = true;
            password = "";
            status = "Reconnecting to the original account...";
            try
            {
                if (AuthenticationService.Instance.IsSignedIn)
                {
                    AuthenticationService.Instance.SignOut(true);
                }
                else if (AuthenticationService.Instance.SessionTokenExists)
                {
                    AuthenticationService.Instance.ClearSessionToken();
                }

                await AuthenticationService.Instance.SignInWithUsernamePasswordAsync(username.Trim(), secret);
                if (AuthenticationService.Instance.PlayerId != expectedPlayerId)
                {
                    AuthenticationService.Instance.SignOut(true);
                    status = "Account mismatch. Pending progress was not uploaded.";
                    return;
                }

                status = "Reconnected. Retry pending cloud save if needed.";
            }
            catch (Exception)
            {
                status = "Reconnect failed. Pending progress remains in memory.";
            }
            finally
            {
                secret = "";
                authenticating = false;
            }
        }

        private async Task SavePendingAsync()
        {
            if (saving || authenticating || !HasUnsavedData)
            {
                return;
            }

            if (!IsReady)
            {
                status = "Progress pending - account is disconnected. Do not close the game.";
                return;
            }

            saving = true;
            try
            {
                while (HasUnsavedData)
                {
                    if (!IsReady)
                    {
                        throw new InvalidOperationException("Account disconnected.");
                    }

                    status = "Saving progress...";
                    int snapshotRevision = revision;
                    string snapshot = JsonUtility.ToJson(progress);
                    await CloudSaveService.Instance.Data.Player.SaveAsync(
                        new Dictionary<string, object> { { Homework8Game.SaveKey, snapshot } });
                    savedRevision = snapshotRevision;
                }

                status = "Cloud saved successfully.";
            }
            catch (Exception)
            {
                status = "Save failed - progress is pending. Return to menu and retry save.";
            }
            finally
            {
                saving = false;
            }
        }

        private void SignOut()
        {
            if (authenticating || saving || HasUnsavedData)
            {
                return;
            }

            if (UnityServices.State == ServicesInitializationState.Initialized)
            {
                if (AuthenticationService.Instance.IsSignedIn)
                {
                    AuthenticationService.Instance.SignOut(true);
                }
                else if (AuthenticationService.Instance.SessionTokenExists)
                {
                    AuthenticationService.Instance.ClearSessionToken();
                }
            }

            progress = null;
            activeAttempt = null;
            accountId = "";
            username = "";
            password = "";
            status = "Signed out. Guest play will not be uploaded.";
        }

        private void OnGUI()
        {
            if (!dialog && !Homework8Game.MenuAvailable())
            {
                return;
            }

            int previousDepth = GUI.depth;
            Matrix4x4 previousMatrix = GUI.matrix;
            bool previousEnabled = GUI.enabled;
            float scale = Mathf.Min(Screen.width / ReferenceWidth, Screen.height / ReferenceHeight);
            GUI.matrix = Matrix4x4.TRS(new Vector3((Screen.width - ReferenceWidth * scale) / 2f,
                (Screen.height - ReferenceHeight * scale) / 2f, 0f), Quaternion.identity,
                new Vector3(scale, scale, 1f));
            GUI.depth = FrontDepth;
            if (!dialog)
            {
                if (GUI.Button(new Rect(Margin, Margin, SmallButtonWidth, SmallButtonHeight),
                    IsReady ? "Cloud account / progress" : "Cloud sign in / sign up"))
                {
                    dialog = true;
                }

                if (IsReady)
                {
                    GUI.Box(new Rect(Margin, Margin + SmallButtonHeight, SmallButtonWidth, SmallButtonHeight),
                        HasUnsavedData ? "Save pending" : "Cloud player");
                }
            }
            else
            {
                DrawDialog();
            }

            GUI.enabled = previousEnabled;
            GUI.matrix = previousMatrix;
            GUI.depth = previousDepth;
        }

        private void DrawDialog()
        {
            GUI.Box(new Rect(0f, 0f, ReferenceWidth, ReferenceHeight), "");
            Rect panel = new Rect((ReferenceWidth - ReferencePanelWidth) / 2f,
                (ReferenceHeight - ReferencePanelHeight) / 2f, ReferencePanelWidth, ReferencePanelHeight);
            GUILayout.BeginArea(panel, GUI.skin.box);
            GUILayout.Label(Homework8Game.Title + " | Unity Cloud");
            GUILayout.Label(status, GUI.skin.box);
            GUILayout.Space(Margin);

            if (progress == null)
            {
                GUILayout.Label("Username");
                GUI.enabled = !authenticating;
                username = GUILayout.TextField(username, UsernameLimit);
                GUILayout.Label("Password (use a unique test password)");
                password = GUILayout.PasswordField(password, '*', PasswordLimit);
                GUILayout.Label("3-20 username characters. Password: 8-30, uppercase, lowercase, digit and symbol.");
                if (GUILayout.Button("Sign up"))
                {
                    _ = LoginAsync(true);
                }

                if (GUILayout.Button("Sign in"))
                {
                    _ = LoginAsync(false);
                }

                GUI.enabled = !authenticating;
                if (GUILayout.Button("Play as guest / close"))
                {
                    dialog = false;
                    password = "";
                }
            }
            else
            {
                GUILayout.Label("Player ID: " + accountId);
                GUILayout.Label("Recorded attempts: " + progress.totalAttempts);
                for (int i = 0; i < CloudProgressData.MissionCount; i++)
                {
                    GUILayout.Label(MissionNames[i] + ": " + (progress.completed[i]
                        ? "Completed | best " + progress.bestSeconds[i].ToString("0.0") + " s"
                        : "Not completed"));
                }

                if (!IsReady)
                {
                    GUI.enabled = !authenticating && !saving;
                    GUILayout.Label("Reconnect to " + username.Trim());
                    password = GUILayout.PasswordField(password, '*', PasswordLimit);
                    if (GUILayout.Button("Reconnect original account"))
                    {
                        _ = ReconnectAsync();
                    }
                }

                GUI.enabled = IsReady && !saving && !authenticating && !HasUnsavedData;
                if (GUILayout.Button("Continue: " + MissionNames[progress.NextMission()]))
                {
                    dialog = false;
                    Homework8Game.Resume(progress.NextMission());
                }

                GUI.enabled = !saving && !authenticating && HasUnsavedData && IsReady;
                if (GUILayout.Button("Retry pending cloud save"))
                {
                    _ = SavePendingAsync();
                }

                GUI.enabled = !saving && !authenticating && !HasUnsavedData;
                if (GUILayout.Button("Sign out"))
                {
                    SignOut();
                }

                GUI.enabled = !authenticating;
                if (GUILayout.Button("Close account panel"))
                {
                    dialog = false;
                }
            }

            GUI.enabled = true;
            GUILayout.EndArea();
        }
    }
}
