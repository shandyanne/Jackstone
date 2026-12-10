using System.Collections;
using UnityEngine;

namespace Jackstone
{
    public class GameManager : MonoBehaviour
    {
        public const string BestScoreKey = "Jackstone.BestScore";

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
        public Language Language { get; private set; } = Language.Filipino;
        public bool CanGrab { get { return State == GameState.Toss || State == GameState.Pickup; } }
        public int RequiredStones { get { return CurrentStage != null ? CurrentStage.requiredStones : 1; } }
        public int GrabCount { get { return stones != null ? stones.GrabCount : 0; } }
        public int StageCount { get { return catalog != null ? catalog.Count : 0; } }

        private float roundStartTime;
        private bool lastRoundWon;

        private void Awake()
        {
            Instance = this;
        }

        private void Start()
        {
            BestScore = PlayerPrefs.GetInt(BestScoreKey, 0);
            CurrentStageIndex = 0;
            PrepareStage();
            SetState(GameState.Menu);

            if (ball != null)
            {
                ball.Bounced += OnBallBounced;
                ball.ApexReached += OnBallApex;
                ball.Lost += OnBallLost;
            }

            if (ui != null)
            {
                ui.ShowMenu(BestScore);
            }

            Debug.Log($"[Jackstone] Ready. Best={BestScore} stages={StageCount}");
        }

        private void OnDisable()
        {
            if (ball == null)
            {
                return;
            }

            ball.Bounced -= OnBallBounced;
            ball.ApexReached -= OnBallApex;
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
                ui.SetGrabs(0, RequiredStones);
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

            ui.SetGrabs(count, RequiredStones);

            if (count >= RequiredStones)
            {
                ui.SetHint("hintHold");
            }
        }

        public void StartGame()
        {
            Score = 0;
            Misses = 0;
            CurrentStageIndex = 0;
            lastRoundWon = false;
            PrepareStage();
            SetState(GameState.Ready);

            if (ui != null)
            {
                ui.ShowHud();
                ui.SetHint("hintReady");
            }

            Debug.Log("[Jackstone] GameStart");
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
                Debug.Log($"[Jackstone] GameComplete score={Score} best={BestScore} misses={Misses}");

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

            Debug.Log($"[Jackstone] Stage {CurrentStage.stageNumber} {CurrentStage.filipinoName}");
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

            Debug.Log($"[Jackstone] Retry stage {CurrentStage.filipinoName}");
        }

        public void JumpToStage(int index)
        {
            if (catalog == null || StageCount == 0)
            {
                Debug.LogError("[Jackstone] JumpToStage without a stage catalog");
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

            Debug.Log($"[Jackstone] JumpToStage {CurrentStage.filipinoName}");
        }

        public void FailRound(string reason)
        {
            if (State == GameState.Result || State == GameState.GameComplete)
            {
                return;
            }

            lastRoundWon = false;
            Misses++;
            Score = Mathf.Max(0, Score - 25);
            Debug.Log($"[Jackstone] RoundFail reason={reason} grabbed={GrabCount}/{RequiredStones} misses={Misses}");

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

        public void ToggleLanguage()
        {
            Language = Language == Language.Filipino ? Language.English : Language.Filipino;

            if (ui != null)
            {
                ui.RefreshLanguage();
            }

            Debug.Log($"[Jackstone] Language={Language}");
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

        private void OnBallBounced(int index)
        {
            if (State != GameState.Toss && State != GameState.Pickup)
            {
                return;
            }

            if (audio != null)
            {
                audio.Play(Sfx.Bounce, index == 1 ? 1f : 0.8f);
            }

            if (index == 1 && GrabCount >= RequiredStones)
            {
                WinRound();
                return;
            }

            if (index >= 2)
            {
                FailRound(GrabCount < RequiredStones ? "wrongCount" : "timeout");
                return;
            }

            if (ui != null)
            {
                ui.SetHint("hintShort");
            }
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
                PlayerPrefs.SetInt(BestScoreKey, BestScore);
                PlayerPrefs.Save();
            }

            if (audio != null)
            {
                audio.Play(Sfx.Win);
            }

            Debug.Log($"[Jackstone] StageClear {CurrentStage.filipinoName} time={elapsed:F2}s bonus={speedBonus} score={Score} best={BestScore}");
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
                Debug.LogError("[Jackstone] No stage catalog or stage data");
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
                ui.SetStage(CurrentStage, 0, CurrentStage.requiredStones, Score, BestScore);
            }

            Debug.Log($"[Jackstone] Stage {CurrentStage.stageNumber} {CurrentStage.filipinoName} needs {CurrentStage.requiredStones}");
        }

        private void SetState(GameState next)
        {
            State = next;
            Debug.Log($"[Jackstone] State -> {next}");
        }
    }
}
