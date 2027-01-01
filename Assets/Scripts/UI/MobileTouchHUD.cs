using UnityEngine;
using UnityEngine.Events;
using UnityEngine.EventSystems;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

/// <summary>Landscape safe-area touch controls for classic, tutorial, campaign, race and 3D bonus.</summary>
public sealed class MobileTouchHUD : MonoBehaviour
{
    private static readonly Color ControlColor = new Color(.055f, .15f, .21f, .90f);
    private static readonly Color ActionColor = new Color(.10f, .32f, .35f, .94f);
    private RectTransform safePanel;
    private GameObject gameplayPanel;
    private bool bonus;
    private Rect lastSafeArea;
    private Vector2Int lastSize;
    private Font font;

    public static bool Mobile => Application.isMobilePlatform;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
    private static void InstallHook()
    {
        SceneManager.sceneLoaded -= Install;
        SceneManager.sceneLoaded += Install;
    }

    private static void Install(Scene scene, LoadSceneMode mode)
    {
        if (!Mobile) return;
        MobileInputState.Clear();
        bool has2D = FindFirstObjectByType<PlayerController>() != null;
        bool has3D = FindFirstObjectByType<CharacterController3D>() != null;
        if (!has2D && !has3D) return;
        foreach (TouchControlButton old in FindObjectsByType<TouchControlButton>(FindObjectsSortMode.None))
            old.gameObject.SetActive(false);
        if (EventSystem.current == null && FindFirstObjectByType<EventSystem>() == null)
            new GameObject("Mobile Event System", typeof(EventSystem), typeof(StandaloneInputModule));
        GameObject root = new GameObject("Mobile Touch HUD", typeof(RectTransform), typeof(Canvas),
            typeof(CanvasScaler), typeof(GraphicRaycaster));
        MobileTouchHUD hud = root.AddComponent<MobileTouchHUD>();
        hud.bonus = has3D;
        hud.Create();
    }

    private void Create()
    {
        Canvas canvas = GetComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        canvas.sortingOrder = 30;
        CanvasScaler scaler = GetComponent<CanvasScaler>();
        scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = new Vector2(1280, 720);
        scaler.screenMatchMode = CanvasScaler.ScreenMatchMode.MatchWidthOrHeight;
        scaler.matchWidthOrHeight = 1f;
        font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");

        safePanel = new GameObject("Safe Area", typeof(RectTransform)).GetComponent<RectTransform>();
        safePanel.SetParent(transform, false);
        gameplayPanel = new GameObject("Gameplay Controls", typeof(RectTransform));
        RectTransform panel = gameplayPanel.GetComponent<RectTransform>();
        panel.SetParent(safePanel, false);
        panel.anchorMin = Vector2.zero;
        panel.anchorMax = Vector2.one;
        panel.offsetMin = panel.offsetMax = Vector2.zero;

        if (bonus)
        {
            Hold("LEFT", TouchControlButton.Action.Left, false, 18, 16, 94, 80);
            Hold("RIGHT", TouchControlButton.Action.Right, false, 226, 16, 94, 80);
            Hold("BACK", TouchControlButton.Action.Backward, false, 122, 16, 94, 80);
            Hold("FORWARD", TouchControlButton.Action.Forward, false, 122, 106, 94, 80);
            Hold("PUSH", TouchControlButton.Action.Push, true, 148, 16, 120, 90);
        }
        else
        {
            Hold("LEFT", TouchControlButton.Action.Left, false, 18, 16, 100, 86);
            Hold("RIGHT", TouchControlButton.Action.Right, false, 130, 16, 100, 86);
            Hold("AIM -", TouchControlButton.Action.RotateLeft, true, 146, 116, 116, 76);
            Hold("AIM +", TouchControlButton.Action.RotateRight, true, 18, 116, 116, 76);
            Hold("LIGHT", TouchControlButton.Action.Lamp, true, 146, 16, 116, 90);
        }
        Hold("JUMP", TouchControlButton.Action.Jump, true, 18, 16, 116, 90);
        if (!ShadowRaceLocal.Active)
        {
            Command("MENU", -60, () =>
            {
                if (ShadowCampaignRuntime.Current != null) ShadowCampaignProgress.ReturnToHub();
                else SceneManager.LoadScene("MainMenu");
            });
            Command("RETRY", 60, () => SceneManager.LoadScene(SceneManager.GetActiveScene().name));
            if (ShadowCampaignRuntime.Current != null)
                Command("HINT", 0, () =>
                {
                    if (ShadowCampaignRuntime.Current != null) ShadowCampaignRuntime.Current.ShowHint();
                }, 74);
        }
        RefreshSafeArea();
        RefreshVisibility();
    }

    private RectTransform CreateButton(string caption, Color color, Vector2 anchor,
        Vector2 position, Vector2 size, Vector2 pivot)
    {
        GameObject button = new GameObject(caption, typeof(RectTransform), typeof(Image));
        RectTransform rect = button.GetComponent<RectTransform>();
        rect.SetParent(gameplayPanel.transform, false);
        rect.anchorMin = rect.anchorMax = anchor;
        rect.pivot = pivot;
        rect.anchoredPosition = position;
        rect.sizeDelta = size;
        Image image = button.GetComponent<Image>();
        image.color = color;
        GameObject labelObject = new GameObject("Label", typeof(RectTransform), typeof(Text));
        RectTransform labelRect = labelObject.GetComponent<RectTransform>();
        labelRect.SetParent(rect, false);
        labelRect.anchorMin = Vector2.zero;
        labelRect.anchorMax = Vector2.one;
        labelRect.offsetMin = new Vector2(4, 2);
        labelRect.offsetMax = new Vector2(-4, -2);
        Text label = labelObject.GetComponent<Text>();
        label.font = font;
        label.fontStyle = FontStyle.Bold;
        label.fontSize = size.y < 60 ? 19 : 23;
        label.alignment = TextAnchor.MiddleCenter;
        label.color = Color.white;
        label.raycastTarget = false;
        label.text = caption;
        return rect;
    }

    private void Hold(string caption, TouchControlButton.Action action, bool rightSide,
        float x, float y, float width, float height)
    {
        Vector2 anchor = new Vector2(rightSide ? 1 : 0, 0);
        bool main = action == TouchControlButton.Action.Jump ||
            action == TouchControlButton.Action.Lamp || action == TouchControlButton.Action.Push;
        RectTransform rect = CreateButton(caption, main ? ActionColor : ControlColor, anchor,
            new Vector2(rightSide ? -x : x, y), new Vector2(width, height), anchor);
        rect.gameObject.AddComponent<TouchControlButton>().action = action;
    }

    private void Command(string caption, float x, UnityAction action, float y = 18)
    {
        RectTransform rect = CreateButton(caption, ControlColor, new Vector2(.5f, 0),
            new Vector2(x, y), new Vector2(112, 50), new Vector2(.5f, 0));
        Button button = rect.gameObject.AddComponent<Button>();
        button.targetGraphic = rect.GetComponent<Image>();
        button.onClick.AddListener(action);
    }

    private void Update()
    {
        if (Screen.safeArea != lastSafeArea || lastSize.x != Screen.width || lastSize.y != Screen.height)
            RefreshSafeArea();
        RefreshVisibility();
    }

    private void RefreshSafeArea()
    {
        if (safePanel == null || Screen.width <= 0 || Screen.height <= 0) return;
        lastSafeArea = Screen.safeArea;
        lastSize = new Vector2Int(Screen.width, Screen.height);
        safePanel.anchorMin = new Vector2(lastSafeArea.xMin / Screen.width, lastSafeArea.yMin / Screen.height);
        safePanel.anchorMax = new Vector2(lastSafeArea.xMax / Screen.width, lastSafeArea.yMax / Screen.height);
        safePanel.offsetMin = safePanel.offsetMax = Vector2.zero;
    }

    private void RefreshVisibility()
    {
        if (gameplayPanel == null) return;
        bool visible = Time.timeScale > 0f && !ShadowRaceLocal.Blocked &&
            (bonus || !GameSession.Instance.IsTransitioning);
        if (gameplayPanel.activeSelf == visible) return;
        if (!visible) ClearTouches();
        gameplayPanel.SetActive(visible);
    }

    private void ClearTouches()
    {
        if (gameplayPanel != null)
            foreach (TouchControlButton button in gameplayPanel.GetComponentsInChildren<TouchControlButton>(true))
                button.ResetPressed();
        MobileInputState.Clear();
    }

    private void OnApplicationPause(bool paused) { if (paused) ClearTouches(); }
    private void OnApplicationFocus(bool focused) { if (!focused) ClearTouches(); }
    private void OnDestroy() { ClearTouches(); }
}
