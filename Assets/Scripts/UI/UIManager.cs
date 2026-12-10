using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace Jackstone
{
    public class UIManager : MonoBehaviour
    {
        [SerializeField] private GameManager game;
        [SerializeField] private Font font;

        private Canvas canvas;
        private GameObject hudRoot;
        private GameObject menuRoot;
        private GameObject resultRoot;
        private Text stageText;
        private Text countText;
        private Text hintText;
        private Text scoreText;
        private Text bestText;
        private Text menuTitle;
        private Text menuSubtitle;
        private Text menuBestText;
        private Text playLabel;
        private Text langLabel;
        private Text resultTitle;
        private Text resultReason;
        private Text resultScoreText;
        private Text nextLabel;
        private Button playButton;
        private Button nextButton;
        private Button langButton;

        private StageData currentStage;
        private int currentGrabs;
        private int currentRequired = 1;
        private int currentScore;
        private int currentBest;
        private string currentHintKey = "hintReady";
        private bool lastResultWon;
        private string lastReasonKey = string.Empty;
        private int lastResultScore;
        private int lastResultBest;
        private bool complete;

        private void Awake()
        {
            if (font == null)
            {
                font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
            }

            Build();
        }

        public void ShowMenu(int best)
        {
            complete = false;
            currentBest = best;

            if (hudRoot != null) hudRoot.SetActive(false);
            if (resultRoot != null) resultRoot.SetActive(false);
            if (menuRoot != null) menuRoot.SetActive(true);

            ApplyLanguage();
        }

        public void ShowHud()
        {
            complete = false;

            if (menuRoot != null) menuRoot.SetActive(false);
            if (resultRoot != null) resultRoot.SetActive(false);
            if (hudRoot != null) hudRoot.SetActive(true);

            ApplyLanguage();
        }

        public void SetStage(StageData stage, int grabs, int required, int score, int best)
        {
            currentStage = stage;
            currentGrabs = grabs;
            currentRequired = required;
            currentScore = score;
            currentBest = best;
            ApplyLanguage();
        }

        public void SetGrabs(int grabs, int required)
        {
            currentGrabs = grabs;
            currentRequired = required;

            if (countText != null)
            {
                countText.text = $"{Strings.Get("grab", LanguageOf())} {grabs}/{required}";
            }
        }

        public void SetHint(string key)
        {
            currentHintKey = key;

            if (hintText != null)
            {
                hintText.text = Strings.Get(key, LanguageOf());
            }
        }

        public void ShowResult(bool won, string reasonKey, int score, int best)
        {
            lastResultWon = won;
            lastReasonKey = reasonKey;
            lastResultScore = score;
            lastResultBest = best;
            complete = false;

            if (menuRoot != null) menuRoot.SetActive(false);
            if (hudRoot != null) hudRoot.SetActive(true);
            if (resultRoot != null) resultRoot.SetActive(true);

            ApplyLanguage();
        }

        public void ShowComplete(int score, int best)
        {
            complete = true;
            lastResultScore = score;
            lastResultBest = best;

            if (menuRoot != null) menuRoot.SetActive(false);
            if (hudRoot != null) hudRoot.SetActive(true);
            if (resultRoot != null) resultRoot.SetActive(true);

            ApplyLanguage();
        }

        public void RefreshLanguage()
        {
            ApplyLanguage();
            Debug.Log($"[Jackstone] UI language={LanguageOf()}");
        }

        private Language LanguageOf()
        {
            return game != null ? game.Language : Language.Filipino;
        }

        private void ApplyLanguage()
        {
            Language language = LanguageOf();

            if (menuTitle != null) menuTitle.text = Strings.Get("title", language);
            if (menuSubtitle != null) menuSubtitle.text = Strings.Get("subtitle", language);
            if (playLabel != null) playLabel.text = Strings.Get("play", language);
            if (langLabel != null) langLabel.text = Strings.Get("lang", language);
            if (menuBestText != null) menuBestText.text = $"{Strings.Get("best", language)} {currentBest}";

            if (stageText != null && currentStage != null)
            {
                string name = language == Language.Filipino ? currentStage.filipinoName : currentStage.englishName;
                stageText.text = $"{currentStage.stageNumber} \u00b7 {name.ToUpperInvariant()}";
            }

            if (countText != null) countText.text = $"{Strings.Get("grab", language)} {currentGrabs}/{currentRequired}";
            if (scoreText != null) scoreText.text = $"{Strings.Get("score", language)} {currentScore}";
            if (bestText != null) bestText.text = $"{Strings.Get("best", language)} {currentBest}";
            if (hintText != null) hintText.text = Strings.Get(currentHintKey, language);

            if (resultTitle != null)
            {
                resultTitle.text = complete
                    ? Strings.Get("complete", language)
                    : Strings.Get(lastResultWon ? "clear" : "fail", language);
            }

            if (resultReason != null)
            {
                resultReason.text = lastReasonKey.Length > 0 ? Strings.Get(lastReasonKey, language) : string.Empty;
            }

            if (nextLabel != null)
            {
                nextLabel.text = Strings.Get(complete ? "playAgain" : (lastResultWon ? "next" : "retry"), language);
            }

            if (resultScoreText != null)
            {
                resultScoreText.text = $"{Strings.Get("score", language)} {lastResultScore}    {Strings.Get("best", language)} {lastResultBest}";
            }
        }

        private void Build()
        {
            if (canvas != null)
            {
                return;
            }

            GameObject canvasGo = new GameObject("JackstoneCanvas", typeof(RectTransform), typeof(Canvas), typeof(CanvasScaler), typeof(GraphicRaycaster));
            canvasGo.transform.SetParent(transform, false);
            canvas = canvasGo.GetComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            canvas.sortingOrder = 10;

            CanvasScaler scaler = canvasGo.GetComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1080f, 1920f);
            scaler.screenMatchMode = CanvasScaler.ScreenMatchMode.MatchWidthOrHeight;
            scaler.matchWidthOrHeight = 0.5f;

            EnsureEventSystem();
            BuildHud(canvasGo.transform);
            BuildMenu(canvasGo.transform);
            BuildResult(canvasGo.transform);
            ApplyLanguage();
        }

        private void EnsureEventSystem()
        {
            if (EventSystem.current != null)
            {
                return;
            }

            GameObject eventSystem = new GameObject("EventSystem", typeof(EventSystem), typeof(UnityEngine.InputSystem.UI.InputSystemUIInputModule));
            eventSystem.transform.SetParent(transform, false);
        }

        private void BuildHud(Transform parent)
        {
            hudRoot = NewRoot("HUD", parent, null);

            stageText = NewText("Stage", hudRoot.transform, 54, new Color(1f, 0.95f, 0.85f), TextAnchor.MiddleCenter);
            Place(stageText.rectTransform, new Vector2(0.5f, 1f), new Vector2(0f, -105f), new Vector2(960f, 90f));

            countText = NewText("Count", hudRoot.transform, 48, new Color(1f, 0.82f, 0.35f), TextAnchor.MiddleCenter);
            Place(countText.rectTransform, new Vector2(0.5f, 1f), new Vector2(0f, -182f), new Vector2(960f, 70f));

            hintText = NewText("Hint", hudRoot.transform, 38, new Color(1f, 1f, 1f, 0.9f), TextAnchor.MiddleCenter);
            Place(hintText.rectTransform, new Vector2(0.5f, 1f), new Vector2(0f, -262f), new Vector2(960f, 100f));

            scoreText = NewText("Score", hudRoot.transform, 40, new Color(1f, 0.95f, 0.85f), TextAnchor.MiddleLeft);
            Place(scoreText.rectTransform, new Vector2(0f, 0f), new Vector2(40f, 90f), new Vector2(480f, 60f));
            scoreText.rectTransform.pivot = new Vector2(0f, 0.5f);

            bestText = NewText("Best", hudRoot.transform, 40, new Color(1f, 0.95f, 0.85f), TextAnchor.MiddleRight);
            Place(bestText.rectTransform, new Vector2(1f, 0f), new Vector2(-40f, 90f), new Vector2(480f, 60f));
            bestText.rectTransform.pivot = new Vector2(1f, 0.5f);
        }

        private void BuildMenu(Transform parent)
        {
            menuRoot = NewRoot("Menu", parent, new Color(0.09f, 0.06f, 0.05f, 0.86f));

            menuTitle = NewText("Title", menuRoot.transform, 108, new Color(1f, 0.78f, 0.32f), TextAnchor.MiddleCenter);
            Place(menuTitle.rectTransform, new Vector2(0.5f, 0.5f), new Vector2(0f, 330f), new Vector2(1000f, 150f));

            menuSubtitle = NewText("Subtitle", menuRoot.transform, 40, new Color(1f, 0.95f, 0.85f), TextAnchor.MiddleCenter);
            Place(menuSubtitle.rectTransform, new Vector2(0.5f, 0.5f), new Vector2(0f, 210f), new Vector2(1000f, 80f));

            menuBestText = NewText("MenuBest", menuRoot.transform, 38, new Color(1f, 0.85f, 0.55f), TextAnchor.MiddleCenter);
            Place(menuBestText.rectTransform, new Vector2(0.5f, 0.5f), new Vector2(0f, 120f), new Vector2(1000f, 70f));

            playButton = NewButton("PlayButton", menuRoot.transform, new Vector2(0f, -60f), new Vector2(440f, 150f), out playLabel);
            playButton.onClick.AddListener(OnPlayPressed);

            langButton = NewButton("LanguageButton", menuRoot.transform, new Vector2(0f, 130f), new Vector2(300f, 90f), out langLabel);
            RectTransform langRect = langButton.GetComponent<RectTransform>();
            langRect.anchorMin = new Vector2(0.5f, 0f);
            langRect.anchorMax = new Vector2(0.5f, 0f);
            langRect.anchoredPosition = new Vector2(0f, 130f);
            langButton.onClick.AddListener(OnLanguagePressed);

            Image langImage = langButton.GetComponent<Image>();
            langImage.color = new Color(0.32f, 0.22f, 0.16f, 1f);
            if (langLabel != null) langLabel.color = new Color(1f, 0.93f, 0.8f);
        }

        private void BuildResult(Transform parent)
        {
            resultRoot = NewRoot("Result", parent, new Color(0.05f, 0.03f, 0.02f, 0.82f));

            resultTitle = NewText("ResultTitle", resultRoot.transform, 92, new Color(1f, 0.78f, 0.32f), TextAnchor.MiddleCenter);
            Place(resultTitle.rectTransform, new Vector2(0.5f, 0.5f), new Vector2(0f, 300f), new Vector2(1040f, 140f));

            resultReason = NewText("ResultReason", resultRoot.transform, 40, new Color(1f, 0.95f, 0.85f), TextAnchor.MiddleCenter);
            Place(resultReason.rectTransform, new Vector2(0.5f, 0.5f), new Vector2(0f, 180f), new Vector2(960f, 100f));

            resultScoreText = NewText("ResultScore", resultRoot.transform, 42, new Color(1f, 0.85f, 0.55f), TextAnchor.MiddleCenter);
            Place(resultScoreText.rectTransform, new Vector2(0.5f, 0.5f), new Vector2(0f, 60f), new Vector2(1000f, 80f));

            nextButton = NewButton("NextButton", resultRoot.transform, new Vector2(0f, -160f), new Vector2(460f, 140f), out nextLabel);
            nextButton.onClick.AddListener(OnNextPressed);

            resultRoot.SetActive(false);
        }

        private void OnPlayPressed()
        {
            if (game != null)
            {
                game.StartGame();
            }
        }

        private void OnNextPressed()
        {
            if (game == null)
            {
                return;
            }

            if (complete)
            {
                game.StartGame();
            }
            else
            {
                game.Advance();
            }
        }

        private void OnLanguagePressed()
        {
            if (game != null)
            {
                game.ToggleLanguage();
            }
        }

        private GameObject NewRoot(string name, Transform parent, Color? background)
        {
            GameObject go = new GameObject(name, typeof(RectTransform));
            go.transform.SetParent(parent, false);
            RectTransform rect = go.GetComponent<RectTransform>();
            rect.anchorMin = Vector2.zero;
            rect.anchorMax = Vector2.one;
            rect.offsetMin = Vector2.zero;
            rect.offsetMax = Vector2.zero;

            if (background.HasValue)
            {
                Image image = go.AddComponent<Image>();
                image.color = background.Value;
                image.raycastTarget = true;
            }

            return go;
        }

        private Text NewText(string name, Transform parent, int size, Color color, TextAnchor anchor)
        {
            GameObject go = new GameObject(name, typeof(RectTransform));
            go.transform.SetParent(parent, false);
            Text text = go.AddComponent<Text>();
            text.font = font;
            text.fontSize = size;
            text.color = color;
            text.alignment = anchor;
            text.horizontalOverflow = HorizontalWrapMode.Wrap;
            text.verticalOverflow = VerticalWrapMode.Overflow;
            text.raycastTarget = false;
            text.supportRichText = false;
            return text;
        }

        private Button NewButton(string name, Transform parent, Vector2 position, Vector2 size, out Text label)
        {
            GameObject go = new GameObject(name, typeof(RectTransform), typeof(Image), typeof(Button));
            go.transform.SetParent(parent, false);

            RectTransform rect = go.GetComponent<RectTransform>();
            rect.anchorMin = new Vector2(0.5f, 0.5f);
            rect.anchorMax = new Vector2(0.5f, 0.5f);
            rect.pivot = new Vector2(0.5f, 0.5f);
            rect.anchoredPosition = position;
            rect.sizeDelta = size;

            Image image = go.GetComponent<Image>();
            image.color = new Color(0.93f, 0.53f, 0.2f, 1f);

            Button button = go.GetComponent<Button>();
            button.targetGraphic = image;
            ColorBlock colors = button.colors;
            colors.normalColor = Color.white;
            colors.highlightedColor = new Color(1f, 0.82f, 0.7f);
            colors.pressedColor = new Color(0.85f, 0.7f, 0.6f);
            button.colors = colors;

            label = NewText("Label", go.transform, 46, new Color(0.12f, 0.07f, 0.04f), TextAnchor.MiddleCenter);
            RectTransform labelRect = label.rectTransform;
            labelRect.anchorMin = Vector2.zero;
            labelRect.anchorMax = Vector2.one;
            labelRect.offsetMin = Vector2.zero;
            labelRect.offsetMax = Vector2.zero;
            return button;
        }

        private static void Place(RectTransform rect, Vector2 anchor, Vector2 position, Vector2 size)
        {
            rect.anchorMin = anchor;
            rect.anchorMax = anchor;
            rect.pivot = new Vector2(0.5f, 0.5f);
            rect.anchoredPosition = position;
            rect.sizeDelta = size;
        }
    }
}
