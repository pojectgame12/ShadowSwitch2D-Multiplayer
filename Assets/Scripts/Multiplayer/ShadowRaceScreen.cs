using System;
using UnityEngine;
using UnityEngine.SceneManagement;
#if SHADOW_FUSION
using System.Collections.Generic;
using System.Threading.Tasks;
using Fusion;
#endif

/// <summary>Dedicated race screen; creates one fresh Fusion runner per room attempt.</summary>
public sealed class ShadowRaceScreen : MonoBehaviour
{
    private const float CanvasWidth = ShadowGameTuning.ReferenceScreenWidth;
    private const float CanvasHeight = ShadowGameTuning.ReferenceScreenHeight;
    private const int OverlayDepth = -50;
    private static readonly Color Teal = new Color(0.4f, 0.94f, 0.9f);
    private static readonly Color Pink = new Color(1f, 0.45f, 0.85f);

    public static ShadowRaceScreen Instance { get; private set; }
    public PlayerController LocalPlayer { get; private set; }

    private string code = "";
    private string message = "Create a room, then share its code with one friend.";
    private bool connecting;
    private bool connected;
    private bool leaving;
    private bool aborted;
    private bool hadTwoPlayers;

#if SHADOW_FUSION
    private NetworkRunner runner;
    private GameObject runnerObject;
    private readonly List<ShadowRacePeer> peers = new List<ShadowRacePeer>();
    private ShadowRacePeer coordinator;
    private ShadowRacePeer opponent;
    private bool storedResult;
    private string storedResultTitle;
    private string storedRivalStatus;
    private int storedRemainingTime;
    private TouchScreenKeyboard roomKeyboard;
#endif

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
    private static void RegisterSceneHook()
    {
        SceneManager.sceneLoaded -= SceneLoaded;
        SceneManager.sceneLoaded += SceneLoaded;
    }

    private static void SceneLoaded(Scene scene, LoadSceneMode mode)
    {
        if (scene.name != ShadowRaceLocal.SceneName) return;
        new GameObject("Shadow Race Multiplayer").AddComponent<ShadowRaceScreen>();
    }

    private void Awake()
    {
        Instance = this;
        ShadowRaceLocal.Reset();
        GameEvents.StatusMessage += ShowStatus;
    }

    private void ShowStatus(string text)
    {
        if (!aborted) message = text;
    }

    private void OnDestroy()
    {
        GameEvents.StatusMessage -= ShowStatus;
#if SHADOW_FUSION
        if (roomKeyboard != null) roomKeyboard.active = false;
#endif
        if (Instance == this) Instance = null;
#if SHADOW_FUSION
        if (runner != null && runner.IsRunning && !leaving) _ = runner.Shutdown();
#endif
    }

    private void Update()
    {
        if (LocalPlayer == null) LocalPlayer = FindFirstObjectByType<PlayerController>();
#if SHADOW_FUSION
        if (roomKeyboard != null && roomKeyboard.status != TouchScreenKeyboard.Status.Visible)
        {
            if (roomKeyboard.status == TouchScreenKeyboard.Status.Done)
            {
                string entered = ShadowRaceLocal.NormalizeCode(roomKeyboard.text);
                code = entered.Length > ShadowRaceLocal.CodeLength
                    ? entered.Substring(0, ShadowRaceLocal.CodeLength) : entered;
            }
            roomKeyboard = null;
        }
        if (!connected || leaving || aborted || storedResult) return;
        if (runner == null || !runner.IsRunning)
        {
            Abort("Connection lost. Leave and create or join a new room.");
            return;
        }
        int count = PlayerCount;
        if (count == ShadowRaceLocal.Capacity) hadTwoPlayers = true;
        if (hadTwoPlayers && count < ShadowRaceLocal.Capacity)
        {
            if (coordinator != null && coordinator.Phase == (int)ShadowRacePeer.MatchPhase.Resolved)
                StoreResult();
            else Abort("The other player left. This race is cancelled.");
            return;
        }
        if (coordinator == null) return;
        ShadowRacePeer.MatchPhase phase = (ShadowRacePeer.MatchPhase)coordinator.Phase;
        if (phase == ShadowRacePeer.MatchPhase.Countdown)
        {
            float seconds = coordinator.StartClock.RemainingTime(runner) ?? 0f;
            message = "Race starts in " + Mathf.Max(0, Mathf.CeilToInt(seconds));
            if (seconds <= 0f && ShadowRaceLocal.State == ShadowRaceLocal.Outcome.Waiting)
            {
                ShadowRaceLocal.Begin();
                message = "Go! Aim the lamp, collect a crystal and reach the exit.";
            }
        }
        else if (phase == ShadowRacePeer.MatchPhase.Running && ShadowRaceLocal.State == ShadowRaceLocal.Outcome.Waiting)
        {
            ShadowRaceLocal.Begin();
            message = "Go! Aim the lamp, collect a crystal and reach the exit.";
        }
        else if (phase == ShadowRacePeer.MatchPhase.Resolved)
        {
            StoreResult();
        }
#endif
    }

    private void Abort(string reason)
    {
        aborted = true;
        message = reason;
        ShadowRaceLocal.Cancel();
    }

#if SHADOW_FUSION
    public int PlayerCount
    {
        get
        {
            if (runner == null || !runner.IsRunning) return 0;
            int count = 0;
            foreach (PlayerRef player in runner.ActivePlayers) count++;
            return count;
        }
    }

    public void Register(ShadowRacePeer peer)
    {
        if (!peers.Contains(peer)) peers.Add(peer);
    }

    public void Unregister(ShadowRacePeer peer)
    {
        peers.Remove(peer);
        if (peer == opponent) opponent = null;
        if (peer == coordinator) coordinator = null;
    }

    public ShadowRacePeer Opponent(ShadowRacePeer own)
    {
        foreach (ShadowRacePeer peer in peers)
            if (peer != null && peer != own) return peer;
        return null;
    }

    private void LateUpdate()
    {
        if (!connected || aborted || leaving || storedResult) return;
        foreach (ShadowRacePeer peer in peers)
        {
            if (peer == null) continue;
            if (!peer.Object.HasStateAuthority) opponent = peer;
            if (peer.Coordinator) coordinator = peer;
        }
    }

    private async Task Connect(bool create)
    {
        if (connecting || connected || leaving) return;
        GameObject prefab = Resources.Load<GameObject>(ShadowRaceLocal.PeerResource);
        if (prefab == null)
        {
            message = "Missing network prefab. Run Shadow Switch > Multiplayer > Generate network prefab.";
            return;
        }

        code = create
            ? Guid.NewGuid().ToString("N").Substring(0, ShadowRaceLocal.CodeLength).ToUpperInvariant()
            : ShadowRaceLocal.NormalizeCode(code);
        if (!ShadowRaceLocal.ValidCode(code))
        {
            message = "Enter the six-character room code.";
            return;
        }

        connecting = true;
        message = create ? "Creating room..." : "Joining room...";
        runnerObject = new GameObject("Fusion Race Runner");
        runner = runnerObject.AddComponent<NetworkRunner>();
        runnerObject.AddComponent<NetworkSceneManagerDefault>();
        try
        {
            StartGameResult result = await runner.StartGame(new StartGameArgs
            {
                GameMode = GameMode.Shared,
                SessionName = ShadowRaceLocal.RoomPrefix + code,
                PlayerCount = ShadowRaceLocal.Capacity,
                IsVisible = false,
                EnableClientSessionCreation = create,
                SceneManager = runnerObject.GetComponent<NetworkSceneManagerDefault>()
            });
            if (!result.Ok)
            {
                message = "Could not connect: " + result.ShutdownReason;
                await DisposeRunner();
                return;
            }
            // Only the local peer spawns its own authoritative state object.
            NetworkObject obj = runner.Spawn(prefab, Vector3.zero, Quaternion.identity);
            if (obj == null)
            {
                message = "Could not spawn the race avatar. Check the Fusion object table.";
                await DisposeRunner();
                return;
            }
            runner.SetPlayerObject(runner.LocalPlayer, obj);
            connected = true;
            message = "Waiting for both players. Share code " + code;
        }
        catch (Exception exception)
        {
            message = "Connection failed: " + exception.Message;
            await DisposeRunner();
        }
        finally
        {
            connecting = false;
        }
    }

    private async Task DisposeRunner()
    {
        try
        {
            if (runner != null && runner.IsRunning) await runner.Shutdown();
        }
        catch (Exception exception)
        {
            Debug.LogWarning("Photon shutdown: " + exception.Message);
        }
        finally
        {
            if (runnerObject != null) Destroy(runnerObject);
            runner = null;
            runnerObject = null;
            peers.Clear();
            coordinator = null;
            opponent = null;
            connected = false;
        }
    }

    private async void Leave()
    {
        if (connecting || leaving) return;
        leaving = true;
        ShadowRaceLocal.Cancel();
        await DisposeRunner();
        SceneManager.LoadScene("MainMenu");
    }

    private bool Resolved => storedResult;

    private void StoreResult()
    {
        ShadowRaceLocal.Decision decision = (ShadowRaceLocal.Decision)coordinator.Result;
        bool isCoordinator = coordinator.Object.HasStateAuthority;
        bool won = (decision == ShadowRaceLocal.Decision.CoordinatorWins && isCoordinator) ||
            (decision == ShadowRaceLocal.Decision.OpponentWins && !isCoordinator);
        storedResultTitle = decision == ShadowRaceLocal.Decision.Draw ? "DRAW" : won ? "YOU WIN!" : "YOU LOSE";
        string rivalResult = decision == ShadowRaceLocal.Decision.Draw ? "Draw" : won ? "Lost" : "Won";
        storedRivalStatus = opponent == null
            ? "Rival: " + rivalResult
            : "Rival: " + opponent.Crystals + "/" + GameSession.Instance.RequiredCrystals +
                " crystals | light " + Mathf.RoundToInt(opponent.Energy) + "% | " + rivalResult;
        storedRemainingTime = Mathf.CeilToInt(GameSession.Instance.TimeRemaining);
        storedResult = true;
        ShadowRaceLocal.Cancel();
    }

    private string RivalStatus()
    {
        if (storedResult) return storedRivalStatus;
        if (opponent == null) return "Rival: waiting";
        return "Rival: " + opponent.Crystals + "/" + GameSession.Instance.RequiredCrystals +
            " crystals | light " + Mathf.RoundToInt(opponent.Energy) + "% | " +
            ((ShadowRaceLocal.Outcome)opponent.LocalResult).ToString();
    }
#else
    private void Leave()
    {
        SceneManager.LoadScene("MainMenu");
    }
#endif

    private void OnGUI()
    {
        float scale = Mathf.Min(Screen.width / CanvasWidth, Screen.height / CanvasHeight);
        Matrix4x4 previous = GUI.matrix;
        int depth = GUI.depth;
        GUI.matrix = Matrix4x4.TRS(new Vector3((Screen.width - CanvasWidth * scale) / 2f,
            (Screen.height - CanvasHeight * scale) / 2f, 0f), Quaternion.identity, Vector3.one * scale);
        GUI.depth = OverlayDepth;
        GUIStyle title = new GUIStyle(GUI.skin.label)
        {
            fontSize = 38,
            fontStyle = FontStyle.Bold,
            alignment = TextAnchor.MiddleCenter
        };
        title.normal.textColor = Teal;
        GUIStyle hudTitle = new GUIStyle(title) { fontSize = 27 };
        GUIStyle body = new GUIStyle(GUI.skin.label)
        {
            fontSize = 22,
            alignment = TextAnchor.MiddleCenter,
            wordWrap = true
        };
        body.normal.textColor = Color.white;
        GUIStyle button = new GUIStyle(GUI.skin.button) { fontSize = 22, fontStyle = FontStyle.Bold };
        GUIStyle field = new GUIStyle(GUI.skin.textField) { fontSize = 26, alignment = TextAnchor.MiddleCenter };

#if SHADOW_FUSION
        if (connected)
        {
            bool resolved = Resolved;
            bool waiting = ShadowRaceLocal.State == ShadowRaceLocal.Outcome.Waiting;
            GUI.Box(new Rect(18, 14, 1244, 95), "");
            GUI.Label(new Rect(35, 16, 400, 42), "SHADOW SWITCH | RACE", hudTitle);
            GUI.Label(new Rect(455, 17, 500, 39), "ROOM " + code + " | " + PlayerCount + "/" + ShadowRaceLocal.Capacity + " players", body);
            if (GUI.Button(new Rect(950, 23, 100, 38), "COPY", button)) GUIUtility.systemCopyBuffer = code;
            if (GUI.Button(new Rect(1060, 23, 185, 38), "LEAVE", button)) Leave();
            GameSession session = GameSession.Instance;
            GUI.Label(new Rect(25, 62, 610, 40), waiting ? "Waiting to start" :
                "You: " + session.crystalsCollected + "/" + session.RequiredCrystals + " crystals | light " +
                Mathf.RoundToInt(LampController.Instance == null ? 0f : LampController.Instance.Energy) +
                "% | time " + (resolved ? storedRemainingTime : Mathf.CeilToInt(session.TimeRemaining)), body);
            body.normal.textColor = Pink;
            GUI.Label(new Rect(640, 62, 600, 40), RivalStatus(), body);
            body.normal.textColor = Color.white;
            GUI.Box(new Rect(250, 111, 780, 40), message);
            if (resolved || aborted || waiting || ShadowRaceLocal.State == ShadowRaceLocal.Outcome.Failed ||
                ShadowRaceLocal.State == ShadowRaceLocal.Outcome.Finished)
            {
                GUI.Box(new Rect(300, 200, 680, 310), "");
                string headline = resolved ? storedResultTitle : aborted ? "RACE CANCELLED" : waiting ?
                    "GET READY" : ShadowRaceLocal.State == ShadowRaceLocal.Outcome.Failed ? "YOU FELL / TIME EXPIRED" : "FINISH REACHED";
                GUI.Label(new Rect(315, 217, 650, 78), headline, title);
                GUI.Label(new Rect(340, 300, 600, 100), resolved ?
                    "The room coordinator recorded the result. Return to the menu for a new race." :
                    aborted || waiting ? message : "Waiting for the other player's result.", body);
                if (GUI.Button(new Rect(470, 424, 340, 55), "LEAVE ROOM", button)) Leave();
            }
            else if (!MobileTouchHUD.Mobile)
            {
                GUI.Box(new Rect(190, 625, 900, 42), "A/D: move  |  SPACE: jump  |  E: lamp  |  J/L or mouse: aim", body);
            }
        }
        else
#endif
        {
            GUI.Box(new Rect(300, 165, 680, 390), "");
            GUI.Label(new Rect(320, 182, 640, 60), "SHADOW SWITCH | RACE", title);
            GUI.Label(new Rect(350, 246, 580, 70),
                "Two players. Same original level. The first to collect the crystal and reach the exit wins.", body);
#if SHADOW_FUSION
            GUI.enabled = !connecting && !leaving && roomKeyboard == null;
            if (GUI.Button(new Rect(350, 325, 265, 53), "CREATE ROOM", button)) _ = Connect(true);
            if (MobileTouchHUD.Mobile)
            {
                if (GUI.Button(new Rect(640, 325, 280, 53),
                    string.IsNullOrEmpty(code) ? "ENTER CODE" : code, button) && roomKeyboard == null)
                    roomKeyboard = TouchScreenKeyboard.Open(code, TouchScreenKeyboardType.ASCIICapable,
                        false, false, false, false, "6-character room code", ShadowRaceLocal.CodeLength);
            }
            else code = GUI.TextField(new Rect(640, 325, 280, 53), code, ShadowRaceLocal.CodeLength, field);
            GUI.enabled = !connecting && !leaving && roomKeyboard == null;
            if (GUI.Button(new Rect(640, 385, 280, 53), "JOIN ROOM", button)) _ = Connect(false);
            GUI.Label(new Rect(330, 438, 620, 65), message, body);
#else
            GUI.Label(new Rect(350, 320, 580, 112),
                "Photon Fusion SDK is not enabled yet. Import Fusion 2, set your Fusion App ID, and run the multiplayer setup menu.", body);
#endif
            if (GUI.Button(new Rect(350, 492, 250, 48), "MAIN MENU", button)) Leave();
            GUI.enabled = true;
        }
        GUI.depth = depth;
        GUI.matrix = previous;
    }
}
