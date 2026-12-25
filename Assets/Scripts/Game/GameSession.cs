using ShadowHomework8;
using UnityEngine;
using UnityEngine.SceneManagement;

/// <summary>Game state and rule transitions; receives gameplay events.</summary>
public sealed class GameSession : MonoBehaviour
{
    private static GameSession instance;
    public static GameSession Instance
    {
        get
        {
            if (instance == null)
            {
                GameObject go = new GameObject("GameSession_Persistent");
                instance = go.AddComponent<GameSession>();
            }
            return instance;
        }
    }

    public int crystalsCollected { get; private set; }
    public int totalAttempts { get; private set; }
    public float remainingEnergy { get; private set; }
    public float elapsedSeconds { get; private set; }
    public bool completed { get; private set; }
    public string LastPlayedScene { get; private set; } = "Level02";
    public int RequiredCrystals => settings != null ? settings.requiredCrystals : ShadowGameTuning.InitialRequiredCrystals;
    public float TimeLimit => settings != null ? settings.timeLimitSeconds : ShadowGameTuning.BaseTimeLimit;
    public float TimeRemaining => Mathf.Max(0f, TimeLimit - (Time.time - levelStartTime));
    public bool IsTransitioning => transitioning;

    private LevelSettings settings;
    private float levelStartTime;
    private bool transitioning;

    private void Awake()
    {
        if (instance != null && instance != this) { Destroy(gameObject); return; }
        instance = this;
        DontDestroyOnLoad(gameObject);
    }

    private void OnEnable()
    {
        GameEvents.CrystalCollected += OnCrystalCollected;
        GameEvents.LampEnergyChanged += OnLampEnergyChanged;
        GameEvents.GoalReached += OnGoalReached;
        GameEvents.PlayerDied += OnPlayerDied;
    }

    private void OnDisable()
    {
        GameEvents.CrystalCollected -= OnCrystalCollected;
        GameEvents.LampEnergyChanged -= OnLampEnergyChanged;
        GameEvents.GoalReached -= OnGoalReached;
        GameEvents.PlayerDied -= OnPlayerDied;
    }

    public void Configure(LevelSettings levelSettings) { settings = levelSettings; }

    public void BeginLevel()
    {
        if (!ShadowRaceLocal.Active)
        {
            LastPlayedScene = SceneManager.GetActiveScene().name;
            totalAttempts++;
        }
        crystalsCollected = 0;
        remainingEnergy = settings != null ? settings.startingEnergy : ShadowGameTuning.BaseStartingEnergy;
        elapsedSeconds = 0f;
        completed = false;
        transitioning = false;
        levelStartTime = Time.time;
        MobileInputState.Clear();
        int missionIndex = Homework8Game.MissionIndex(LastPlayedScene);
        string profile = LastPlayedScene == "ShadowTutorial"
            ? "Tutorial" : ShadowCampaignProgress.SelectedDifficulty.ToString();
        if (!ShadowRaceLocal.Active)
            CloudAccount.Begin(missionIndex, profile, RequiredCrystals, remainingEnergy, -1);
    }

    private void OnCrystalCollected(float energyReward)
    {
        if (transitioning || ShadowRaceLocal.Blocked) return;
        crystalsCollected++;
        if (!ShadowRaceLocal.Active) CloudAccount.Observe(crystalsCollected, 0, remainingEnergy);
        GameEvents.RaiseStatusMessage("Crystal collected! " + crystalsCollected + "/" + RequiredCrystals);
    }

    private void OnLampEnergyChanged(float energy)
    {
        remainingEnergy = Mathf.Max(0f, energy);
        if (!ShadowRaceLocal.Active) CloudAccount.Observe(crystalsCollected, 0, remainingEnergy);
    }

    private void OnGoalReached()
    {
        if (transitioning || ShadowRaceLocal.Blocked) return;
        if (crystalsCollected < RequiredCrystals)
        {
            GameEvents.RaiseStatusMessage("Collect at least " + RequiredCrystals + " crystal(s) first!");
            return;
        }
        FinishLevel(remainingEnergy);
    }

    private void OnPlayerDied() { FailLevel(remainingEnergy); }

    public void FinishLevel(float energy)
    {
        if (transitioning || ShadowRaceLocal.Blocked) return;
        transitioning = true;
        completed = true;
        RecordResult(energy);
        if (ShadowRaceLocal.Active)
        {
            ShadowRaceLocal.Complete(true);
            return;
        }
        CloudAccount.Observe(crystalsCollected, 0, remainingEnergy);
        CloudAccount.Finish(CloudProgressData.Win);
        if (ShadowCampaignRuntime.Current != null)
        {
            ShadowCampaignRuntime.Current.RecordBeforeExit(true);
            SceneManager.LoadScene("ShadowCampaignResult");
        }
        else SceneManager.LoadScene("Victory");
    }

    public void FailLevel(float energy)
    {
        if (transitioning || ShadowRaceLocal.Blocked) return;
        transitioning = true;
        completed = false;
        RecordResult(energy);
        if (ShadowRaceLocal.Active)
        {
            ShadowRaceLocal.Complete(false);
            return;
        }
        CloudAccount.Observe(crystalsCollected, 0, remainingEnergy);
        CloudAccount.Finish(CloudProgressData.Loss);
        if (ShadowCampaignRuntime.Current != null)
        {
            ShadowCampaignRuntime.Current.RecordBeforeExit(false);
            SceneManager.LoadScene("ShadowCampaignResult");
        }
        else SceneManager.LoadScene("GameOver");
    }

    private void RecordResult(float energy)
    {
        remainingEnergy = Mathf.Max(0f, energy);
        elapsedSeconds = Mathf.Max(0f, Time.time - levelStartTime);
    }

    private void OnDestroy()
    {
        if (instance == this) instance = null;
    }
}
