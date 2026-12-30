using UnityEngine;
using UnityEngine.UI;

// Shown only from A's approved post-message Credits button; no run state or Replay action.
public sealed class ChapterCreditsOverlay : MonoBehaviour
{
    [SerializeField] private TextAsset credits;
    [SerializeField] private Font font;
    private GameObject panel;
    public bool IsOpen => panel && panel.activeSelf;
    public void SetCredits(TextAsset source) { credits = source; }
    public void SetFont(Font source) { font = source; }
    public bool Show()
    {
        if (!font || !credits || string.IsNullOrWhiteSpace(credits.text)) return false;
        if (!panel) Build(); panel.SetActive(true); return true;
    }
    public void Hide() { if (panel) panel.SetActive(false); }
    private static RectTransform Rect(Transform parent, string name, Vector2 size, Vector2 position)
    {
        var r = new GameObject(name, typeof(RectTransform)).GetComponent<RectTransform>(); r.SetParent(parent, false);
        r.anchorMin = r.anchorMax = new Vector2(.5f,.5f); r.sizeDelta = size; r.anchoredPosition = position; return r;
    }
    private Text Label(Transform parent, string name, string words, Vector2 size, Vector2 position, int fontSize)
    {
        var text = Rect(parent, name, size, position).gameObject.AddComponent<Text>();
        text.font = font; text.fontSize = fontSize;
        text.text = words; text.color = new Color(.16f,.19f,.22f); text.raycastTarget = false; return text;
    }
    private void Build()
    {
        var root = new GameObject("HA04 Credits", typeof(Canvas), typeof(CanvasScaler), typeof(GraphicRaycaster));
        root.transform.SetParent(transform, false); root.GetComponent<Canvas>().renderMode = RenderMode.ScreenSpaceOverlay;
        root.GetComponent<Canvas>().sortingOrder = 150;
        var scale = root.GetComponent<CanvasScaler>(); scale.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize; scale.referenceResolution = new Vector2(1280,720);
        panel = root; var background = Rect(root.transform, "Credits panel", new Vector2(1080,640), Vector2.zero).gameObject.AddComponent<Image>(); background.color = new Color(1,.94f,.81f);
        Label(background.transform,"Title","Credits",new Vector2(940,55),new Vector2(0,270),32).alignment = TextAnchor.MiddleCenter;
        var viewport = Rect(background.transform,"Viewport",new Vector2(960,430),new Vector2(0,0));
        viewport.gameObject.AddComponent<Image>().color = new Color(1,.94f,.81f); viewport.gameObject.AddComponent<Mask>().showMaskGraphic = false;
        var body = Label(viewport,"Credit notices",credits.text,new Vector2(920,430),Vector2.zero,23);
        body.rectTransform.anchorMin = new Vector2(.5f,1); body.rectTransform.anchorMax = new Vector2(.5f,1); body.rectTransform.pivot = new Vector2(.5f,1); body.rectTransform.anchoredPosition = Vector2.zero;
        body.horizontalOverflow = HorizontalWrapMode.Wrap; body.verticalOverflow = VerticalWrapMode.Overflow;
        var fitter = body.gameObject.AddComponent<ContentSizeFitter>(); fitter.verticalFit = ContentSizeFitter.FitMode.PreferredSize;
        var scroll = viewport.gameObject.AddComponent<ScrollRect>(); scroll.viewport = viewport; scroll.content = body.rectTransform; scroll.horizontal = false; scroll.vertical = true; scroll.movementType = ScrollRect.MovementType.Clamped;
        var backImage = Rect(background.transform,"Back",new Vector2(220,55),new Vector2(0,-270)).gameObject.AddComponent<Image>(); backImage.color = new Color(.21f,.46f,.44f);
        var back = backImage.gameObject.AddComponent<Button>(); back.navigation = new Navigation {mode=Navigation.Mode.None}; back.onClick.AddListener(Hide);
        Label(backImage.transform,"Caption","Back",new Vector2(200,50),Vector2.zero,25).alignment = TextAnchor.MiddleCenter;
    }
    private void OnDisable() => Hide();
}