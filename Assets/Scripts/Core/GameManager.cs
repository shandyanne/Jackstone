using System.Collections;
using UnityEngine;

namespace Jackstone
{
    public class GameManager : MonoBehaviour
    {
        public const string BestScoreKey = "Jacks.BestScore";

        public static GameManager Instance { get; private set; }

        [SerializeField] private StageCatalog catalog;
        [SerializeField] private BallController ball;
        [SerializeField] private StoneSelector stones;
        [SerializeField] private UIManager ui;
        [SerializeField] private AudioManager audio;
        [SerializeField] private BallCatalog ballCatalog;
        [SerializeField] private float touchDistance = 0.34f;
        [SerializeField] private float scatterSettleSeconds = 2.4f;

        public float TouchDistance { get { return touchDistance; } }
        public int ScatterRating { get; private set; }
        public BallData CurrentBall { get; private set; }

        public GameState State { get; private set; } = GameState.Menu;
        public StageData CurrentStage { get; private set; }
        public int CurrentStageIndex { get; private set; }
        public int Score { get; private set; }
        public int BestScore { get; private set; }
        public int Misses { get; private set; }
        public bool CanGrab { get { return State == GameState.Toss || State == GameState.Pickup; } }
        public int RequiredJacks { get { return CurrentStage != null ? CurrentStage.requiredJacks : 1; } }
        public int GrabCount { get { return stones != null ? stones.GrabCount : 0; } }
        public int StageCount { get { return catalog != null ? catalog.Count : 0; } }

        private float roundStartTime;
        private float runStartTime;
        private bool lastRoundWon;

        private void Awake()
        {
            Instance = this;

            if (ballCatalog == null)
            {
                ballCatalog = Resources.Load<BallCatalog>("BallCatalog");
            }

            CurrentBall = ballCatalog != null ? ballCatalog.Get(0) : null;

            if (CurrentBall == null)
            {
                Debug.LogWarning("[Jacks] No ball catalog in Resources; using the scene ball settings");
            }
        }

        private void Start()
        {
            if (ball != null && CurrentBall != null)
            {
                ball.ApplyBall(CurrentBall);
            }

            PlayerProfile.Load();
            BestScore = PlayerProfile.BestScore;
            CurrentStageIndex = 0;
            PrepareStage();
            SetState(GameState.Menu);

            if (ball != null)
            {
                ball.ApexReached += OnBallApex;
                ball.Bounced += OnBallBounced;
                ball.Grounded += OnBallGrounded;
                ball.Lost += OnBallLost;
            }

            if (ui != null)
            {
                ui.ShowMenu(BestScore);
            }

            Debug.Log($"[Jacks] Ready. Best={BestScore} rounds={StageCount} player={PlayerProfile.PlayerName}");
        }

        private void OnDisable()
        {
            if (ball == null)
            {
                return;
            }

            ball.ApexReached -= OnBallApex;
            ball.Bounced -= OnBallBounced;
            ball.Grounded -= OnBallGrounded;
            ball.Lost -= OnBallLost;
        }

        public bool BeginToss()
        {
            if (State == GameState.Menu)
            {
                StartGame();
            }

            if (State != GameState.Ready)
            {
                Debug.Log($"[Jackstone] Toss ignored in state {State}");
                return false;
            }

            roundStartTime = Time.time;
            lastRoundWon = false;
            SetState(GameState.Toss);

            if (ui != null)
            {
                ui.SetGrabs(0, RequiredJacks);
                ui.SetHint("hintGrab");
            }

            return true;
        }

        public void RegisterGrab(int count)
        {
            if (audio != null)
            {
                audio.Play(Sfx.Grab);
            }

            if (ui == null)
            {
                return;
            }

            ui.SetGrabs(count, RequiredJacks);

            if (count >= RequiredJacks)
            {
                ui.SetHint("hintCatch");
            }
        }

        public void StartGame()
        {
            if (State == GameState.Profile)
            {
                Debug.Log("[Jackstone] StartGame ignored while the profile panel is open");
                return;
            }

            Score = 0;
            Misses = 0;
            CurrentStageIndex = 0;
            lastRoundWon = false;
            runStartTime = Time.time;

            if (stones != null)
            {
                stones.ClearLayout();
            }

            PrepareStage();
            BeginScatterPhase();

            if (ui != null)
            {
                ui.ShowHud();
            }

            Debug.Log("[Jacks] GameStart");
        }

        public void Advance()
        {
            if (State != GameState.Result)
            {
                return;
            }

            if (!lastRoundWon)
            {
                Retry();
                return;
            }

            CurrentStageIndex++;

            if (CurrentStageIndex >= StageCount)
            {
                SetState(GameState.GameComplete);
                float runSeconds = runStartTime > 0f ? Time.time - runStartTime : 0f;
                PlayerProfile.RecordRun(true, Score, StageCount, runSeconds, Misses);
                Debug.Log($"[Jacks] GameComplete score={Score} best={BestScore} misses={Misses} time={runSeconds:F1}s");

                if (ui != null)
                {
                    ui.ShowComplete(Score, BestScore);
                }

                return;
            }

            PrepareStage();
            ResumeRound();

            if (ui != null)
            {
                ui.ShowHud();
            }

            Debug.Log($"[Jacks] Round {CurrentStage.stageNumber} {CurrentStage.stageName}");
        }

        public void Retry()
        {
            if (State != GameState.Result)
            {
                return;
            }

            PrepareStage();
            ResumeRound();

            if (ui != null)
            {
                ui.ShowHud();
            }

            Debug.Log($"[Jacks] Retry round {CurrentStage.stageName}");
        }

        public void JumpToStage(int index)
        {
            if (catalog == null || StageCount == 0)
            {
                Debug.LogError("[Jacks] JumpToStage without a stage catalog");
                return;
            }

            CurrentStageIndex = Mathf.Clamp(index, 0, StageCount - 1);
            lastRoundWon = false;
            PrepareStage();
            ResumeRound();

            if (ui != null)
            {
                ui.ShowHud();
            }

            Debug.Log($"[Jacks] JumpToStage {CurrentStage.stageName}");
        }

        public void ScatterAgain()
        {
            if (stones != null)
            {
                stones.ClearLayout();
            }

            PrepareStage();
            BeginScatterPhase();

            if (ui != null)
            {
                ui.ShowHud();
            }

            Debug.Log($"[Jacks] New scatter for {CurrentStage?.stageName}");
        }

        private void ResumeRound()
        {
            if (ball != null)
            {
                ball.ResetToHand();

                if (CurrentBall != null)
                {
                    ball.ApplyBall(CurrentBall);
                }
            }

            SetState(GameState.Ready);

            if (ui != null)
            {
                ui.SetGrabs(0, RequiredJacks);
                ui.SetPower(0f);
                ui.SetRating(string.Empty, Color.white);
                ui.SetHint("hintReady");
            }

            float spread = stones != null ? stones.AverageDistance() : 0f;
            Debug.Log($"[Jacks] Round {CurrentStage?.stageName} on the first scatter, spread={spread:F2}");
        }

        private GameState stateBeforePause = GameState.Menu;

        public bool IsPaused { get; private set; }

        public bool CanPause
        {
            get
            {
                return !IsPaused && (State == GameState.Scatter || State == GameState.ScatterFlight ||
                                     State == GameState.Ready || State == GameState.Toss || State == GameState.Pickup);
            }
        }

        public void PauseGame()
        {
            if (!CanPause)
            {
                Debug.Log($"[Jacks] Pause ignored in state {State}");
                return;
            }

            stateBeforePause = State;
            IsPaused = true;
            SetState(GameState.Paused);
            Time.timeScale = 0f;

            if (ui != null)
            {
                ui.ShowPause();
            }

            Debug.Log($"[Jacks] Paused from {stateBeforePause} score={Score} round={CurrentStage?.stageName}");
        }

        public void ResumeGame()
        {
            if (!IsPaused)
            {
                return;
            }

            IsPaused = false;
            Time.timeScale = 1f;
            SetState(stateBeforePause);

            if (ui != null)
            {
                ui.HidePause();
            }

            Debug.Log($"[Jacks] Resumed into {stateBeforePause}");
        }

        public void RestartRun()
        {
            LeavePause();
            RecordAbandonedRun();
            StartGame();
            Debug.Log("[Jacks] Run restarted from the pause panel");
        }

        public void QuitToTitle()
        {
            LeavePause();
            RecordAbandonedRun();

            Score = 0;
            Misses = 0;
            CurrentStageIndex = 0;
            runStartTime = 0f;

            if (stones != null)
            {
                stones.ClearLayout();
            }

            PrepareStage();
            SetState(GameState.Menu);

            if (ui != null)
            {
                ui.HidePause();
                ui.ShowMenu(BestScore);
            }

            Debug.Log("[Jacks] QuitToTitle");
        }

        public void QuitApplication()
        {
            Debug.Log($"[Jacks] Exit pressed - quitting. version={Application.version}");
#if UNITY_EDITOR
            UnityEditor.EditorApplication.isPlaying = false;
#else
            Application.Quit();
#endif
        }

        private void LeavePause()
        {
            IsPaused = false;
            Time.timeScale = 1f;

            if (ui != null)
            {
                ui.HidePause();
            }
        }

        private void RecordAbandonedRun()
        {
            bool inRun = State == GameState.Toss || State == GameState.Pickup || State == GameState.Ready ||
                         State == GameState.Scatter || State == GameState.ScatterFlight ||
                         (State == GameState.Paused && stateBeforePause != GameState.Menu);

            if (!inRun || runStartTime <= 0f)
            {
                return;
            }

            float seconds = Mathf.Max(0f, Time.time - runStartTime);
            PlayerProfile.RecordRun(false, Score, CurrentStageIndex, seconds, Misses);
            Debug.Log($"[Jacks] Abandoned run recorded rounds={CurrentStageIndex} score={Score} misses={Misses} time={seconds:F1}s");
        }

        public void ShowProfile()
        {
            if (State != GameState.Menu)
            {
                Debug.Log($"[Jackstone] Profile ignored in state {State}");
                return;
            }

            BestScore = PlayerProfile.BestScore;
            SetState(GameState.Profile);

            if (ui != null)
            {
                ui.ShowProfile();
            }

            Debug.Log($"[Jacks] Profile open player={PlayerProfile.PlayerName} runs={PlayerProfile.Runs} best={PlayerProfile.BestScore}");
        }

        private void BeginScatterPhase()
        {
            if (stones != null)
            {
                stones.ResetAll();
            }

            if (ball != null)
            {
                ball.ResetToHand();

                if (CurrentBall != null)
                {
                    ball.ApplyBall(CurrentBall);
                }
            }

            ScatterRating = 0;
            SetState(GameState.Scatter);

            if (ui != null)
            {
                ui.SetPower(0f);
                ui.SetRating(string.Empty, Color.white);
                ui.SetHint("hintFlick");
            }

            Debug.Log($"[Jacks] Scatter phase round={CurrentStage?.stageName} ball={CurrentBall?.displayName}");
        }

        public bool CanAim { get { return State == GameState.Scatter; } }

        public bool ScatterFlick(Vector3 direction, float power01)
        {
            if (State != GameState.Scatter || ball == null)
            {
                Debug.Log($"[Jacks] Scatter flick ignored in state {State}");
                return false;
            }

            if (stones != null)
            {
                stones.SetScatterPhysics(true);
            }

            ball.Flick(direction, power01);
            lastScatterPower = Mathf.Clamp01(power01);
            SetState(GameState.ScatterFlight);

            if (ui != null)
            {
                ui.SetPower(0f);
                ui.SetHint(string.Empty);
            }

            if (audio != null)
            {
                audio.Play(Sfx.Toss);
            }

            StartCoroutine(ScatterRoutine());
            return true;
        }

        private float lastScatterPower = 0.5f;

        private IEnumerator ScatterRoutine()
        {
            float impactDeadline = Time.time + 1.4f;

            while (ball != null && !ball.ScatterImpacted && Time.time < impactDeadline)
            {
                yield return null;
            }

            Vector3 impact = new Vector3(0f, 0.22f, 0f);

            if (ball != null)
            {
                impact = ball.transform.position;
                impact.x = Mathf.Clamp(impact.x, -0.9f, 0.9f);
                impact.y = 0.22f;
                impact.z = Mathf.Clamp(impact.z, -0.9f, 0.9f);
            }

            DustPuff.Burst(impact);

            if (stones != null && ball != null)
            {
                stones.ApplyScatterImpulse(impact, lastScatterPower, ball.PushStrength);
            }

            float settled = Time.time;

            while (Time.time - settled < scatterSettleSeconds)
            {
                if (Time.time - settled > 0.7f && (stones == null || stones.AllSettled(0.35f)))
                {
                    break;
                }

                yield return new WaitForSeconds(0.1f);
            }

            if (stones != null)
            {
                stones.ClampAndFreeze();
                stones.CaptureLayout();
            }

            if (ball != null)
            {
                ball.StopScatter();
            }

            float spread = stones != null ? stones.AverageDistance() : 0f;
            ScatterRating = spread >= 1.05f ? 3 : spread >= 0.85f ? 2 : 1;

            string key = ScatterRating == 3 ? "ratingGreat" : ScatterRating == 2 ? "ratingGood" : "ratingWeak";
            Color color = ScatterRating == 3 ? new Color(0.55f, 0.95f, 0.6f) : ScatterRating == 2 ? new Color(1f, 0.86f, 0.4f) : new Color(1f, 0.55f, 0.5f);

            if (ui != null)
            {
                ui.SetRating(Strings.Get(key), color);
            }

            Debug.Log($"[Jacks] Scatter settled spread={spread:F2} rating={ScatterRating} ({key})");

            yield return new WaitForSeconds(1.1f);

            if (ui != null)
            {
                ui.SetRating(string.Empty, Color.white);
                ui.SetHint("hintReady");
            }

            if (ball != null)
            {
                ball.ResetToHand();
            }

            SetState(GameState.Ready);
        }

        public void RegisterTouch()
        {
            if (State != GameState.Toss && State != GameState.Pickup)
            {
                return;
            }

            Debug.Log("[Jacks] Touch fault: two jacks were touching");
            FailRound("touch");
        }

        public void CloseProfile()
        {
            if (State != GameState.Profile)
            {
                return;
            }

            BestScore = PlayerProfile.BestScore;
            SetState(GameState.Menu);

            if (ui != null)
            {
                ui.ShowMenu(BestScore);
            }

            Debug.Log("[Jacks] Profile closed");
        }

        public void FailRound(string reasonKey)
        {
            if (State == GameState.Result || State == GameState.GameComplete)
            {
                return;
            }

            lastRoundWon = false;
            Misses++;
            Score = Mathf.Max(0, Score - 25);
            string reason = reasonKey == "early"
                ? $"Caught too early - you need {RequiredJacks} jacks"
                : Strings.Get(reasonKey);
            Debug.Log($"[Jacks] RoundFail reason={reasonKey} grabbed={GrabCount}/{RequiredJacks} misses={Misses}");

            if (audio != null)
            {
                audio.Play(Sfx.Fail);
            }

            SetState(GameState.Result);

            if (ui != null)
            {
                ui.ShowResult(false, reason, Score, BestScore);
            }

            StartCoroutine(ReturnBallAfter(0.7f));
        }

        public void TryCatch()
        {
            if (State != GameState.Toss && State != GameState.Pickup)
            {
                return;
            }

            if (GrabCount >= RequiredJacks)
            {
                WinRound();
                return;
            }

            FailRound("early");
        }

        private void OnBallApex()
        {
            if (State != GameState.Toss)
            {
                return;
            }

            SetState(GameState.Pickup);
        }

        private void OnBallLost()
        {
            if (State == GameState.Toss || State == GameState.Pickup)
            {
                FailRound("timeout");
            }
        }

        private void OnBallBounced()
        {
            if (State != GameState.Toss && State != GameState.Pickup)
            {
                return;
            }

            Debug.Log($"[Jacks] Bounce {ball.BounceCount} - one bounce is allowed, the next one ends the round");

            if (ui != null && GrabCount >= RequiredJacks)
            {
                ui.SetHint("hintCatch");
            }
        }

        private void OnBallGrounded()
        {
            if (State != GameState.Toss && State != GameState.Pickup)
            {
                return;
            }

            Debug.Log($"[Jacks] Bounce {ball.BounceCount} - the ball came down twice");
            FailRound("bounced");
        }

        private void WinRound()
        {
            lastRoundWon = true;
            SetState(GameState.Catch);

            if (ball != null)
            {
                ball.CatchToHand();
            }

            float elapsed = roundStartTime > 0f ? Time.time - roundStartTime : 0f;
            int speedBonus = Mathf.Clamp(Mathf.RoundToInt(90f - elapsed * 30f), 0, 90);
            int scatterBonus = CurrentStageIndex == 0 ? ScatterRating * 10 : 0;
            Score += 100 + speedBonus + scatterBonus;

            if (Score > BestScore)
            {
                BestScore = Score;
                PlayerProfile.SetBestScore(BestScore);
            }

            if (audio != null)
            {
                audio.Play(Sfx.Win);
            }

            Debug.Log($"[Jacks] RoundClear {CurrentStage.stageName} time={elapsed:F2}s bonus={speedBonus} scatter={scatterBonus} score={Score} best={BestScore}");
            SetState(GameState.Result);

            if (ui != null)
            {
                ui.ShowResult(true, string.Empty, Score, BestScore);
            }
        }

        private IEnumerator ReturnBallAfter(float delay)
        {
            yield return new WaitForSeconds(delay);

            if (ball != null && !lastRoundWon)
            {
                ball.ResetToHand();
            }
        }

        private void PrepareStage()
        {
            CurrentStage = catalog != null ? catalog.Get(CurrentStageIndex) : null;

            if (CurrentStage == null)
            {
                Debug.LogError("[Jacks] No stage catalog or stage data");
                return;
            }

            if (ball != null)
            {
                ball.SetStage(CurrentStage);
                ball.ResetToHand();
            }

            if (stones != null)
            {
                stones.ResetAll();
            }

            if (ui != null)
            {
                ui.SetStage(CurrentStage, 0, CurrentStage.requiredJacks, Score, BestScore);
            }

            Debug.Log($"[Jacks] Round {CurrentStage.stageNumber} {CurrentStage.stageName} needs {CurrentStage.requiredJacks}");
        }

        private void SetState(GameState next)
        {
            State = next;
            Debug.Log($"[Jacks] State -> {next}");
        }
    }
}
