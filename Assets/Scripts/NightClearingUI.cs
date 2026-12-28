using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

[RequireComponent(typeof(Canvas), typeof(CanvasScaler), typeof(GraphicRaycaster))]
public class NightClearingUI : MonoBehaviour
{
    private GameObject _menuPanel;
    private GameObject _hudBar;
    private NightCameraController _camController;
    private StarRaycaster _raycaster;
    private Font _uiFont;
    private bool _menuOpen = true;

    private void Awake()
    {
        _uiFont = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");

        CanvasScaler scaler = GetComponent<CanvasScaler>();
        scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = new Vector2(1920f, 1080f);
        scaler.matchWidthOrHeight = 0.5f;

        _camController = FindFirstObjectByType<NightCameraController>();
        _raycaster = FindFirstObjectByType<StarRaycaster>();

        BuildStartMenu();
        BuildCornerHud();
        SetMenuState(true);
    }

    private void Update()
    {
        var keyboard = Keyboard.current;
        if (keyboard != null && keyboard.escapeKey.wasPressedThisFrame)
        {
            SetMenuState(!_menuOpen);
        }
    }

    private void SetMenuState(bool open)
    {
        _menuOpen = open;
        if (_menuPanel != null) _menuPanel.SetActive(open);
        if (_hudBar != null) _hudBar.SetActive(!open);

        if (_camController != null) _camController.enabled = !open;
        if (_raycaster != null) _raycaster.enabled = !open;
    }

    private void BuildStartMenu()
    {
        
        _menuPanel = CreatePanel("StartMenuPanel", transform, new Color(0.03f, 0.05f, 0.11f, 0.78f));
        StretchFull(_menuPanel.GetComponent<RectTransform>());

       
        GameObject card = CreatePanel("MenuCard", _menuPanel.transform, new Color(0.07f, 0.10f, 0.19f, 0.92f));
        RectTransform cardRect = card.GetComponent<RectTransform>();
        cardRect.sizeDelta = new Vector2(640f, 520f);
        cardRect.anchoredPosition = Vector2.zero;

        CreateText("Title", card.transform, "NIGHT CLEARING", 42, FontStyle.Bold,
            new Color(0.86f, 0.93f, 1f), new Vector2(0f, 185f), new Vector2(580f, 60f));

        string instructions =
            "WASD + Q/E  —  Fly around the clearing\n" +
            "Hold Right Mouse  —  Look around\n" +
            "Mouse Scroll  —  Zoom / FOV\n" +
            "Left Click on Stars  —  Change star glow (Raycast)\n" +
            "P  —  Switch Perspective / Orthographic\n" +
            "M  —  Mute / Unmute ambient audio  |  Esc  —  Menu";

        CreateText("Instructions", card.transform, instructions, 21, FontStyle.Normal,
            new Color(0.75f, 0.82f, 0.92f), new Vector2(0f, 50f), new Vector2(560f, 200f));

        CreateButton("StartButton", card.transform, "Enter Clearing", new Vector2(0f, -95f),
            new Color(0.22f, 0.42f, 0.68f), () => SetMenuState(false));

        CreateButton("RestartButton", card.transform, "Restart Scene", new Vector2(-135f, -180f),
            new Color(0.18f, 0.24f, 0.36f), RestartScene, 240f);

        CreateButton("QuitButton", card.transform, "Quit", new Vector2(135f, -180f),
            new Color(0.38f, 0.18f, 0.22f), QuitApp, 240f);
    }

    private void BuildCornerHud()
    {
        _hudBar = CreatePanel("CornerHUD", transform, new Color(0.03f, 0.05f, 0.11f, 0.55f));
        RectTransform rect = _hudBar.GetComponent<RectTransform>();
        rect.anchorMin = new Vector2(0f, 1f);
        rect.anchorMax = new Vector2(0f, 1f);
        rect.pivot = new Vector2(0f, 1f);
        rect.anchoredPosition = new Vector2(20f, -20f);
        rect.sizeDelta = new Vector2(690f, 44f);

        CreateText("HudText", _hudBar.transform,
            "[WASD + RMB] Fly   |   [P] Projection   |   [LMB] Star   |   [M] Sound   |   [Esc] Menu",
            17, FontStyle.Normal, new Color(0.85f, 0.90f, 0.98f), Vector2.zero, new Vector2(670f, 36f));
    }

    private void RestartScene()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }

    private void QuitApp()
    {
        Debug.Log("[UI] Quit requested");
        Application.Quit();
    }

    private GameObject CreatePanel(string objName, Transform parent, Color color)
    {
        GameObject go = new GameObject(objName, typeof(RectTransform), typeof(Image));
        go.transform.SetParent(parent, false);
        go.GetComponent<Image>().color = color;
        return go;
    }

    private void StretchFull(RectTransform rect)
    {
        rect.anchorMin = Vector2.zero;
        rect.anchorMax = Vector2.one;
        rect.offsetMin = Vector2.zero;
        rect.offsetMax = Vector2.zero;
    }

    private void CreateText(string objName, Transform parent, string content, int size,
        FontStyle style, Color color, Vector2 pos, Vector2 dims)
    {
        GameObject go = new GameObject(objName, typeof(RectTransform), typeof(Text));
        go.transform.SetParent(parent, false);

        RectTransform rect = go.GetComponent<RectTransform>();
        rect.anchoredPosition = pos;
        rect.sizeDelta = dims;

        Text txt = go.GetComponent<Text>();
        txt.font = _uiFont;
        txt.text = content;
        txt.fontSize = size;
        txt.fontStyle = style;
        txt.color = color;
        txt.alignment = TextAnchor.MiddleCenter;
        txt.lineSpacing = 1.25f;
    }

    private void CreateButton(string objName, Transform parent, string label, Vector2 pos,
        Color bgColor, UnityEngine.Events.UnityAction onClick, float width = 320f)
    {
        GameObject go = new GameObject(objName, typeof(RectTransform), typeof(Image), typeof(Button));
        go.transform.SetParent(parent, false);

        RectTransform rect = go.GetComponent<RectTransform>();
        rect.anchoredPosition = pos;
        rect.sizeDelta = new Vector2(width, 54f);

        Image img = go.GetComponent<Image>();
        img.color = bgColor;

        Button btn = go.GetComponent<Button>();
        btn.targetGraphic = img;
        btn.onClick.AddListener(onClick);

        CreateText("Label", go.transform, label, 22, FontStyle.Bold, Color.white, Vector2.zero, new Vector2(width, 50f));
    }
}