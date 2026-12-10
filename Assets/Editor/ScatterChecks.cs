using System;
using System.IO;
using System.Reflection;
using System.Text;
using UnityEditor;
using UnityEngine;

namespace Jackstone.EditorTools
{
    public static class ScatterChecks
    {
        private const string EvidenceFolder = "docs/MAURICIO_Shandy_23-10039_Jackstone/Release_0.4/Evidence";
        private const string LogName = "scatter_checks.log";

        private static readonly StringBuilder log = new StringBuilder();
        private static Func<bool>[] steps;
        private static int step;
        private static int passed;
        private static int failed;
        private static bool running;
        private static double nextAt;

        private static GameManager game;
        private static BallController ball;
        private static StoneSelector stones;
        private static UIManager ui;

        private static double phaseStart;
        private static string seenRating = string.Empty;
        private static float weakSpread;
        private static float strongSpread;
        private static int scoreBeforeFault;
        private static int attempts;
        private static bool apexChecked;
        private static bool firstBounceSeen;

        private static double Now { get { return EditorApplication.timeSinceStartup; } }

        [MenuItem("Tools/Jackstone/Run Scatter Checks (press Play first)")]
        public static void RunChecks()
        {
            if (!EditorApplication.isPlaying)
            {
                Debug.LogError("[Scatter] press Play first, then run the scatter checks");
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

            if (game == null || ball == null || stones == null || ui == null)
            {
                Debug.LogError($"[Scatter] missing objects game={game != null} ball={ball != null} stones={stones != null} ui={ui != null}");
                return;
            }

            log.Clear();
            passed = 0;
            failed = 0;
            step = 0;

            Line("Jackstone 0.4 scatter phase checks");
            Line($"unity={Application.unityVersion} platform={Application.platform} playMode={Application.isPlaying}");
            string ballName = game.CurrentBall != null ? game.CurrentBall.displayName : "none";
            Line($"screen={Screen.width}x{Screen.height} ball={ballName}");
            Line(string.Empty);

            steps = new Func<bool>[]
            {
                StartRound,
                WeakFlick,
                WaitForWeakSettle,
                StrongFlick,
                WaitForStrongSettle,
                TossAndClear,
                WaitForClear,
                AdvanceKeepsLayout,
                TouchStart,
                TouchPlace,
                TouchGrab,
                WrongCountStart,
                WrongCountToss,
                WrongCountGrab,
                RetryKeepsObjects,
                BounceStart,
                BounceToss,
                BounceObserve,
                CatchStart,
                CatchToss,
                CatchTapJack
            };

            running = true;
            nextAt = Now + 0.4;
            EditorApplication.update += Tick;
            Debug.Log("[Scatter] scatter checks started");
        }

        private static void Tick()
        {
            if (!running)
            {
                return;
            }

            if (!EditorApplication.isPlaying)
            {
                StopChecks(false);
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
                Check($"S{step + 1}", false, $"threw {e.GetType().Name}: {e.Message}");
                done = true;
            }

            nextAt = Now + 0.15;

            if (!done)
            {
                return;
            }

            step++;

            if (step >= steps.Length)
            {
                StopChecks(true);
            }
        }

        private static void StopChecks(bool completed)
        {
            EditorApplication.update -= Tick;
            running = false;

            Line(string.Empty);
            Line($"{passed} passed, {failed} failed");

            string folder = Path.GetFullPath(Path.Combine(Application.dataPath, "..", EvidenceFolder));
            Directory.CreateDirectory(folder);
            string path = Path.Combine(folder, LogName);

            try
            {
                File.WriteAllText(path, log.ToString());
                Debug.Log($"[Scatter] checks written to {path}");
            }
            catch (Exception e)
            {
                Debug.LogWarning($"[Scatter] could not write {path}: {e.Message}");
            }

            Debug.Log($"[Scatter] result {passed} passed, {failed} failed, completed={completed}");
        }

        private static bool StartRound()
        {
            game.StartGame();
            Check("S1", game.State == GameState.Scatter, $"state={game.State}");
            Check("S2", stones.AvailableCount == 10, $"available={stones.AvailableCount}");

            float spread = stones.AverageDistance();
            Check("S3", spread < 0.80f, $"pileSpread={spread:F2}");
            Check("S4", CountStones() == 10, $"stoneObjects={CountStones()}");
            return true;
        }

        private static bool WeakFlick()
        {
            seenRating = string.Empty;
            bool flicked = game.ScatterFlick(DirectionToPile(), 0.10f);
            Check("S5", flicked && game.State == GameState.ScatterFlight, $"flicked={flicked} state={game.State}");
            phaseStart = Now;
            return true;
        }

        private static bool WaitForWeakSettle()
        {
            RememberRating();

            if (game.State != GameState.Ready)
            {
                if (Now - phaseStart > 8.0)
                {
                    Check("S6", false, $"timed out in {game.State}");
                    return true;
                }

                return false;
            }

            weakSpread = stones.AverageDistance();
            Check("S6", weakSpread > 0.62f, $"spread={weakSpread:F2} (pile was 0.61)");
            Check("S6b", ball.ScatterPeak > 1.05f, $"ballPeak={ball.ScatterPeak:F2} (the ball must go up, not slide at the jacks)");
            Check("S7", game.ScatterRating == 1, $"rating={game.ScatterRating} spread={weakSpread:F2}");
            Check("S8", seenRating == Strings.Get("ratingWeak"), $"toast='{seenRating}'");
            Check("S9", StonesFrozen(), "stones kinematic and still");
            return true;
        }

        private static bool StrongFlick()
        {
            seenRating = string.Empty;
            game.ScatterAgain();
            Check("S10", game.State == GameState.Scatter, $"state={game.State}");

            bool flicked = game.ScatterFlick(DirectionToPile(), 1.0f);
            Check("S11", flicked && game.State == GameState.ScatterFlight, $"flicked={flicked} state={game.State}");
            phaseStart = Now;
            return true;
        }

        private static bool WaitForStrongSettle()
        {
            RememberRating();

            if (game.State != GameState.Ready)
            {
                if (Now - phaseStart > 8.0)
                {
                    Check("S12", false, $"timed out in {game.State}");
                    return true;
                }

                return false;
            }

            strongSpread = stones.AverageDistance();
            Check("S12", strongSpread > weakSpread + 0.15f, $"strong={strongSpread:F2} weak={weakSpread:F2}");
            Check("S13", game.ScatterRating == 3, $"rating={game.ScatterRating} spread={strongSpread:F2}");
            Check("S14", seenRating == Strings.Get("ratingGreat"), $"toast='{seenRating}'");
            Check("S15", AllInsidePlayArea(), $"halfExtent={StoneSelector.PlayHalfExtent:F2} max={MaxExtent():F2}");
            Check("S16", StonesFrozen(), "stones kinematic and still");
            Check("S17", stones.AvailableCount == 10, $"available={stones.AvailableCount}");
            return true;
        }

        private static bool TossAndClear()
        {
            bool began = game.BeginToss();
            Check("S18", began && game.State == GameState.Toss, $"began={began} state={game.State}");
            ball.Toss(1f);
            Check("S18b", ball.IsFlying, $"flying={ball.IsFlying}");
            apexChecked = false;
            phaseStart = Now;
            return true;
        }

        private static bool WaitForClear()
        {
            if (Now - phaseStart < 0.5)
            {
                return false;
            }

            if (!apexChecked)
            {
                apexChecked = true;
                Check("S18c", ball.MaxHeight > 1.5f, $"apex={ball.MaxHeight:F2}");
            }

            if (game.GrabCount == 0)
            {
                Grabbing();
                return false;
            }

            Check("S19", game.GrabCount == game.RequiredJacks, $"grabbed={game.GrabCount}/{game.RequiredJacks}");
            game.TryCatch();
            Check("S20", game.State == GameState.Result, $"state={game.State}");
            Check("S21", game.Score >= 100, $"score={game.Score} (clear 100 + speed + scatter {game.ScatterRating * 10})");
            Check("S22", ResultReason().Length == 0, $"reason='{ResultReason()}'");
            return true;
        }

        private static bool AdvanceKeepsLayout()
        {
            Vector3[] before = new Vector3[10];

            for (int i = 0; i < 10; i++)
            {
                StoneView stone = stones.GetStone(i);
                before[i] = stone != null ? stone.transform.position : Vector3.zero;
            }

            game.Advance();

            float maxMove = 0f;

            for (int i = 0; i < 10; i++)
            {
                StoneView stone = stones.GetStone(i);

                if (stone != null)
                {
                    maxMove = Mathf.Max(maxMove, Vector3.Distance(before[i], stone.transform.position));
                }
            }

            Check("S22b", game.State == GameState.Ready, $"state={game.State} (the next round must not scatter again)");
            Check("S22c", maxMove < 0.01f, $"maxMove={maxMove:F3} (the jacks stay on the spots they landed on)");
            Check("S22d", game.CurrentStage.requiredJacks == 2, $"stage={game.CurrentStage.stageName} needs={game.CurrentStage.requiredJacks}");
            Check("S22e", stones.AvailableCount == 10, $"available={stones.AvailableCount}");
            return true;
        }

        private static bool TouchStart()
        {
            game.JumpToStage(0);
            game.ScatterAgain();
            seenRating = string.Empty;
            bool flicked = game.ScatterFlick(DirectionToPile(), 0.5f);
            Check("S23", flicked && game.State == GameState.ScatterFlight, $"state={game.State}");
            phaseStart = Now;
            return true;
        }

        private static bool TouchPlace()
        {
            if (game.State != GameState.Ready)
            {
                if (Now - phaseStart > 8.0)
                {
                    Check("S24", false, $"timed out in {game.State}");
                    return true;
                }

                return false;
            }

            StoneView first = stones.GetStone(0);
            StoneView second = stones.GetStone(1);

            if (first == null || second == null)
            {
                Check("S24", false, "missing jacks");
                return true;
            }

            first.PlaceAt(new Vector3(0.18f, 0.2f, 0f), Quaternion.Euler(30f, 20f, 10f));
            second.PlaceAt(new Vector3(0.23f, 0.2f, 0f), Quaternion.Euler(20f, 40f, 30f));

            scoreBeforeFault = game.Score;
            attempts = 0;
            ball.Toss(1f);
            Check("S24", ball.IsFlying && game.State == GameState.Toss, $"flying={ball.IsFlying} state={game.State}");
            return true;
        }

        private static bool TouchGrab()
        {
            attempts++;
            stones.TryGrabIndex(0);

            if (game.State != GameState.Result)
            {
                if (attempts < 8)
                {
                    return false;
                }

                Check("S25", false, $"no touch fault after {attempts} taps, state={game.State}");
                return true;
            }

            Check("S25", game.Score == Mathf.Max(0, scoreBeforeFault - 25), $"score={game.Score} before={scoreBeforeFault}");
            Check("S26", ResultReason().ToLowerInvariant().Contains("touch"), $"reason='{ResultReason()}'");
            Check("S27", game.GrabCount == 1, $"grabbed={game.GrabCount}");
            return true;
        }

        private static bool WrongCountStart()
        {
            game.JumpToStage(2);
            game.ScatterAgain();
            Check("S28", game.CurrentStage.requiredJacks == 3, $"stage={game.CurrentStage.stageName} needs={game.CurrentStage.requiredJacks}");
            bool flicked = game.ScatterFlick(DirectionToPile(), 0.5f);
            Check("S29", flicked && game.State == GameState.ScatterFlight, $"state={game.State}");
            phaseStart = Now;
            return true;
        }

        private static bool WrongCountToss()
        {
            if (game.State != GameState.Ready)
            {
                if (Now - phaseStart > 8.0)
                {
                    Check("S30", false, $"timed out in {game.State}");
                    return true;
                }

                return false;
            }

            scoreBeforeFault = game.Score;
            ball.Toss(1f);
            Check("S29b", ball.IsFlying, $"flying={ball.IsFlying}");
            return true;
        }

        private static bool WrongCountGrab()
        {
            if (game.GrabCount == 0)
            {
                Grabbing();
                return false;
            }

            game.TryCatch();
            Check("S30", game.State == GameState.Result, $"state={game.State}");
            Check("S31", game.Score == Mathf.Max(0, scoreBeforeFault - 25), $"score={game.Score} before={scoreBeforeFault}");
            Check("S32", ResultReason().ToLowerInvariant().Contains("early"), $"reason='{ResultReason()}'");
            return true;
        }

        private static bool RetryKeepsObjects()
        {
            float spreadBefore = stones.AverageDistance();
            game.Retry();
            Check("S33", game.State == GameState.Ready, $"state={game.State} (a retry does not re-scatter)");
            Check("S34", stones.AvailableCount == 10, $"available={stones.AvailableCount}");
            Check("S35", CountStones() == 10, $"stoneObjects={CountStones()}");
            Check("S36", game.GrabCount == 0, $"grabbed={game.GrabCount}");

            float spread = stones.AverageDistance();
            Check("S37", Mathf.Abs(spread - spreadBefore) < 0.02f, $"spread={spread:F2} kept={spreadBefore:F2}");
            Check("S38", PowerFill() < 0.001f, $"powerFill={PowerFill():F2}");
            return true;
        }

        private static bool BounceStart()
        {
            game.JumpToStage(0);
            game.ScatterAgain();
            bool flicked = game.ScatterFlick(DirectionToPile(), 0.5f);
            Check("S39", flicked && game.State == GameState.ScatterFlight, $"state={game.State}");
            phaseStart = Now;
            firstBounceSeen = false;
            return true;
        }

        private static bool BounceToss()
        {
            if (game.State != GameState.Ready)
            {
                if (Now - phaseStart > 8.0)
                {
                    Check("S40", false, $"timed out in {game.State}");
                    return true;
                }

                return false;
            }

            scoreBeforeFault = game.Score;
            ball.Toss(1f);
            Check("S40", ball.IsFlying && ball.BounceCount == 0, $"flying={ball.IsFlying} bounces={ball.BounceCount}");
            phaseStart = Now;
            return true;
        }

        private static bool BounceObserve()
        {
            if (!firstBounceSeen && ball.BounceCount >= 1)
            {
                firstBounceSeen = true;
                Check("S41", game.State == GameState.Toss || game.State == GameState.Pickup, $"state={game.State} after bounce {ball.BounceCount}");
                Check("S42", game.Score == scoreBeforeFault, $"score={game.Score} before={scoreBeforeFault}");
            }

            if (game.State == GameState.Result)
            {
                Check("S43", ball.BounceCount >= 2, $"bounces={ball.BounceCount}");
                Check("S44", game.Score == Mathf.Max(0, scoreBeforeFault - 25), $"score={game.Score} before={scoreBeforeFault}");
                Check("S45", ResultReason().ToLowerInvariant().Contains("twice"), $"reason='{ResultReason()}'");
                return true;
            }

            if (Now - phaseStart > 10.0)
            {
                Check("S43", false, $"timed out in {game.State} bounces={ball.BounceCount}");
                return true;
            }

            return false;
        }

        private static bool CatchStart()
        {
            game.JumpToStage(0);
            game.ScatterAgain();
            bool flicked = game.ScatterFlick(DirectionToPile(), 0.5f);
            Check("S46", flicked && game.State == GameState.ScatterFlight, $"state={game.State}");
            phaseStart = Now;
            return true;
        }

        private static bool CatchToss()
        {
            if (game.State != GameState.Ready)
            {
                if (Now - phaseStart > 9.0)
                {
                    Check("S47", false, $"timed out in {game.State}");
                    return true;
                }

                return false;
            }

            ball.Toss(1f);
            phaseStart = Now;
            return true;
        }

        private static bool CatchTapJack()
        {
            if (Now - phaseStart < 0.45 || game.GrabCount == 0)
            {
                if (game.GrabCount == 0 && Now - phaseStart >= 0.45)
                {
                    Grabbing();
                }

                return false;
            }

            Check("S47", game.GrabCount == game.RequiredJacks, $"grabbed={game.GrabCount}/{game.RequiredJacks}");

            Vector2 spot = Vector2.zero;
            bool foundJack = false;

            for (int i = 0; i < 10 && !foundJack; i++)
            {
                StoneView stone = stones.GetStone(i);

                if (stone == null || !stone.Available)
                {
                    continue;
                }

                Vector2 centre = stones.ScreenCenterOf(i);
                foundJack = RayHitsAJack(centre);
                spot = centre;
            }

            bool handled = stones.TryGrabAt(spot);
            Check("S48", foundJack && !handled, $"tapOnJack={foundJack} treatedAsGrab={handled} (a tap must fall through to the catch)");

            game.TryCatch();
            Check("S49", game.State == GameState.Result, $"state={game.State}");
            Check("S50", game.Score >= 100, $"score={game.Score} (a clear, not a miss)");
            Check("S51", ResultReason().Length == 0, $"reason='{ResultReason()}'");
            return true;
        }

        private static bool RayHitsAJack(Vector2 screen)
        {
            Camera cam = Camera.main;

            if (cam == null)
            {
                return false;
            }

            Ray ray = cam.ScreenPointToRay(screen);

            return Physics.Raycast(ray, out RaycastHit hit, 50f, ~0, QueryTriggerInteraction.Collide)
                && hit.collider.GetComponentInParent<StoneView>() != null;
        }

        private static void Grabbing()
        {
            for (int i = 0; i < 10 && game.GrabCount < game.RequiredJacks; i++)
            {
                if (stones.TryGrabIndex(i))
                {
                    return;
                }
            }
        }

        private static Vector3 DirectionToPile()
        {
            Vector3 direction = new Vector3(0f, 0.22f, 0f) - ball.transform.position;
            direction.y = Mathf.Min(direction.y, -0.3f);
            return direction;
        }

        private static void RememberRating()
        {
            string text = RatingText();

            if (!string.IsNullOrEmpty(text) && string.IsNullOrEmpty(seenRating))
            {
                seenRating = text;
            }
        }

        private static string RatingText()
        {
            FieldInfo field = typeof(UIManager).GetField("ratingText", BindingFlags.Instance | BindingFlags.NonPublic);
            UnityEngine.UI.Text text = field != null ? field.GetValue(ui) as UnityEngine.UI.Text : null;
            return text != null && text.gameObject.activeSelf ? text.text : string.Empty;
        }

        private static string ResultReason()
        {
            FieldInfo field = typeof(UIManager).GetField("resultReason", BindingFlags.Instance | BindingFlags.NonPublic);
            UnityEngine.UI.Text text = field != null ? field.GetValue(ui) as UnityEngine.UI.Text : null;
            return text != null ? text.text : string.Empty;
        }

        private static float PowerFill()
        {
            FieldInfo field = typeof(UIManager).GetField("powerFill", BindingFlags.Instance | BindingFlags.NonPublic);
            UnityEngine.UI.Image image = field != null ? field.GetValue(ui) as UnityEngine.UI.Image : null;
            return image != null ? image.fillAmount : 0f;
        }

        private static int CountStones()
        {
            return UnityEngine.Object.FindObjectsByType<StoneView>(FindObjectsInactive.Include).Length;
        }

        private static bool StonesFrozen()
        {
            StoneView[] all = UnityEngine.Object.FindObjectsByType<StoneView>(FindObjectsInactive.Include);

            for (int i = 0; i < all.Length; i++)
            {
                Rigidbody body = all[i].GetComponent<Rigidbody>();

                if (body != null && (!body.isKinematic || body.linearVelocity.sqrMagnitude > 0.0001f))
                {
                    return false;
                }
            }

            return true;
        }

        private static float MaxExtent()
        {
            float max = 0f;

            for (int i = 0; i < 10; i++)
            {
                StoneView stone = stones.GetStone(i);

                if (stone == null)
                {
                    continue;
                }

                Vector3 p = stone.transform.position;
                max = Mathf.Max(max, Mathf.Abs(p.x), Mathf.Abs(p.z));
            }

            return max;
        }

        private static bool AllInsidePlayArea()
        {
            return MaxExtent() <= StoneSelector.PlayHalfExtent + 0.01f;
        }

        private static void Check(string id, bool ok, string detail)
        {
            if (ok)
            {
                passed++;
            }
            else
            {
                failed++;
            }

            Line($"{id,-4} {(ok ? "PASS" : "FAIL")}  {detail}");
        }

        private static void Line(string text)
        {
            log.AppendLine(text);
            Debug.Log($"[Scatter] {text}");
        }
    }
}
