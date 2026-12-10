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
        private GameObject powerRoot;
        private Image powerFill;
        private Text ratingText;
        private Text menuTitle;
        private Text menuSubtitle;
        private Text menuBestText;
        private Text playLabel;
        private Text resultTitle;
        private Text resultReason;
        private Text resultScoreText;
        private Text nextLabel;
        private Button playButton;
        private Button nextButton;
        private Text menuVersionText;
        private GameObject howToRoot;
        private GameObject creditsRoot;
        private GameObject pauseRoot;

        private const float ResetArmSeconds = 4f;

        private GameObject profileRoot;
        private InputField profileNameField;
        private Text profileStatus;
        private Text profileRecord;
        private Text profileBoard;
        private Text profileResetLabel;
        private bool resetArmed;
        private float resetArmedAt;

        private StageData currentStage;
        private int currentGrabs;
        private int currentRequired = 1;
        private int currentScore;
        private int currentBest;
        private string currentHintKey = "hintReady";
        private bool lastResultWon;
        private string lastReason = string.Empty;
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
            if (profileRoot != null) profileRoot.SetActive(false);
            if (howToRoot != null) howToRoot.SetActive(false);
            if (creditsRoot != null) creditsRoot.SetActive(false);
            if (pauseRoot != null) pauseRoot.SetActive(false);
            if (menuRoot != null) menuRoot.SetActive(true);

            ApplyText();
        }

        public void ShowHud()
        {
            complete = false;
            SetPower(0f);
            SetRating(string.Empty, Color.white);

            if (menuRoot != null) menuRoot.SetActive(false);
            if (resultRoot != null) resultRoot.SetActive(false);
            if (profileRoot != null) profileRoot.SetActive(false);
            if (hudRoot != null) hudRoot.SetActive(true);

            ApplyText();
        }

        public void SetStage(StageData stage, int grabs, int required, int score, int best)
        {
            currentStage = stage;
            currentGrabs = grabs;
            currentRequired = required;
            currentScore = score;
            currentBest = best;
            ApplyText();
        }

        public void SetGrabs(int grabs, int required)
        {
            currentGrabs = grabs;
            currentRequired = required;

            if (countText != null)
            {
                countText.text = $"{Strings.Get("grab")} {grabs}/{required}";
            }
        }

        public void SetHint(string key)
        {
            currentHintKey = key;

            if (hintText != null)
            {
                hintText.text = Strings.Get(key);
            }
        }

        public void ShowResult(bool won, string reason, int score, int best)
        {
            lastResultWon = won;
            lastReason = reason;
            lastResultScore = score;
            lastResultBest = best;
            currentScore = score;
            currentBest = best;
            complete = false;

            if (menuRoot != null) menuRoot.SetActive(false);
            if (hudRoot != null) hudRoot.SetActive(true);
            if (profileRoot != null) profileRoot.SetActive(false);
            if (resultRoot != null) resultRoot.SetActive(true);

            ApplyText();
        }

        public void ShowComplete(int score, int best)
        {
            complete = true;
            lastResultScore = score;
            lastResultBest = best;
            currentScore = score;
            currentBest = best;

            if (menuRoot != null) menuRoot.SetActive(false);
            if (hudRoot != null) hudRoot.SetActive(true);
            if (profileRoot != null) profileRoot.SetActive(false);
            if (resultRoot != null) resultRoot.SetActive(true);

            ApplyText();
        }

        private void ApplyText()
        {
            if (menuTitle != null) menuTitle.text = Strings.Get("title");
            if (menuSubtitle != null) menuSubtitle.text = Strings.Get("subtitle");
            if (playLabel != null) playLabel.text = Strings.Get("play");
            if (menuBestText != null) menuBestText.text = $"{Strings.Get("best")} {currentBest}";

            if (stageText != null && currentStage != null)
            {
                stageText.text = $"{currentStage.stageNumber} \u00b7 {currentStage.stageName.ToUpperInvariant()}";
            }

            if (countText != null) countText.text = $"{Strings.Get("grab")} {currentGrabs}/{currentRequired}";
            if (scoreText != null) scoreText.text = $"{Strings.Get("score")} {currentScore}";
            if (bestText != null) bestText.text = $"{Strings.Get("best")} {currentBest}";
            if (hintText != null) hintText.text = Strings.Get(currentHintKey);

            if (resultTitle != null)
            {
                resultTitle.text = complete
                    ? Strings.Get("complete")
                    : Strings.Get(lastResultWon ? "clear" : "fail");
            }

            if (resultReason != null)
            {
                resultReason.text = lastReason;
            }

            if (nextLabel != null)
            {
                nextLabel.text = Strings.Get(complete ? "playAgain" : (lastResultWon ? "next" : "retry"));
            }

            if (resultScoreText != null)
            {
                resultScoreText.text = $"{Strings.Get("score")} {lastResultScore}    {Strings.Get("best")} {lastResultBest}";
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
            BuildProfile(canvasGo.transform);
            BuildHowTo(canvasGo.transform);
            BuildCredits(canvasGo.transform);
            BuildPause(canvasGo.transform);
            ApplyText();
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

            AddHudBar("HudBarTop", hudRoot.transform, true, 330f);
            AddHudBar("HudBarBottom", hudRoot.transform, false, 170f);

            GameObject bar = new GameObject("PowerBar", typeof(RectTransform), typeof(Image));
            bar.transform.SetParent(hudRoot.transform, false);
            Place(bar.GetComponent<RectTransform>(), new Vector2(0.5f, 0f), new Vector2(0f, 168f), new Vector2(700f, 26f));
            bar.GetComponent<Image>().color = new Color(0f, 0f, 0f, 0.45f);

            GameObject fill = new GameObject("Fill", typeof(RectTransform), typeof(Image));
            fill.transform.SetParent(bar.transform, false);
            RectTransform fillRect = fill.GetComponent<RectTransform>();
            fillRect.anchorMin = Vector2.zero;
            fillRect.anchorMax = Vector2.one;
            fillRect.offsetMin = Vector2.zero;
            fillRect.offsetMax = Vector2.zero;
            powerFill = fill.GetComponent<Image>();
            powerFill.type = Image.Type.Filled;
            powerFill.fillMethod = Image.FillMethod.Horizontal;
            powerFill.fillAmount = 0f;
            powerFill.color = new Color(1f, 0.86f, 0.4f);
            powerRoot = bar;
            bar.SetActive(false);

            stageText = NewText("Stage", hudRoot.transform, 54, new Color(0.92f, 0.97f, 1f), TextAnchor.MiddleCenter);
            Place(stageText.rectTransform, new Vector2(0.5f, 1f), new Vector2(0f, -105f), new Vector2(960f, 90f));

            countText = NewText("Count", hudRoot.transform, 48, new Color(1f, 0.86f, 0.4f), TextAnchor.MiddleCenter);
            Place(countText.rectTransform, new Vector2(0.5f, 1f), new Vector2(0f, -182f), new Vector2(960f, 70f));

            hintText = NewText("Hint", hudRoot.transform, 38, new Color(1f, 1f, 1f, 0.9f), TextAnchor.MiddleCenter);
            Place(hintText.rectTransform, new Vector2(0.5f, 1f), new Vector2(0f, -262f), new Vector2(960f, 100f));

            scoreText = NewText("Score", hudRoot.transform, 40, new Color(0.92f, 0.97f, 1f), TextAnchor.MiddleLeft);
            Place(scoreText.rectTransform, new Vector2(0f, 0f), new Vector2(40f, 90f), new Vector2(480f, 60f));
            scoreText.rectTransform.pivot = new Vector2(0f, 0.5f);

            bestText = NewText("Best", hudRoot.transform, 40, new Color(0.92f, 0.97f, 1f), TextAnchor.MiddleRight);
            Place(bestText.rectTransform, new Vector2(1f, 0f), new Vector2(-40f, 90f), new Vector2(480f, 60f));
            bestText.rectTransform.pivot = new Vector2(1f, 0.5f);

            ratingText = NewText("Rating", hudRoot.transform, 64, Color.white, TextAnchor.MiddleCenter);
            Place(ratingText.rectTransform, new Vector2(0.5f, 1f), new Vector2(0f, -352f), new Vector2(960f, 90f));
            ratingText.gameObject.SetActive(false);

            Text pauseLabel;
            Button pauseButton = NewButton("PauseButton", hudRoot.transform, Vector2.zero, new Vector2(220f, 150f), out pauseLabel);
            Place(pauseButton.GetComponent<RectTransform>(), new Vector2(0f, 1f), new Vector2(130f, -92f), new Vector2(220f, 150f));
            pauseLabel.text = Strings.Get("pause");
            pauseLabel.fontSize = 40;
            pauseButton.onClick.AddListener(OnPausePressed);
        }

        public static readonly Color HudBackdrop = new Color(0.03f, 0.07f, 0.16f, 0.62f);

        private static void AddHudBar(string name, Transform parent, bool top, float height)
        {
            GameObject bar = new GameObject(name, typeof(RectTransform), typeof(Image));
            bar.transform.SetParent(parent, false);

            RectTransform rect = bar.GetComponent<RectTransform>();

            if (top)
            {
                Place(rect, new Vector2(0.5f, 1f), new Vector2(0f, -height * 0.5f), new Vector2(1080f, height));
            }
            else
            {
                Place(rect, new Vector2(0.5f, 0f), new Vector2(0f, height * 0.5f), new Vector2(1080f, height));
            }

            Image image = bar.GetComponent<Image>();
            image.color = HudBackdrop;
            image.raycastTarget = false;
        }

        public void SetPower(float value01)
        {
            if (powerRoot != null)
            {
                powerRoot.SetActive(value01 > 0.001f);
            }

            if (powerFill != null)
            {
                powerFill.fillAmount = Mathf.Clamp01(value01);
            }
        }

        public void SetRating(string text, Color color)
        {
            if (ratingText == null)
            {
                return;
            }

            ratingText.text = text;
            ratingText.color = color;
            ratingText.gameObject.SetActive(!string.IsNullOrEmpty(text));
        }

        private void BuildMenu(Transform parent)
        {
            menuRoot = NewRoot("Menu", parent, new Color(0.03f, 0.07f, 0.16f, 0.9f));

            menuTitle = NewText("Title", menuRoot.transform, 108, new Color(0.55f, 0.8f, 1f), TextAnchor.MiddleCenter);
            Place(menuTitle.rectTransform, new Vector2(0.5f, 0.5f), new Vector2(0f, 330f), new Vector2(1000f, 150f));

            menuSubtitle = NewText("Subtitle", menuRoot.transform, 40, new Color(0.9f, 0.96f, 1f), TextAnchor.MiddleCenter);
            Place(menuSubtitle.rectTransform, new Vector2(0.5f, 0.5f), new Vector2(0f, 210f), new Vector2(1000f, 80f));

            menuBestText = NewText("MenuBest", menuRoot.transform, 38, new Color(1f, 0.86f, 0.4f), TextAnchor.MiddleCenter);
            Place(menuBestText.rectTransform, new Vector2(0.5f, 0.5f), new Vector2(0f, 120f), new Vector2(1000f, 70f));

            playButton = NewButton("PlayButton", menuRoot.transform, new Vector2(0f, -60f), new Vector2(440f, 150f), out playLabel);
            playButton.onClick.AddListener(OnPlayPressed);

            Text profileLabel;
            Button profileButton = NewButton("ProfileButton", menuRoot.transform, new Vector2(0f, -250f), new Vector2(400f, 110f), out profileLabel);
            profileLabel.text = Strings.Get("profile");
            profileButton.onClick.AddListener(OnProfilePressed);

            Text howToLabel;
            Button howToButton = NewButton("HowToButton", menuRoot.transform, new Vector2(0f, -380f), new Vector2(400f, 110f), out howToLabel);
            howToLabel.text = Strings.Get("howTo");
            howToButton.onClick.AddListener(OnHowToPressed);

            Text creditsLabel;
            Button creditsButton = NewButton("CreditsButton", menuRoot.transform, new Vector2(0f, -510f), new Vector2(400f, 110f), out creditsLabel);
            creditsLabel.text = Strings.Get("credits");
            creditsButton.onClick.AddListener(OnCreditsPressed);

            Text exitLabel;
            Button exitButton = NewButton("ExitButton", menuRoot.transform, new Vector2(0f, -640f), new Vector2(400f, 110f), out exitLabel);
            exitLabel.text = Strings.Get("exit");
            exitButton.onClick.AddListener(OnExitPressed);

            menuVersionText = NewText("Version", menuRoot.transform, 32, new Color(0.85f, 0.92f, 1f, 0.85f), TextAnchor.MiddleCenter);
            Place(menuVersionText.rectTransform, new Vector2(0.5f, 0f), new Vector2(0f, 60f), new Vector2(900f, 50f));
            menuVersionText.text = "v" + Application.version;
        }

        public void ShowProfile()
        {
            complete = false;

            if (hudRoot != null) hudRoot.SetActive(false);
            if (resultRoot != null) resultRoot.SetActive(false);
            if (menuRoot != null) menuRoot.SetActive(false);
            if (profileRoot != null) profileRoot.SetActive(true);

            DisarmReset();
            if (profileNameField != null)
            {
                profileNameField.text = PlayerProfile.PlayerName;
            }

            SetProfileStatus(Strings.Get("profileTip"));
            RefreshProfile();
        }

        public void RefreshProfile()
        {
            if (profileRecord != null)
            {
                string last = string.IsNullOrEmpty(PlayerProfile.LastPlayedUtc)
                    ? Strings.Get("neverPlayed")
                    : $"{Strings.Get("lastPlayed")} {PlayerProfile.LastPlayedUtc.Replace('T', ' ').Replace("Z", string.Empty)}";

                profileRecord.text =
                    $"{Strings.Get("runs")} {PlayerProfile.Runs}    {Strings.Get("clears")} {PlayerProfile.Clears}    {Strings.Get("misses")} {PlayerProfile.TotalMisses}\n" +
                    $"{Strings.Get("best")} {PlayerProfile.BestScore}\n" +
                    last;
            }

            if (profileBoard != null)
            {
                if (PlayerProfile.BestRuns.Count == 0)
                {
                    profileBoard.text = Strings.Get("noRuns");
                }
                else
                {
                    System.Text.StringBuilder builder = new System.Text.StringBuilder();
                    for (int i = 0; i < PlayerProfile.BestRuns.Count; i++)
                    {
                        if (i > 0)
                        {
                            builder.Append('\n');
                        }

                        builder.Append(PlayerProfile.BoardLine(i + 1, PlayerProfile.BestRuns[i]));
                    }

                    profileBoard.text = builder.ToString();
                }
            }
        }

        private void OnProfilePressed()
        {
            if (game != null)
            {
                game.ShowProfile();
            }
        }

        private void OnProfileSave()
        {
            string typed = profileNameField != null ? profileNameField.text : string.Empty;
            bool ok = PlayerProfile.SetName(typed);

            if (profileNameField != null)
            {
                profileNameField.text = PlayerProfile.PlayerName;
            }

            SetProfileStatus(ok
                ? $"{Strings.Get("savedAs")} {PlayerProfile.PlayerName}"
                : Strings.Get("saveFailed") + PlayerProfile.LastError);
            RefreshProfile();
            Debug.Log($"[Jacks] Profile save pressed ok={ok} name={PlayerProfile.PlayerName}");
        }

        private void OnProfileReset()
        {
            if (!resetArmed)
            {
                resetArmed = true;
                resetArmedAt = Time.unscaledTime;
                if (profileResetLabel != null) profileResetLabel.text = Strings.Get("pressAgain");
                SetProfileStatus(Strings.Get("resetConfirm"));
                Debug.Log("[Jacks] Profile reset armed");
                return;
            }

            if (Time.unscaledTime - resetArmedAt > ResetArmSeconds)
            {
                DisarmReset();
                SetProfileStatus(Strings.Get("resetExpired"));
                Debug.Log("[Jacks] Profile reset expired, nothing erased");
                return;
            }

            bool ok = PlayerProfile.ResetProfile();
            DisarmReset();

            if (profileNameField != null)
            {
                profileNameField.text = PlayerProfile.PlayerName;
            }

            SetProfileStatus(ok ? Strings.Get("resetDone") : Strings.Get("saveFailed") + PlayerProfile.LastError);
            RefreshProfile();
            Debug.Log($"[Jacks] Profile reset confirmed ok={ok}");
        }

        private void OnProfileBack()
        {
            if (game != null)
            {
                game.CloseProfile();
            }
        }

        private void DisarmReset()
        {
            resetArmed = false;
            if (profileResetLabel != null)
            {
                profileResetLabel.text = Strings.Get("reset");
            }
        }

        private void SetProfileStatus(string text)
        {
            if (profileStatus != null)
            {
                profileStatus.text = text;
            }
        }

        private void BuildResult(Transform parent)
        {
            resultRoot = NewRoot("Result", parent, new Color(0.02f, 0.05f, 0.12f, 0.85f));

            resultTitle = NewText("ResultTitle", resultRoot.transform, 92, new Color(0.55f, 0.8f, 1f), TextAnchor.MiddleCenter);
            Place(resultTitle.rectTransform, new Vector2(0.5f, 0.5f), new Vector2(0f, 300f), new Vector2(1040f, 140f));

            resultReason = NewText("ResultReason", resultRoot.transform, 40, new Color(0.9f, 0.96f, 1f), TextAnchor.MiddleCenter);
            Place(resultReason.rectTransform, new Vector2(0.5f, 0.5f), new Vector2(0f, 180f), new Vector2(960f, 100f));

            resultScoreText = NewText("ResultScore", resultRoot.transform, 42, new Color(1f, 0.86f, 0.4f), TextAnchor.MiddleCenter);
            Place(resultScoreText.rectTransform, new Vector2(0.5f, 0.5f), new Vector2(0f, 60f), new Vector2(1000f, 80f));

            nextButton = NewButton("NextButton", resultRoot.transform, new Vector2(0f, -160f), new Vector2(460f, 140f), out nextLabel);
            nextButton.onClick.AddListener(OnNextPressed);

            resultRoot.SetActive(false);
        }

        private void BuildProfile(Transform parent)
        {
            profileRoot = NewRoot("Panel_Profile", parent, new Color(0.03f, 0.07f, 0.16f, 1f));

            Text title = NewText("ProfileTitle", profileRoot.transform, 84, new Color(0.55f, 0.8f, 1f), TextAnchor.MiddleCenter);
            Place(title.rectTransform, new Vector2(0.5f, 0.5f), new Vector2(0f, 720f), new Vector2(900f, 110f));
            title.text = Strings.Get("profile");

            Text hint = NewText("ProfileHintText", profileRoot.transform, 32, new Color(0.9f, 0.96f, 1f, 0.85f), TextAnchor.MiddleCenter);
            Place(hint.rectTransform, new Vector2(0.5f, 0.5f), new Vector2(0f, 630f), new Vector2(940f, 70f));
            hint.text = Strings.Get("profileHint");

            profileNameField = NewInputField("NameField", profileRoot.transform, new Vector2(0f, 520f), new Vector2(880f, 120f));

            profileStatus = NewText("ProfileStatus", profileRoot.transform, 30, new Color(1f, 0.86f, 0.4f), TextAnchor.MiddleCenter);
            Place(profileStatus.rectTransform, new Vector2(0.5f, 0.5f), new Vector2(0f, 410f), new Vector2(960f, 80f));

            profileRecord = NewText("ProfileRecord", profileRoot.transform, 38, new Color(0.92f, 0.97f, 1f), TextAnchor.MiddleCenter);
            Place(profileRecord.rectTransform, new Vector2(0.5f, 0.5f), new Vector2(0f, 280f), new Vector2(980f, 200f));

            Text boardTitle = NewText("BoardTitle", profileRoot.transform, 38, new Color(0.55f, 0.8f, 1f), TextAnchor.MiddleCenter);
            Place(boardTitle.rectTransform, new Vector2(0.5f, 0.5f), new Vector2(0f, 140f), new Vector2(900f, 60f));
            boardTitle.text = Strings.Get("bestRuns");

            profileBoard = NewText("BoardText", profileRoot.transform, 34, new Color(0.92f, 0.97f, 1f), TextAnchor.UpperCenter);
            Place(profileBoard.rectTransform, new Vector2(0.5f, 0.5f), new Vector2(0f, -20f), new Vector2(900f, 290f));

            Text saveLabel;
            Button saveButton = NewButton("SaveButton", profileRoot.transform, new Vector2(-235f, -260f), new Vector2(400f, 110f), out saveLabel);
            saveLabel.text = Strings.Get("save");
            saveButton.onClick.AddListener(OnProfileSave);

            Button resetButton = NewButton("ResetButton", profileRoot.transform, new Vector2(235f, -260f), new Vector2(400f, 110f), out profileResetLabel);
            profileResetLabel.text = Strings.Get("reset");
            resetButton.onClick.AddListener(OnProfileReset);

            Text backLabel;
            Button backButton = NewButton("BackButton", profileRoot.transform, new Vector2(0f, -420f), new Vector2(400f, 110f), out backLabel);
            backLabel.text = Strings.Get("back");
            backButton.onClick.AddListener(OnProfileBack);

            profileRoot.SetActive(false);
        }

        private void BuildHowTo(Transform parent)
        {
            howToRoot = NewRoot("Panel_HowTo", parent, new Color(0.03f, 0.07f, 0.16f, 1f));

            Text title = NewText("HowToTitle", howToRoot.transform, 72, new Color(0.55f, 0.8f, 1f), TextAnchor.MiddleCenter);
            Place(title.rectTransform, new Vector2(0.5f, 0.5f), new Vector2(0f, 800f), new Vector2(900f, 110f));
            title.text = Strings.Get("howTo");

            Text body = NewText("HowToBody", howToRoot.transform, 34, new Color(0.92f, 0.97f, 1f), TextAnchor.UpperLeft);
            Place(body.rectTransform, new Vector2(0.5f, 0.5f), new Vector2(0f, 120f), new Vector2(940f, 1220f));
            body.text = Strings.Get("howToBody");

            Text backLabel;
            Button back = NewButton("HowToBackButton", howToRoot.transform, new Vector2(0f, -760f), new Vector2(420f, 130f), out backLabel);
            backLabel.text = Strings.Get("back");
            back.onClick.AddListener(OnPanelBack);

            howToRoot.SetActive(false);
        }

        private void BuildCredits(Transform parent)
        {
            creditsRoot = NewRoot("Panel_Credits", parent, new Color(0.03f, 0.07f, 0.16f, 1f));

            Text title = NewText("CreditsTitle", creditsRoot.transform, 72, new Color(0.55f, 0.8f, 1f), TextAnchor.MiddleCenter);
            Place(title.rectTransform, new Vector2(0.5f, 0.5f), new Vector2(0f, 800f), new Vector2(900f, 110f));
            title.text = Strings.Get("credits");

            Text body = NewText("CreditsBody", creditsRoot.transform, 34, new Color(0.92f, 0.97f, 1f), TextAnchor.UpperLeft);
            Place(body.rectTransform, new Vector2(0.5f, 0.5f), new Vector2(0f, 110f), new Vector2(940f, 1240f));
            body.text = Strings.Get("creditsBody");

            Text build = NewText("CreditsBuild", creditsRoot.transform, 30, new Color(1f, 0.86f, 0.4f), TextAnchor.MiddleCenter);
            Place(build.rectTransform, new Vector2(0.5f, 0.5f), new Vector2(0f, -660f), new Vector2(940f, 60f));
            build.text = "BUILD v" + Application.version;

            Text backLabel;
            Button back = NewButton("CreditsBackButton", creditsRoot.transform, new Vector2(0f, -790f), new Vector2(420f, 130f), out backLabel);
            backLabel.text = Strings.Get("back");
            back.onClick.AddListener(OnPanelBack);

            creditsRoot.SetActive(false);
        }

        private void BuildPause(Transform parent)
        {
            pauseRoot = NewRoot("Panel_Pause", parent, new Color(0.02f, 0.05f, 0.12f, 0.94f));

            Text title = NewText("PauseTitle", pauseRoot.transform, 92, new Color(0.55f, 0.8f, 1f), TextAnchor.MiddleCenter);
            Place(title.rectTransform, new Vector2(0.5f, 0.5f), new Vector2(0f, 470f), new Vector2(900f, 130f));
            title.text = Strings.Get("paused");

            Text body = NewText("PauseBody", pauseRoot.transform, 38, new Color(0.9f, 0.96f, 1f), TextAnchor.MiddleCenter);
            Place(body.rectTransform, new Vector2(0.5f, 0.5f), new Vector2(0f, 250f), new Vector2(940f, 280f));
            body.text = Strings.Get("pauseBody");

            Text resumeLabel;
            Button resume = NewButton("ResumeButton", pauseRoot.transform, new Vector2(0f, -40f), new Vector2(480f, 140f), out resumeLabel);
            resumeLabel.text = Strings.Get("resume");
            resume.onClick.AddListener(OnResumePressed);

            Text restartLabel;
            Button restart = NewButton("RestartButton", pauseRoot.transform, new Vector2(0f, -220f), new Vector2(480f, 140f), out restartLabel);
            restartLabel.text = Strings.Get("restartRun");
            restart.onClick.AddListener(OnRestartRunPressed);

            Text quitLabel;
            Button quit = NewButton("QuitToTitleButton", pauseRoot.transform, new Vector2(0f, -400f), new Vector2(480f, 140f), out quitLabel);
            quitLabel.text = Strings.Get("quitToTitle");
            quit.onClick.AddListener(OnQuitToTitlePressed);

            pauseRoot.SetActive(false);
        }

        public void ShowPause()
        {
            if (pauseRoot != null)
            {
                pauseRoot.SetActive(true);
            }
        }

        public void ShowHowTo()
        {
            OnHowToPressed();
        }

        public void ShowCredits()
        {
            OnCreditsPressed();
        }

        public void BackToMenu()
        {
            OnPanelBack();
        }

        public void HidePause()
        {
            if (pauseRoot != null)
            {
                pauseRoot.SetActive(false);
            }
        }

        private void OnPausePressed()
        {
            if (game != null)
            {
                game.PauseGame();
            }
        }

        private void OnResumePressed()
        {
            if (game != null)
            {
                game.ResumeGame();
            }
        }

        private void OnRestartRunPressed()
        {
            if (game != null)
            {
                game.RestartRun();
            }
        }

        private void OnQuitToTitlePressed()
        {
            if (game != null)
            {
                game.QuitToTitle();
            }
        }

        private void OnHowToPressed()
        {
            if (menuRoot != null) menuRoot.SetActive(false);
            if (howToRoot != null) howToRoot.SetActive(true);
            Debug.Log("[Jacks] How to play opened");
        }

        private void OnCreditsPressed()
        {
            if (menuRoot != null) menuRoot.SetActive(false);
            if (creditsRoot != null) creditsRoot.SetActive(true);
            Debug.Log("[Jacks] Credits opened");
        }

        private void OnPanelBack()
        {
            if (howToRoot != null) howToRoot.SetActive(false);
            if (creditsRoot != null) creditsRoot.SetActive(false);
            if (menuRoot != null) menuRoot.SetActive(true);
            Debug.Log("[Jacks] Returned to the title screen");
        }

        private void OnExitPressed()
        {
            if (game != null)
            {
                game.QuitApplication();
            }
        }

        private InputField NewInputField(string name, Transform parent, Vector2 position, Vector2 size)
        {
            GameObject go = new GameObject(name, typeof(RectTransform), typeof(Image), typeof(InputField));
            go.transform.SetParent(parent, false);

            RectTransform rect = go.GetComponent<RectTransform>();
            rect.anchorMin = new Vector2(0.5f, 0.5f);
            rect.anchorMax = new Vector2(0.5f, 0.5f);
            rect.pivot = new Vector2(0.5f, 0.5f);
            rect.anchoredPosition = position;
            rect.sizeDelta = size;

            Image image = go.GetComponent<Image>();
            image.color = new Color(1f, 1f, 1f, 0.12f);

            Text text = NewText("Text", go.transform, 44, Color.white, TextAnchor.MiddleLeft);
            Stretch(text.rectTransform);
            text.supportRichText = false;
            text.horizontalOverflow = HorizontalWrapMode.Overflow;

            Text placeholder = NewText("Placeholder", go.transform, 44, new Color(1f, 1f, 1f, 0.45f), TextAnchor.MiddleLeft);
            Stretch(placeholder.rectTransform);
            placeholder.text = Strings.Get("nameLabel");

            InputField field = go.GetComponent<InputField>();
            field.targetGraphic = image;
            field.textComponent = text;
            field.placeholder = placeholder;
            field.characterLimit = PlayerProfile.MaxNameLength;
            field.lineType = InputField.LineType.SingleLine;
            field.contentType = InputField.ContentType.Standard;
            return field;
        }

        private static void Stretch(RectTransform rect)
        {
            rect.anchorMin = Vector2.zero;
            rect.anchorMax = Vector2.one;
            rect.offsetMin = new Vector2(28f, 0f);
            rect.offsetMax = new Vector2(-28f, 0f);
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
            image.color = new Color(0.13f, 0.42f, 0.85f, 1f);

            Button button = go.GetComponent<Button>();
            button.targetGraphic = image;
            ColorBlock colors = button.colors;
            colors.normalColor = Color.white;
            colors.highlightedColor = new Color(0.3f, 0.62f, 1f);
            colors.pressedColor = new Color(0.1f, 0.35f, 0.75f);
            button.colors = colors;

            label = NewText("Label", go.transform, 46, Color.white, TextAnchor.MiddleCenter);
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
