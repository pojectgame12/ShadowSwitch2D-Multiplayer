using UnityEngine;
using UnityEngine.SceneManagement;

/// <summary>Action-driven guidance for the dedicated opening scene.</summary>
[DefaultExecutionOrder(-10001)]
public sealed class ShadowTutorial : MonoBehaviour
{
    [SerializeField] private float storySeconds = 4f;
    [SerializeField] private float moveDistance = 0.6f;
    [SerializeField] private float jumpHeight = 0.35f;
    [SerializeField] private float energy = 100f;
    [SerializeField] private float drain = 1f;
    [SerializeField] private float timeLimit = 180f;
    private LevelSettings settings;
    private PlayerController player;
    private LampController lamp;
    private float startX, groundY, openedAt;
    private int step;
    private void Awake()
    {
        ShadowCampaignProgress.LeaveCampaign();
        LevelController level = FindFirstObjectByType<LevelController>();
        if (level == null)
        {
            Debug.LogError("Shadow Tutorial: missing LevelController.");
            enabled = false;
            return;
        }
        // Older tutorial scenes have an empty settings reference. Use the normal
        // LevelSettings defaults, then apply the tutorial's authored values.
        settings = level.Settings != null ? Instantiate(level.Settings) : ScriptableObject.CreateInstance<LevelSettings>();
        settings.startingEnergy = energy;
        settings.drainPerSecond = drain;
        settings.timeLimitSeconds = timeLimit;
        level.Configure(settings);
    }
    private void Start()
    {
        player = FindFirstObjectByType<PlayerController>();
        lamp = FindFirstObjectByType<LampController>();
        if (player == null || lamp == null) { enabled = false; return; }
        startX = player.transform.position.x;
        groundY = player.transform.position.y;
        openedAt = Time.unscaledTime;
    }
    private void Update()
    {
        if (player == null || lamp == null) return;
        if (step == 0 && Time.unscaledTime - openedAt >= storySeconds) step = 1;
        if (step == 1 && Mathf.Abs(player.transform.position.x - startX) >= moveDistance)
        { groundY = player.transform.position.y; step = 2; }
        if (step == 2 && player.transform.position.y > groundY + jumpHeight) step = 3;
        if (step >= 3 && step < 5 && lamp.isLit) step = 4;
        if (step >= 3 && step < 5 && lamp.BridgeConditionsMet) step = 5;
        if (step == 5 && !lamp.BridgeConditionsMet && GameSession.Instance.crystalsCollected == 0) step = 3;
    }
    private void OnGUI()
    {
        const float width = 760f;
        const float referenceWidth = ShadowGameTuning.ReferenceScreenWidth;
        const float referenceHeight = ShadowGameTuning.ReferenceScreenHeight;
        Matrix4x4 previous = GUI.matrix;
        float scale = Mathf.Min(Screen.width / referenceWidth, Screen.height / referenceHeight);
        GUI.matrix = Matrix4x4.TRS(new Vector3((Screen.width - referenceWidth * scale) / 2f,
            (Screen.height - referenceHeight * scale) / 2f, 0f), Quaternion.identity, Vector3.one * scale);
        GUIStyle style = new GUIStyle(GUI.skin.box) { fontSize = 19, wordWrap = true, alignment = TextAnchor.MiddleCenter };
        string message;
        switch (step)
        {
            case 0: message = "NOOR: The valley has lost its light. MAYA: Aim the ancient lamp to turn shadows into bridges."; break;
            case 1: message = MobileTouchHUD.Mobile ? "1 / 5   Hold LEFT or RIGHT to move." : "1 / 5   Move with A / D or arrow keys."; break;
            case 2: message = MobileTouchHUD.Mobile ? "2 / 5   Tap JUMP." : "2 / 5   Press SPACE to jump."; break;
            case 3: message = MobileTouchHUD.Mobile ? "3 / 5   Approach the lamp and tap LIGHT." : "3 / 5   Approach the lamp and press E to turn it on."; break;
            case 4: message = MobileTouchHUD.Mobile ? "4 / 5   Hold AIM - or AIM + to aim at the obelisk." : "4 / 5   Aim with J / L or click the obelisk."; break;
            default: message = "5 / 5   Collect the crystal and cross the solid shadow bridge to the exit."; break;
        }
        GUI.Box(new Rect((referenceWidth - width) / 2f, 132f, width, 78f), message, style);
        if (!MobileTouchHUD.Mobile && GUI.Button(new Rect(referenceWidth - 142f, 12f, 130f, 34f), "LEVEL MENU")) SceneManager.LoadScene("MainMenu");
        GUI.matrix = previous;
    }
    private void OnDestroy() { if (settings != null) Destroy(settings); }
}
