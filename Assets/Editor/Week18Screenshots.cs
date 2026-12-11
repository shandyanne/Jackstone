using System.Collections;
using System.IO;
using UnityEditor;
using UnityEngine;

namespace Jackstone.EditorTools
{
    public static class Week18Screenshots
    {
        private const string EvidenceFolder = "docs/MAURICIO_Shandy_23-10039_Jackstone/Week_18/Evidence";

        private static string folder;

        [MenuItem("Tools/Week 18/Capture Final Screenshots (press Play first)")]
        public static void Capture()
        {
            if (!EditorApplication.isPlaying)
            {
                Debug.LogError("[Week18] press Play first, then run the final screenshots");
                return;
            }

            GameManager game = UnityEngine.Object.FindAnyObjectByType<GameManager>();
            UIManager ui = UnityEngine.Object.FindAnyObjectByType<UIManager>();

            if (game == null || ui == null)
            {
                Debug.LogError($"[Week18] missing objects game={game != null} ui={ui != null}");
                return;
            }

            folder = Path.GetFullPath(Path.Combine(Application.dataPath, "..", EvidenceFolder));
            Directory.CreateDirectory(folder);

            game.StartCoroutine(Run(game, ui));
            Debug.Log("[Week18] final screenshot sequence started");
        }

        private static IEnumerator Run(GameManager game, UIManager ui)
        {
            BallController ball = UnityEngine.Object.FindAnyObjectByType<BallController>();
            StoneSelector stones = UnityEngine.Object.FindAnyObjectByType<StoneSelector>();

            ui.ShowMenu(PlayerProfile.BestScore);
            yield return new WaitForSecondsRealtime(0.4f);
            yield return Capture("S1_title.png");

            ui.ShowHowTo();
            yield return new WaitForSecondsRealtime(0.4f);
            yield return Capture("S2_how_to_play.png");

            ui.ShowCredits();
            yield return new WaitForSecondsRealtime(0.4f);
            yield return Capture("S3_credits.png");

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
            yield return Capture("S4_round.png");

            if (stones != null)
            {
                for (int i = 0; i < 10 && stones.GrabCount < game.RequiredJacks; i++)
                {
                    stones.TryGrabIndex(i);
                }
            }

            game.TryCatch();
            yield return new WaitForSecondsRealtime(0.6f);
            yield return Capture("S5_round_clear.png");

            game.Advance();
            yield return new WaitForSecondsRealtime(0.5f);
            game.PauseGame();
            yield return new WaitForSecondsRealtime(0.5f);
            yield return Capture("S6_pause.png");

            game.ResumeGame();
            yield return new WaitForSecondsRealtime(0.4f);

            Debug.Log($"[Week18] final screenshots finished - six PNGs in {folder}, state={game.State}");
            EditorApplication.isPlaying = false;
        }

        private static IEnumerator Capture(string name)
        {
            yield return new WaitForEndOfFrame();

            Texture2D texture = ScreenCapture.CaptureScreenshotAsTexture();
            byte[] png = texture.EncodeToPNG();
            UnityEngine.Object.Destroy(texture);

            File.WriteAllBytes(Path.Combine(folder, name), png);
            Debug.Log($"[Week18] captured {name} ({png.Length} bytes)");
        }
    }
}
