using System.Collections;
using System.IO;
using UnityEditor;
using UnityEngine;

namespace Jackstone.EditorTools
{
    public static class Week17Screenshots
    {
        private const string EvidenceFolder = "docs/MAURICIO_Shandy_23-10039_Jackstone/Week_17/Evidence";

        private static string folder;

        [MenuItem("Tools/Week 17/Capture Release Screenshots (press Play first)")]
        public static void Capture()
        {
            if (!EditorApplication.isPlaying)
            {
                Debug.LogError("[Week17] press Play first, then run the release screenshots");
                return;
            }

            GameManager game = Object.FindAnyObjectByType<GameManager>();
            UIManager ui = Object.FindAnyObjectByType<UIManager>();

            if (game == null || ui == null)
            {
                Debug.LogError($"[Week17] missing objects game={game != null} ui={ui != null}");
                return;
            }

            folder = Path.GetFullPath(Path.Combine(Application.dataPath, "..", EvidenceFolder));
            Directory.CreateDirectory(folder);

            game.StartCoroutine(Run(game, ui));
            Debug.Log("[Week17] release screenshot sequence started");
        }

        private static IEnumerator Run(GameManager game, UIManager ui)
        {
            BallController ball = Object.FindAnyObjectByType<BallController>();
            StoneSelector stones = Object.FindAnyObjectByType<StoneSelector>();

            ui.ShowMenu(PlayerProfile.BestScore);
            yield return new WaitForSecondsRealtime(0.4f);
            yield return Capture("E1_title_release.png");

            ui.ShowHowTo();
            yield return new WaitForSecondsRealtime(0.4f);
            yield return Capture("E2_how_to_play.png");

            ui.ShowCredits();
            yield return new WaitForSecondsRealtime(0.4f);
            yield return Capture("E3_credits.png");

            ui.BackToMenu();
            yield return new WaitForSecondsRealtime(0.3f);

            game.StartGame();
            yield return new WaitForSecondsRealtime(0.5f);
            game.ScatterFlick(Vector3.forward, 0.85f);
            yield return new WaitForSeconds(4.6f);

            if (ball != null)
            {
                ball.Toss(1f);
            }

            yield return new WaitForSecondsRealtime(0.35f);
            yield return Capture("E4_match_running.png");

            if (stones != null)
            {
                for (int i = 0; i < 10 && stones.GrabCount < game.RequiredJacks; i++)
                {
                    stones.TryGrabIndex(i);
                }
            }

            game.TryCatch();
            yield return new WaitForSecondsRealtime(0.6f);
            yield return Capture("E5_result_panel.png");

            game.Advance();
            yield return new WaitForSecondsRealtime(0.5f);
            game.PauseGame();
            yield return new WaitForSecondsRealtime(0.5f);
            yield return Capture("E6_pause_panel.png");

            game.ResumeGame();
            yield return new WaitForSecondsRealtime(0.4f);

            Debug.Log($"[Week17] release screenshots finished - six PNGs in {folder}, state={game.State}");
            EditorApplication.isPlaying = false;
        }

        private static IEnumerator Capture(string name)
        {
            yield return new WaitForEndOfFrame();

            Texture2D texture = ScreenCapture.CaptureScreenshotAsTexture();
            byte[] png = texture.EncodeToPNG();
            Object.Destroy(texture);

            string path = Path.Combine(folder, name);
            File.WriteAllBytes(path, png);
            Debug.Log($"[Week17] captured {name} ({png.Length} bytes)");
        }
    }
}
