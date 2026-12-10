using System;
using System.IO;
using UnityEditor;
using UnityEngine;

namespace Jackstone.EditorTools
{
    public static class Week13Screenshots
    {
        private const string EvidenceFolder = "docs/MAURICIO_Shandy_23-10039_Jackstone/Week_13/Evidence";

        private static int step;
        private static float nextAt;
        private static bool running;
        private static GameManager game;
        private static UIManager ui;
        private static string folder;

        [MenuItem("Tools/Week 13/Capture Profile Screenshots (press Play first)")]
        public static void Capture()
        {
            if (!EditorApplication.isPlaying)
            {
                Debug.LogError("[Week13] press Play first, then run the screenshot sequence");
                return;
            }

            if (running)
            {
                return;
            }

            folder = Path.GetFullPath(Path.Combine(Application.dataPath, "..", EvidenceFolder));
            Directory.CreateDirectory(folder);

            game = UnityEngine.Object.FindAnyObjectByType<GameManager>();
            ui = UnityEngine.Object.FindAnyObjectByType<UIManager>();

            if (game == null || ui == null)
            {
                Debug.LogError($"[Week13] no GameManager ({game != null}) or UIManager ({ui != null}) in the open scene");
                return;
            }

            running = true;
            step = 0;
            nextAt = Time.realtimeSinceStartup + 0.5f;
            EditorApplication.update += Tick;
            Debug.Log("[Week13] screenshot sequence started");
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

            if (Time.realtimeSinceStartup < nextAt)
            {
                return;
            }

            try
            {
                RunStep(step);
            }
            catch (Exception e)
            {
                Debug.LogError($"[Week13] screenshot step {step} failed: {e}");
                Stop(false);
                return;
            }

            step++;
            nextAt = Time.realtimeSinceStartup + 0.6f;

            if (step > 4)
            {
                Stop(true);
            }
        }

        private static void RunStep(int index)
        {
            switch (index)
            {
                case 0:
                    PlayerProfile.SetDataDirectory(null);
                    PlayerProfile.ResetProfile();
                    OpenPanel();
                    Shot("E1_profile_empty.png");
                    break;

                case 1:
                    PlayerProfile.SetName("Shandy Mauricio");
                    PlayerProfile.RecordRun(true, 1180, 10, 41.2f, 2);
                    PlayerProfile.RecordRun(false, 240, 3, 9.8f, 1);
                    PlayerProfile.RecordRun(true, 960, 10, 52.4f, 4);
                    ui.ShowProfile();
                    Shot("E2_profile_record.png");
                    break;

                case 2:
                    PlayerProfile.RecordRun(true, 1310, 10, 36.9f, 1);
                    PlayerProfile.RecordRun(true, 1050, 10, 47.5f, 3);
                    PlayerProfile.RecordRun(true, 890, 10, 55.1f, 5);
                    PlayerProfile.RecordRun(true, 1420, 10, 33.2f, 0);
                    PlayerProfile.RecordRun(true, 1120, 10, 44.8f, 2);
                    PlayerProfile.RecordRun(true, 700, 10, 61.3f, 6);
                    PlayerProfile.RecordRun(true, 1240, 10, 39.6f, 1);
                    ui.ShowProfile();
                    Shot("E3_best_runs.png");
                    break;

                case 3:
                    PlayerProfile.ResetProfile();
                    ui.ShowProfile();
                    Shot("E4_after_reset.png");
                    break;

                case 4:
                    if (game.State == GameState.Profile)
                    {
                        game.CloseProfile();
                    }
                    else
                    {
                        ui.ShowMenu(PlayerProfile.BestScore);
                    }

                    Shot("E5_menu_profile_button.png");
                    break;
            }
        }

        private static void OpenPanel()
        {
            if (game.State == GameState.Menu)
            {
                game.ShowProfile();
            }
            else
            {
                Debug.Log($"[Week13] game was in {game.State}; showing the panel directly");
                ui.ShowProfile();
            }
        }

        private static void Shot(string name)
        {
            string path = Path.Combine(folder, name);
            ScreenCapture.CaptureScreenshot(path);
            Debug.Log($"[Week13] captured {name}");
        }

        private static void Stop(bool completed)
        {
            EditorApplication.update -= Tick;
            running = false;

            if (completed)
            {
                Debug.Log($"[Week13] screenshot sequence finished - 5 PNGs in {folder}");
                EditorApplication.isPlaying = false;
            }
            else
            {
                Debug.LogWarning("[Week13] screenshot sequence stopped early");
            }
        }
    }
}
