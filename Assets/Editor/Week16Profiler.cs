using System;
using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Text;
using UnityEditor;
using Unity.Profiling;
using UnityEngine;

namespace Jackstone.EditorTools
{
    public static class Week16Profiler
    {
        private const string EvidenceFolder = "docs/MAURICIO_Shandy_23-10039_Jackstone/Week_16/Evidence";
        private const float RunSeconds = 20f;
        private const int Runs = 3;

        private static string folder;

        [MenuItem("Tools/Week 16/Run Performance Capture (press Play first)")]
        public static void Capture()
        {
            if (!EditorApplication.isPlaying)
            {
                Debug.LogError("[Week16] press Play first, then run the performance capture");
                return;
            }

            GameManager game = UnityEngine.Object.FindAnyObjectByType<GameManager>();

            if (game == null)
            {
                Debug.LogError("[Week16] no GameManager in the open scene");
                return;
            }

            folder = Path.GetFullPath(Path.Combine(Application.dataPath, "..", EvidenceFolder));
            Directory.CreateDirectory(Path.Combine(folder, "raw_csv"));

            game.StartCoroutine(Run(game));
            Debug.Log("[Week16] performance capture started");
        }

        private static IEnumerator Run(GameManager game)
        {
            BallController ball = UnityEngine.Object.FindAnyObjectByType<BallController>();
            StoneSelector stones = UnityEngine.Object.FindAnyObjectByType<StoneSelector>();

            int previousTarget = Application.targetFrameRate;
            int previousVSync = QualitySettings.vSyncCount;

            QualitySettings.vSyncCount = 0;
            Application.targetFrameRate = -1;
            Screen.SetResolution(1080, 1920, false);

            yield return new WaitForSecondsRealtime(0.6f);

            StringBuilder summary = new StringBuilder();
            summary.AppendLine("WEEK 16 PERFORMANCE CAPTURE");
            summary.AppendLine($"unity={Application.unityVersion} screen={Screen.width}x{Screen.height} " +
                               $"uncapped=true targetFps={Application.targetFrameRate} vsync={QualitySettings.vSyncCount} " +
                               $"cpu={SystemInfo.processorType} gpu={SystemInfo.graphicsDeviceName}");
            summary.AppendLine($"runs={Runs} secondsPerRun={RunSeconds:F0} scene=Jackstone");
            summary.AppendLine();

            yield return Sample(game, ball, stones, "control", 10f, false, summary);

            for (int run = 0; run < Runs; run++)
            {
                yield return Sample(game, ball, stones, $"run{run + 1}", RunSeconds, true, summary);
            }

            summary.AppendLine();
            summary.AppendLine("budget: 16.67 ms per frame at 60 fps");
            File.WriteAllText(Path.Combine(folder, "perf_summary.txt"), summary.ToString());

            Application.targetFrameRate = previousTarget;
            QualitySettings.vSyncCount = previousVSync;

            Debug.Log($"[Week16] capture finished, summary in {folder}");
            EditorApplication.isPlaying = false;
        }

        private static IEnumerator Sample(GameManager game, BallController ball, StoneSelector stones,
                                          string label, float seconds, bool drive, StringBuilder summary)
        {
                ProfilerRecorder main = ProfilerRecorder.StartNew(ProfilerCategory.Internal, "Main Thread", 15);
                ProfilerRecorder gc = ProfilerRecorder.StartNew(ProfilerCategory.Memory, "GC Allocated In Frame", 15);

                if (drive)
                {
                    game.StartGame();
                }

                float nextAction = 0f;
                float start = Time.realtimeSinceStartup;
                int capacity = 24000;
                float[] frameTimes = new float[capacity];
                float[] mainTimes = new float[capacity];
                float[] gcKb = new float[capacity];
                float[] elapsedTimes = new float[capacity];
                int count = 0;
                int shadowBefore = StoneView.ShadowWrites;

                while (Time.realtimeSinceStartup - start < seconds && count < capacity)
                {
                    float elapsed = Time.realtimeSinceStartup - start;

                    if (drive && elapsed >= nextAction)
                    {
                        nextAction = elapsed + 2.2f;
                        Drive(game, ball, stones);
                    }

                    float frameMs = Time.unscaledDeltaTime * 1000f;
                    float mainMs = main.Valid ? main.LastValue / 1000000f : 0f;

                    frameTimes[count] = frameMs;
                    mainTimes[count] = mainMs;
                    gcKb[count] = gc.Valid ? gc.LastValue / 1024f : 0f;
                    elapsedTimes[count] = elapsed;

                    count++;
                    yield return null;
                }

                main.Dispose();
                gc.Dispose();

                string path = Path.Combine(folder, "raw_csv", $"perf_{label}.csv");
                StringBuilder csv = new StringBuilder("frame,t,frameMs,mainThreadMs,gcKB,managedMB\n");

                for (int i = 0; i < count; i++)
                {
                    csv.AppendLine(string.Format(CultureInfo.InvariantCulture,
                        "{0},{1:F3},{2:F3},{3:F3},{4:F1},{5:F2}",
                        i, elapsedTimes[i], frameTimes[i], mainTimes[i], gcKb[i],
                        GC.GetTotalMemory(false) / 1048576f));
                }

                File.WriteAllText(path, csv.ToString());

                float[] sortedFrame = (float[])frameTimes.Clone();
                Array.Sort(sortedFrame, 0, count);
                float[] sortedMain = (float[])mainTimes.Clone();
                Array.Sort(sortedMain, 0, count);

                float avgFrame = Average(frameTimes, count);
                float p95Frame = Percentile(sortedFrame, count, 0.95f);
                float avgMain = Average(mainTimes, count);
                float p95Main = Percentile(sortedMain, count, 0.95f);
                float avgGc = Average(gcKb, count);
                float shadowRate = (StoneView.ShadowWrites - shadowBefore) / seconds;

                summary.AppendLine($"{label}: frames={count} avgFrame={avgFrame:F2}ms p95Frame={p95Frame:F2}ms " +
                                   $"avgMain={avgMain:F2}ms p95Main={p95Main:F2}ms " +
                                   $"gcKBPerFrame={avgGc:F2} shadowWritesPerSec={shadowRate:F1} " +
                                   $"managed={GC.GetTotalMemory(false) / 1048576f:F1}MB " +
                                   $"file=raw_csv/{Path.GetFileName(path)}");

                Debug.Log($"[Week16] {label} avgFrame={avgFrame:F2}ms p95Main={p95Main:F2}ms gc={avgGc:F2}KB/frame");
        }

        private static void Drive(GameManager game, BallController ball, StoneSelector stones)
        {
            switch (game.State)
            {
                case GameState.Scatter:
                    game.ScatterFlick(Vector3.forward, 0.8f);
                    break;

                case GameState.Ready:
                    if (ball != null)
                    {
                        ball.Toss(1f);
                    }
                    break;

                case GameState.Toss:
                case GameState.Pickup:
                    if (stones != null)
                    {
                        for (int i = 0; i < 10 && stones.GrabCount < game.RequiredJacks; i++)
                        {
                            stones.TryGrabIndex(i);
                        }
                    }

                    game.TryCatch();
                    break;

                case GameState.Result:
                    game.Advance();
                    break;
            }
        }

        private static float Average(float[] values, int count)
        {
            float total = 0f;

            for (int i = 0; i < count; i++)
            {
                total += values[i];
            }

            return count > 0 ? total / count : 0f;
        }

        private static float Percentile(float[] sorted, int count, float fraction)
        {
            if (count == 0)
            {
                return 0f;
            }

            int index = Mathf.Clamp(Mathf.RoundToInt((count - 1) * fraction), 0, count - 1);
            return sorted[index];
        }
    }
}
