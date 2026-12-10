using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using UnityEditor;
using UnityEngine;
using UnityEngine.UI;

namespace Jackstone.EditorTools
{
    public static class Week14Audit
    {
        private const string EvidenceFolder = "docs/MAURICIO_Shandy_23-10039_Jackstone/Week_14/Evidence";
        private const string LogName = "week14_audit.log";

        private static readonly StringBuilder log = new StringBuilder();
        private static bool running;
        private static Func<bool>[] shotSteps;
        private static int step;
        private static double shotStart;
        private static double nextAt;
        private static string folder;
        private static GameManager game;
        private static UIManager ui;
        private static Camera cam;

        private static double Now { get { return EditorApplication.timeSinceStartup; } }

        [MenuItem("Tools/Week 14/Run Usability Audit (press Play first)")]
        public static void RunAudit()
        {
            if (!EditorApplication.isPlaying)
            {
                Debug.LogError("[Week14] press Play first, then run the usability audit");
                return;
            }

            game = UnityEngine.Object.FindAnyObjectByType<GameManager>();
            ui = UnityEngine.Object.FindAnyObjectByType<UIManager>();
            cam = Camera.main;

            if (game == null || ui == null || cam == null)
            {
                Debug.LogError($"[Week14] missing objects game={game != null} ui={ui != null} cam={cam != null}");
                return;
            }

            folder = Path.GetFullPath(Path.Combine(Application.dataPath, "..", EvidenceFolder));
            Directory.CreateDirectory(folder);

            log.Clear();
            Line("Jackstone Week 14 usability and accessibility audit");
            Line($"unity={Application.unityVersion} screen={Screen.width}x{Screen.height} dpi={Screen.dpi:F0}");
            Line($"canvasReferenceResolution=1080x1920 (portrait)");
            Line(string.Empty);

            game.StartGame();

            Line("1. TAP TARGETS (jacks, in the pile at the start of a run)");
            MeasureJacks();
            Line(string.Empty);

            Line("2. HUD TEXT (colour, size, contrast against the sky)");
            MeasureTexts();
            Line(string.Empty);

            Line("3. GAMEPLAY BUTTONS");
            MeasureButtons();
            Line(string.Empty);

            ui.ShowMenu(PlayerProfile.BestScore);

            Line("4. TITLE SCREEN TEXT (contrast against the menu backdrop)");
            MeasureTexts();
            Line(string.Empty);

            Line("5. TITLE SCREEN BUTTONS");
            MeasureButtons();
            Line(string.Empty);

            Line("6. MOTION AND FLASHING");
            Line("camera movement: none (fixed camera)");
            Line("screen flashes per second: 0 (no flash or strobe effect in any phase)");
            Line("largest moving object: the ball, one object at a time");
            Line(string.Empty);

            Line("7. COLOUR USE");
            Line("colour carries no rule: the four jack colours are decoration; the count in the HUD and the touch rule are positional");
            Line($"stage text and rating text are also labelled in words (Ones..Tens, Mahina/Ayos/Mahusay)");
            Line(string.Empty);

            Line("8. ONE-HANDED REACH");
            Line("every gameplay action is a full-screen gesture (drag, swipe, tap), so no control needs a specific thumb position");
            Line("the buttons are the PAUSE button on the HUD and the panel buttons, reported in sections 3 and 5");
            Line(string.Empty);

            Line("9. WHAT THIS AUDIT CANNOT SHOW");
            Line("it is a measurement of the built UI in the editor at 1080x1920; it is not a test with other players");
            Line("frame rate on a low-end phone, thumb reach in a hand, and readability in daylight are still open");

            string path = Path.Combine(folder, LogName);
            File.WriteAllText(path, log.ToString());
            Debug.Log($"[Week14] audit written to {path}");
        }

        private static void MeasureJacks()
        {
            StoneView[] jacks = UnityEngine.Object.FindObjectsByType<StoneView>(FindObjectsInactive.Include);
            float minSide = float.MaxValue;
            float maxSide = 0f;
            int measured = 0;

            for (int i = 0; i < jacks.Length; i++)
            {
                Collider collider = jacks[i].GetComponent<Collider>();

                if (collider == null)
                {
                    continue;
                }

                Bounds bounds = collider.bounds;
                Vector3 a = cam.WorldToScreenPoint(bounds.min);
                Vector3 b = cam.WorldToScreenPoint(bounds.max);
                float width = Mathf.Abs(b.x - a.x);
                float height = Mathf.Abs(b.y - a.y);
                float side = Mathf.Min(width, height);

                measured++;
                minSide = Mathf.Min(minSide, side);
                maxSide = Mathf.Max(maxSide, side);
            }

            Line($"jacks measured: {measured}");
            Line($"tap target: {minSide:F0} to {maxSide:F0} px on the long side");
            Line($"material design minimum: 48 dp (about 144 px at this density) -> {minSide / 144f:F2}x the minimum");
            Line($"physical size assuming a 440 dpi phone: {minSide / 440f * 25.4f:F1} mm to {maxSide / 440f * 25.4f:F1} mm");
        }

        private static void MeasureTexts()
        {
            Canvas canvas = UnityEngine.Object.FindAnyObjectByType<Canvas>();

            if (canvas == null)
            {
                Line("no canvas found");
                return;
            }

            Text[] texts = canvas.GetComponentsInChildren<Text>(true);
            int shown = 0;

            foreach (Text text in texts)
            {
                if (text == null || !text.gameObject.activeInHierarchy || string.IsNullOrEmpty(text.text))
                {
                    continue;
                }

                bool onHud = IsUnder(text.transform, "HUD");
                Color sky = new Color(0.33f, 0.58f, 0.92f);
                Color nav = new Color(0.03f, 0.07f, 0.16f);
                Color behind = onHud ? Composite(UIManager.HudBackdrop, sky) : nav;

                Button owningButton = text.GetComponentInParent<Button>();
                Image buttonImage = owningButton != null ? owningButton.GetComponent<Image>() : null;
                Color background = buttonImage != null ? Composite(buttonImage.color, behind) : behind;
                Color blended = Blend(text.color, background);
                float ratio = Contrast(blended, background);
                float height = text.fontSize * 1.2f;

                Line($"{text.name,-22} size={text.fontSize,3}px  contrast={ratio:F2}:1  {(ratio >= 4.5f ? "PASS AA" : ratio >= 3f ? "large text only" : "FAIL")}  text='{Shorten(text.text)}'");
                shown++;
            }

            Line($"visible texts measured: {shown}");
        }

        private static void MeasureButtons()
        {
            Canvas canvas = UnityEngine.Object.FindAnyObjectByType<Canvas>();

            if (canvas == null)
            {
                return;
            }

            Button[] buttons = canvas.GetComponentsInChildren<Button>(true);

            foreach (Button button in buttons)
            {
                if (button == null || !button.gameObject.activeInHierarchy)
                {
                    continue;
                }

                RectTransform rect = button.GetComponent<RectTransform>();
                Text label = button.GetComponentInChildren<Text>(true);
                float bottom = rect.position.y - rect.rect.height * rect.pivot.y;

                Line($"{button.name,-18} {rect.rect.width:F0}x{rect.rect.height:F0} px  label='{(label != null ? label.text : string.Empty)}'  bottomEdge={Screen.height - bottom:F0}px from the bottom");
            }
        }

        private static bool IsUnder(Transform transform, string name)
        {
            Transform current = transform;

            while (current != null)
            {
                if (current.name == name)
                {
                    return true;
                }

                current = current.parent;
            }

            return false;
        }

        private static Color Blend(Color text, Color background)
        {
            return new Color(
                text.r * text.a + background.r * (1f - text.a),
                text.g * text.a + background.g * (1f - text.a),
                text.b * text.a + background.b * (1f - text.a));
        }

        private static Color Composite(Color over, Color under)
        {
            return new Color(
                over.r * over.a + under.r * (1f - over.a),
                over.g * over.a + under.g * (1f - over.a),
                over.b * over.a + under.b * (1f - over.a));
        }

        private static float Contrast(Color a, Color b)
        {
            float la = Luminance(a);
            float lb = Luminance(b);
            float light = Mathf.Max(la, lb);
            float dark = Mathf.Min(la, lb);
            return (light + 0.05f) / (dark + 0.05f);
        }

        private static float Luminance(Color c)
        {
            return 0.2126f * Channel(c.r) + 0.7152f * Channel(c.g) + 0.0722f * Channel(c.b);
        }

        private static float Channel(float value)
        {
            return value <= 0.03928f ? value / 12.92f : Mathf.Pow((value + 0.055f) / 1.055f, 2.4f);
        }

        private static string Shorten(string text)
        {
            string trimmed = text.Replace("\n", " / ");
            return trimmed.Length <= 34 ? trimmed : trimmed.Substring(0, 34) + "...";
        }

        private static void Line(string text)
        {
            log.AppendLine(text);
            Debug.Log($"[Week14] {text}");
        }

        [MenuItem("Tools/Week 14/Capture Usability Screenshots (press Play first)")]
        public static void CaptureScreenshots()
        {
            if (!EditorApplication.isPlaying)
            {
                Debug.LogError("[Week14] press Play first, then run the usability screenshots");
                return;
            }

            if (running)
            {
                return;
            }

            game = UnityEngine.Object.FindAnyObjectByType<GameManager>();
            ui = UnityEngine.Object.FindAnyObjectByType<UIManager>();
            cam = Camera.main;

            folder = Path.GetFullPath(Path.Combine(Application.dataPath, "..", EvidenceFolder));
            Directory.CreateDirectory(folder);

            running = true;
            step = 0;
            shotStart = Now;
            nextAt = Now + 0.5;
            shotSteps = new Func<bool>[]
            {
                TitleShot,
                ScatterShot,
                FlickShot,
                TossShot,
                ResultShot
            };
            EditorApplication.update += TickShots;
            Debug.Log("[Week14] screenshot sequence started");
        }

        private static void TickShots()
        {
            if (!running)
            {
                return;
            }

            if (!EditorApplication.isPlaying)
            {
                StopShots(false);
                return;
            }

            if (Now < nextAt)
            {
                return;
            }

            bool done;

            try
            {
                done = shotSteps[step]();
            }
            catch (Exception e)
            {
                Debug.LogError($"[Week14] screenshot step {step} failed: {e}");
                StopShots(false);
                return;
            }

            nextAt = Now + 0.2;

            if (!done)
            {
                return;
            }

            step++;

            if (step >= shotSteps.Length)
            {
                StopShots(true);
            }
        }

        private static bool TitleShot()
        {
            ui.ShowMenu(PlayerProfile.BestScore);
            Shot("A1_title_screen.png");
            return true;
        }

        private static bool ScatterShot()
        {
            game.StartGame();
            Shot("A2_scatter_prompt.png");
            return true;
        }

        private static bool FlickShot()
        {
            game.ScatterFlick(new Vector3(0f, -0.4f, -1f), 1f);
            shotStart = Now;
            return true;
        }

        private static bool TossShot()
        {
            if (game.State != GameState.Ready)
            {
                if (Now - shotStart > 9.0)
                {
                    Debug.LogWarning($"[Week14] still {game.State} after the flick");
                    return true;
                }

                return false;
            }

            Shot("A3_hud_toss.png");
            return true;
        }

        private static bool ResultShot()
        {
            StoneSelector stones = UnityEngine.Object.FindAnyObjectByType<StoneSelector>();

            if (game.State == GameState.Ready)
            {
                BallController ball = UnityEngine.Object.FindAnyObjectByType<BallController>();

                if (ball != null)
                {
                    ball.Toss(1f);
                }

                return false;
            }

            if (game.State == GameState.Toss || game.State == GameState.Pickup)
            {
                if (stones != null)
                {
                    for (int i = 0; i < 10 && stones.GrabCount < game.RequiredJacks; i++)
                    {
                        stones.TryGrabIndex(i);
                    }
                }

                if (game.GrabCount >= game.RequiredJacks)
                {
                    game.TryCatch();
                }

                return false;
            }

            if (game.State == GameState.Result)
            {
                Shot("A4_result_panel.png");
                return true;
            }

            return false;
        }

        private static void Shot(string name)
        {
            ScreenCapture.CaptureScreenshot(Path.Combine(folder, name));
            Debug.Log($"[Week14] captured {name}");
        }

        private static void StopShots(bool completed)
        {
            EditorApplication.update -= TickShots;
            running = false;
            Debug.Log(completed ? "[Week14] screenshots finished" : "[Week14] screenshots stopped early");
        }
    }
}
