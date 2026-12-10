using System;
using System.IO;
using System.Reflection;
using UnityEditor;
using UnityEngine;

namespace Jackstone.EditorTools
{
    public static class ScatterScreenshots
    {
        private const string EvidenceFolder = "docs/MAURICIO_Shandy_23-10039_Jackstone/Release_0.4/Evidence";

        private static Func<bool>[] steps;
        private static int step;
        private static bool running;
        private static double nextAt;
        private static double phaseStart;

        private static GameManager game;
        private static BallController ball;
        private static StoneSelector stones;
        private static UIManager ui;
        private static AimLine aim;
        private static string folder;
        private static bool tossShown;

        private static double Now { get { return EditorApplication.timeSinceStartup; } }

        [MenuItem("Tools/Jackstone/Capture Scatter Screenshots (press Play first)")]
        public static void Capture()
        {
            if (!EditorApplication.isPlaying)
            {
                Debug.LogError("[Scatter] press Play first, then run the scatter screenshots");
                return;
            }

            if (running)
            {
                return;
            }

            game = UnityEngine.Object.FindAnyObjectByType<GameManager>();
            ball = UnityEngine.Object.FindAnyObjectByType<BallController>();
            stones = UnityEngine.Object.FindAnyObjectByType<StoneSelector>();
            ui = UnityEngine.Object.FindAnyObjectByType<UIManager>();
            aim = UnityEngine.Object.FindAnyObjectByType<AimLine>();

            if (game == null || ball == null || stones == null || ui == null)
            {
                Debug.LogError("[Scatter] missing objects for the screenshot sequence");
                return;
            }

            folder = Path.GetFullPath(Path.Combine(Application.dataPath, "..", EvidenceFolder));
            Directory.CreateDirectory(folder);

            steps = new Func<bool>[]
            {
                Pile,
                Aim,
                Flick,
                Arc,
                Rating,
                Toss,
                Clear,
                Finish
            };

            running = true;
            step = 0;
            nextAt = Now + 0.5;
            EditorApplication.update += Tick;
            Debug.Log("[Scatter] screenshot sequence started");
        }

        private static void Tick()
        {
            if (!running)
            {
                return;
            }

            if (!EditorApplication.isPlaying)
            {
                Stop(false);
                return;
            }

            if (Now < nextAt)
            {
                return;
            }

            bool done;

            try
            {
                done = steps[step]();
            }
            catch (Exception e)
            {
                Debug.LogError($"[Scatter] screenshot step {step} failed: {e}");
                Stop(false);
                return;
            }

            nextAt = Now + 0.2;

            if (!done)
            {
                return;
            }

            step++;

            if (step >= steps.Length)
            {
                Stop(true);
            }
        }

        private static bool Pile()
        {
            game.StartGame();
            Shot("V1_scatter_pile.png");
            return true;
        }

        private static bool Aim()
        {
            if (aim == null)
            {
                aim = AimLine.Create(ball.transform);
            }

            aim.Show(ball.transform.position, new Vector3(0.30f, 0.22f, 0f));
            ui.SetPower(0.62f);
            Shot("V2_aim_line_power.png");
            return true;
        }

        private static bool Flick()
        {
            if (aim != null)
            {
                aim.Hide();
            }

            ui.SetPower(0f);

            Vector3 direction = new Vector3(0f, 0.22f, 0f) - ball.transform.position;
            direction.y = Mathf.Min(direction.y, -0.3f);
            game.ScatterFlick(direction, 1f);
            phaseStart = Now;
            return true;
        }

        private static bool Rating()
        {
            if (RatingText().Length > 0)
            {
                Shot("V3_scatter_rating.png");
                return true;
            }

            if (Now - phaseStart > 6.0)
            {
                Debug.LogWarning($"[Scatter] no rating toast appeared, state={game.State}");
                return true;
            }

            return false;
        }

        private static bool Arc()
        {
            if (Now - phaseStart < 0.45)
            {
                return false;
            }

            Shot("V2b_scatter_arc.png");
            Debug.Log($"[Scatter] arc shot: state={game.State} ballY={ball.transform.position.y:F2} ballZ={ball.transform.position.z:F2} sinceFlick={Now - phaseStart:F2}s");
            return true;
        }

        private static bool Toss()
        {
            if (game.State != GameState.Ready)
            {
                return false;
            }

            ball.Toss(1f);
            phaseStart = Now;
            Debug.Log($"[Scatter] toss flying={ball.IsFlying} state={game.State}");
            return true;
        }

        private static bool Clear()
        {
            if (!tossShown)
            {
                if (Now - phaseStart < 0.45)
                {
                    return false;
                }

                Shot("V4_toss_after_scatter.png");
                tossShown = true;
                return false;
            }

            if (game.GrabCount == 0)
            {
                for (int i = 0; i < 10 && game.GrabCount < game.RequiredJacks; i++)
                {
                    stones.TryGrabIndex(i);
                }
            }

            if (game.GrabCount < game.RequiredJacks)
            {
                return false;
            }

            game.TryCatch();
            Shot("V5_clean_result.png");
            return true;
        }

        private static bool Finish()
        {
            Debug.Log($"[Scatter] screenshots done, state={game.State} score={game.Score} spread={stones.AverageDistance():F2}");
            return true;
        }

        private static string RatingText()
        {
            FieldInfo field = typeof(UIManager).GetField("ratingText", BindingFlags.Instance | BindingFlags.NonPublic);
            UnityEngine.UI.Text text = field != null ? field.GetValue(ui) as UnityEngine.UI.Text : null;
            return text != null && text.gameObject.activeSelf ? text.text : string.Empty;
        }

        private static void Shot(string name)
        {
            ScreenCapture.CaptureScreenshot(Path.Combine(folder, name));
            Debug.Log($"[Scatter] captured {name}");
        }

        private static void Stop(bool completed)
        {
            EditorApplication.update -= Tick;
            running = false;
            Debug.Log(completed ? "[Scatter] screenshot sequence finished" : "[Scatter] screenshot sequence stopped early");
        }
    }
}
