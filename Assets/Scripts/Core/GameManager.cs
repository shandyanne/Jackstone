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
        }

        private void Start()
        {
            PlayerProfile.Load();
            BestScore = PlayerProfile.BestScore;
            CurrentStageIndex = 0;
            PrepareStage();
            SetState(GameState.Menu);

            if (ball != null)
            {
                ball.ApexReached += OnBallApex;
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

            if (stones != null)
            {
                stones.ResetAll();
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
            PrepareStage();
            SetState(GameState.Ready);

            if (ui != null)
            {
                ui.ShowHud();
                ui.SetHint("hintReady");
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
            SetState(GameState.Ready);

            if (ui != null)
            {
                ui.ShowHud();
                ui.SetHint("hintReady");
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
            SetState(GameState.Ready);

            if (ui != null)
            {
                ui.ShowHud();
                ui.SetHint("hintReady");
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
            SetState(GameState.Ready);

            if (ui != null)
            {
                ui.ShowHud();
                ui.SetHint("hintReady");
            }

            Debug.Log($"[Jacks] JumpToStage {CurrentStage.stageName}");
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

        private void OnBallGrounded()
        {
            if (State != GameState.Toss && State != GameState.Pickup)
            {
                return;
            }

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
            Score += 100 + speedBonus;

            if (Score > BestScore)
            {
                BestScore = Score;
                PlayerProfile.SetBestScore(BestScore);
            }

            if (audio != null)
            {
                audio.Play(Sfx.Win);
            }

            Debug.Log($"[Jacks] RoundClear {CurrentStage.stageName} time={elapsed:F2}s bonus={speedBonus} score={Score} best={BestScore}");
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
