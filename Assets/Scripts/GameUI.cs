using System;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

/// <summary>
/// Builds and controls every on-screen element: top bar (menu, level, timer, restart),
/// the FRONT / BACK / LEFT / RIGHT buttons, the level-select menu and the win/lose popup.
/// </summary>
public class GameUI
{
    readonly GameManager game;

    GameObject hudRoot, dpadRoot, menuRoot, messageRoot;
    Text levelText, timerText, hintText, toastText;
    Text msgTitle, msgBody, msgLabelA, msgLabelB;
    Button msgButtonA, msgButtonB;
    Action msgActionA, msgActionB;
    Button[] levelButtons;
    Text[] levelLabels;
    float toastTimer;

    static readonly Color White = Color.white;
    static readonly Color Blue = new Color(0.20f, 0.45f, 0.85f, 1f);
    static readonly Color Green = new Color(0.20f, 0.65f, 0.35f, 1f);
    static readonly Color Slate = new Color(0.33f, 0.38f, 0.47f, 1f);
    static readonly Color Red = new Color(0.80f, 0.28f, 0.28f, 1f);

    public GameUI(GameManager gameManager) { game = gameManager; }

    // ------------------------------------------------------------------ build

    public void Build()
    {
        if (UnityEngine.Object.FindObjectOfType<EventSystem>() == null)
            new GameObject("EventSystem", typeof(EventSystem), typeof(StandaloneInputModule));

        GameObject canvasObject = new GameObject("Canvas", typeof(Canvas), typeof(CanvasScaler), typeof(GraphicRaycaster));
        Canvas canvas = canvasObject.GetComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;

        CanvasScaler scaler = canvasObject.GetComponent<CanvasScaler>();
        scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = new Vector2(1080f, 1920f);
        scaler.screenMatchMode = CanvasScaler.ScreenMatchMode.MatchWidthOrHeight;
        scaler.matchWidthOrHeight = 0.5f;

        BuildHud(canvasObject.transform);
        BuildDpad(canvasObject.transform);
        BuildToast(canvasObject.transform);
        BuildMenu(canvasObject.transform);
        BuildMessage(canvasObject.transform);
        ShowNothing();
    }

    void BuildHud(Transform parent)
    {
        RectTransform root = UIFactory.NewRect("HUD", parent);
        UIFactory.Stretch(root);
        hudRoot = root.gameObject;

        Image bar = UIFactory.NewImage("TopBar", root, new Color(0f, 0f, 0f, 0.35f));
        bar.raycastTarget = false;
        RectTransform br = bar.rectTransform;
        br.anchorMin = new Vector2(0f, 1f);
        br.anchorMax = new Vector2(1f, 1f);
        br.pivot = new Vector2(0.5f, 1f);
        br.anchoredPosition = Vector2.zero;
        br.sizeDelta = new Vector2(0f, 150f);

        Text label;
        Button menu = UIFactory.NewButton("MenuButton", root, "MENU", 38, Slate, out label);
        UIFactory.Place(menu.GetComponent<RectTransform>(), new Vector2(0f, 1f), new Vector2(0f, 1f),
                        new Vector2(20f, -25f), new Vector2(230f, 100f));
        menu.onClick.AddListener(delegate { game.ShowMenu(); });

        Button restart = UIFactory.NewButton("RestartButton", root, "RESTART", 38, Red, out label);
        UIFactory.Place(restart.GetComponent<RectTransform>(), new Vector2(1f, 1f), new Vector2(1f, 1f),
                        new Vector2(-20f, -25f), new Vector2(260f, 100f));
        restart.onClick.AddListener(delegate { game.RestartLevel(); });

        levelText = UIFactory.NewText("LevelText", root, "LEVEL 1", 34, TextAnchor.MiddleCenter, White);
        UIFactory.Place(levelText.rectTransform, new Vector2(0.5f, 1f), new Vector2(0.5f, 1f),
                        new Vector2(0f, -15f), new Vector2(460f, 50f));

        timerText = UIFactory.NewText("TimerText", root, "0.0", 64, TextAnchor.MiddleCenter, White);
        timerText.fontStyle = FontStyle.Bold;
        UIFactory.Place(timerText.rectTransform, new Vector2(0.5f, 1f), new Vector2(0.5f, 1f),
                        new Vector2(0f, -62f), new Vector2(460f, 80f));

        hintText = UIFactory.NewText("HintText", root, "", 38, TextAnchor.UpperCenter, White);
        hintText.gameObject.AddComponent<Shadow>();
        UIFactory.Place(hintText.rectTransform, new Vector2(0.5f, 1f), new Vector2(0.5f, 1f),
                        new Vector2(0f, -170f), new Vector2(900f, 170f));
    }

    void BuildDpad(Transform parent)
    {
        RectTransform root = UIFactory.NewRect("DPad", parent);
        UIFactory.Place(root, new Vector2(1f, 0f), new Vector2(1f, 0f), new Vector2(-30f, 40f), new Vector2(450f, 450f));
        dpadRoot = root.gameObject;

        MakeHoldButton(root, "FRONT", MoveDirection.Front, new Vector2(0f, 150f));
        MakeHoldButton(root, "BACK", MoveDirection.Back, new Vector2(0f, -150f));
        MakeHoldButton(root, "LEFT", MoveDirection.Left, new Vector2(-150f, 0f));
        MakeHoldButton(root, "RIGHT", MoveDirection.Right, new Vector2(150f, 0f));
    }

    void MakeHoldButton(RectTransform parent, string label, MoveDirection dir, Vector2 position)
    {
        Image img = UIFactory.NewImage(label + "Button", parent, new Color(0f, 0f, 0f, 0.45f));
        UIFactory.Place(img.rectTransform, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), position, new Vector2(140f, 140f));

        HoldButton hold = img.gameObject.AddComponent<HoldButton>();
        hold.direction = dir;
        hold.targetImage = img;

        Text t = UIFactory.NewText("Label", img.transform, label, 30, TextAnchor.MiddleCenter, White);
        t.fontStyle = FontStyle.Bold;
        UIFactory.Stretch(t.rectTransform);
    }

    void BuildToast(Transform parent)
    {
        toastText = UIFactory.NewText("Toast", parent, "", 56, TextAnchor.MiddleCenter, new Color(1f, 0.85f, 0.2f, 0f));
        toastText.fontStyle = FontStyle.Bold;
        toastText.gameObject.AddComponent<Shadow>();
        UIFactory.Place(toastText.rectTransform, new Vector2(0.5f, 1f), new Vector2(0.5f, 1f),
                        new Vector2(0f, -360f), new Vector2(900f, 100f));
    }

    void BuildMenu(Transform parent)
    {
        Image bg = UIFactory.NewImage("Menu", parent, new Color(0.09f, 0.12f, 0.17f, 1f));
        UIFactory.Stretch(bg.rectTransform);
        menuRoot = bg.gameObject;

        Text title = UIFactory.NewText("Title", bg.transform, "MAZE ADVENTURE", 84, TextAnchor.MiddleCenter, White);
        title.fontStyle = FontStyle.Bold;
        UIFactory.Place(title.rectTransform, new Vector2(0.5f, 1f), new Vector2(0.5f, 0.5f),
                        new Vector2(0f, -110f), new Vector2(1000f, 120f));

        Text sub = UIFactory.NewText("Subtitle", bg.transform, "Reach the red flag before time runs out!", 36,
                                     TextAnchor.MiddleCenter, new Color(0.75f, 0.8f, 0.9f, 1f));
        UIFactory.Place(sub.rectTransform, new Vector2(0.5f, 1f), new Vector2(0.5f, 0.5f),
                        new Vector2(0f, -215f), new Vector2(1000f, 70f));

        int count = LevelConfig.All.Length;
        levelButtons = new Button[count];
        levelLabels = new Text[count];
        for (int i = 0; i < count; i++)
        {
            int index = i;
            int col = i % 2;
            int row = i / 2;
            Text label;
            Button b = UIFactory.NewButton("Level" + (i + 1), bg.transform, "LEVEL " + (i + 1), 40, Blue, out label);
            UIFactory.Place(b.GetComponent<RectTransform>(), new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f),
                            new Vector2(col == 0 ? -230f : 230f, 195f - row * 130f), new Vector2(420f, 110f));
            b.onClick.AddListener(delegate { game.StartLevel(index); });
            levelButtons[i] = b;
            levelLabels[i] = label;
        }

        Text foot = UIFactory.NewText("Footer", bg.transform, "Finish a level to unlock the next one", 30,
                                      TextAnchor.MiddleCenter, new Color(0.6f, 0.65f, 0.75f, 1f));
        UIFactory.Place(foot.rectTransform, new Vector2(0.5f, 0f), new Vector2(0.5f, 0.5f),
                        new Vector2(0f, 50f), new Vector2(1000f, 60f));
    }

    void BuildMessage(Transform parent)
    {
        Image dim = UIFactory.NewImage("Message", parent, new Color(0f, 0f, 0f, 0.6f));
        UIFactory.Stretch(dim.rectTransform);
        messageRoot = dim.gameObject;

        Image card = UIFactory.NewImage("Card", dim.transform, new Color(0.12f, 0.15f, 0.21f, 0.97f));
        UIFactory.Place(card.rectTransform, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(840f, 760f));

        msgTitle = UIFactory.NewText("Title", card.transform, "", 70, TextAnchor.MiddleCenter, White);
        msgTitle.fontStyle = FontStyle.Bold;
        UIFactory.Place(msgTitle.rectTransform, new Vector2(0.5f, 1f), new Vector2(0.5f, 1f), new Vector2(0f, -40f), new Vector2(780f, 110f));

        msgBody = UIFactory.NewText("Body", card.transform, "", 44, TextAnchor.UpperCenter, new Color(0.85f, 0.9f, 1f, 1f));
        UIFactory.Place(msgBody.rectTransform, new Vector2(0.5f, 1f), new Vector2(0.5f, 1f), new Vector2(0f, -170f), new Vector2(740f, 200f));

        msgButtonA = UIFactory.NewButton("ButtonA", card.transform, "", 46, Green, out msgLabelA);
        UIFactory.Place(msgButtonA.GetComponent<RectTransform>(), new Vector2(0.5f, 0f), new Vector2(0.5f, 0f), new Vector2(0f, 200f), new Vector2(620f, 120f));
        msgButtonA.onClick.AddListener(delegate { if (msgActionA != null) msgActionA(); });

        msgButtonB = UIFactory.NewButton("ButtonB", card.transform, "", 46, Slate, out msgLabelB);
        UIFactory.Place(msgButtonB.GetComponent<RectTransform>(), new Vector2(0.5f, 0f), new Vector2(0.5f, 0f), new Vector2(0f, 50f), new Vector2(620f, 120f));
        msgButtonB.onClick.AddListener(delegate { if (msgActionB != null) msgActionB(); });
    }

    // ------------------------------------------------------------------ show / hide

    void ShowNothing()
    {
        hudRoot.SetActive(false);
        dpadRoot.SetActive(false);
        menuRoot.SetActive(false);
        messageRoot.SetActive(false);
    }

    public void ShowMenu(int unlockedCount)
    {
        ShowNothing();
        menuRoot.SetActive(true);
        for (int i = 0; i < levelButtons.Length; i++)
        {
            bool open = i < unlockedCount;
            levelButtons[i].interactable = open;
            float best = game.GetBestTime(i);
            if (!open) levelLabels[i].text = "LEVEL " + (i + 1) + "\nLOCKED";
            else if (best > 0f) levelLabels[i].text = "LEVEL " + (i + 1) + "\nBest " + best.ToString("0.0") + "s";
            else levelLabels[i].text = "LEVEL " + (i + 1);
            levelLabels[i].fontSize = open && best <= 0f ? 40 : 32;
        }
    }

    public void ShowHud(int level, int total, string hint)
    {
        ShowNothing();
        hudRoot.SetActive(true);
        dpadRoot.SetActive(true);
        levelText.text = "LEVEL " + level + " / " + total;
        hintText.text = hint;
        hintText.gameObject.SetActive(true);
        toastTimer = 0f;
        SetToastAlpha(0f);
    }

    public void HideHint() { hintText.gameObject.SetActive(false); }

    public void SetTimer(float seconds)
    {
        if (seconds < 0f) seconds = 0f;
        timerText.text = seconds.ToString("0.0");
        timerText.color = seconds < 10f ? new Color(1f, 0.45f, 0.4f, 1f) : White;
    }

    public void ShowToast(string text)
    {
        toastText.text = text;
        toastTimer = 1.6f;
        SetToastAlpha(1f);
    }

    public void ShowMessage(string title, string body, string labelA, Action actionA, string labelB, Action actionB)
    {
        messageRoot.SetActive(true);
        msgTitle.text = title;
        msgBody.text = body;
        msgLabelA.text = labelA;
        msgLabelB.text = labelB;
        msgActionA = actionA;
        msgActionB = actionB;
    }

    public void Tick()
    {
        if (toastTimer > 0f)
        {
            toastTimer -= Time.deltaTime;
            SetToastAlpha(Mathf.Clamp01(toastTimer / 0.5f));
        }
    }

    void SetToastAlpha(float a)
    {
        Color c = toastText.color;
        c.a = a;
        toastText.color = c;
    }
}
