using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using UnityEditor;
using UnityEngine;

namespace Jackstone.EditorTools
{
    public static class Week13Checks
    {
        private const string EvidenceFolder = "docs/MAURICIO_Shandy_23-10039_Jackstone/Week_13/Evidence";
        private const string LogName = "week13_checks.log";

        private static int passed;
        private static int failed;
        private static readonly StringBuilder log = new StringBuilder();

        [MenuItem("Tools/Week 13/Run Data Checks")]
        public static void RunDataChecks()
        {
            passed = 0;
            failed = 0;
            log.Clear();

            string scratch = Path.Combine(Application.persistentDataPath, "Jacks_week13_scratch");
            int realLegacy = PlayerPrefs.GetInt(GameManager.BestScoreKey, 0);
            bool hadLegacy = PlayerPrefs.HasKey(GameManager.BestScoreKey);
            string realSalt = PlayerPrefs.GetString(PlayerProfile.SaltKey, string.Empty);
            bool hadSalt = PlayerPrefs.HasKey(PlayerProfile.SaltKey);

            Line($"Jackstone Week 13 PT5 checks");
            Line($"unity={Application.unityVersion} platform={Application.platform} batch={Application.isBatchMode}");
            Line($"scratch={scratch}");
            Line($"realProfile={Path.Combine(Application.persistentDataPath, "Jacks", "profile.json")} (never opened by these checks)");
            Line(string.Empty);

            PlayerProfile.SetDataDirectory(scratch);

            try
            {
                CleanScratch(scratch);

                CheckL1();
                CheckL2();
                CheckL3();
                CheckL4();
                CheckL5();
                CheckL6();
                CheckL7();
                CheckL8(scratch);
                CheckL9();
                CheckL10(scratch);
                CheckL11(scratch);
                CheckL12();
                CheckL13();
                CheckL14();
                CheckL15();
            }
            catch (Exception e)
            {
                Line($"FAIL  EXCEPTION  {e.GetType().Name}: {e.Message}");
                Debug.LogError($"[Week13] checks threw: {e}");
                failed++;
            }
            finally
            {
                PlayerProfile.SetDataDirectory(null);

                if (hadLegacy)
                {
                    PlayerPrefs.SetInt(GameManager.BestScoreKey, realLegacy);
                }
                else
                {
                    PlayerPrefs.DeleteKey(GameManager.BestScoreKey);
                }

                if (hadSalt)
                {
                    PlayerPrefs.SetString(PlayerProfile.SaltKey, realSalt);
                }
                else
                {
                    PlayerPrefs.DeleteKey(PlayerProfile.SaltKey);
                }

                PlayerPrefs.Save();

                try
                {
                    if (Directory.Exists(scratch))
                    {
                        Directory.Delete(scratch, true);
                    }
                }
                catch (Exception e)
                {
                    Line($"NOTE  scratch folder could not be deleted: {e.Message}");
                }
            }

            Line(string.Empty);
            Line($"TOTAL: {passed} passed, {failed} failed");

            string path = WriteLog();
            if (failed == 0)
            {
                Debug.Log($"[Week13] checks finished: {passed} passed, 0 failed. Log: {path}");
            }
            else
            {
                Debug.LogError($"[Week13] checks finished: {passed} passed, {failed} failed. Log: {path}");
            }
        }

        private static void CheckL1()
        {
            PlayerPrefs.DeleteKey(GameManager.BestScoreKey);
            PlayerPrefs.Save();
            CleanScratch(Path.Combine(Application.persistentDataPath, "Jacks_week13_scratch"));

            bool loaded = PlayerProfile.Load();
            bool ok = loaded
                && !File.Exists(PlayerProfile.SavePath)
                && PlayerProfile.PlayerName == PlayerProfile.DefaultName
                && PlayerProfile.Runs == 0
                && PlayerProfile.Clears == 0
                && PlayerProfile.BestScore == 0
                && PlayerProfile.BestRuns.Count == 0;

            Check("L1", ok, $"fresh load file={File.Exists(PlayerProfile.SavePath)} name={PlayerProfile.PlayerName} runs={PlayerProfile.Runs} board={PlayerProfile.BestRuns.Count}");
        }

        private static void CheckL2()
        {
            string spaces = PlayerProfile.SanitizeName("  Shandy  Anne\u0001  ");
            string longName = PlayerProfile.SanitizeName("ABCDEFGHIJKLMNOPQRST");
            string blank = PlayerProfile.SanitizeName("   ");

            bool ok = spaces == "Shandy Anne" && longName.Length == 16 && longName == "ABCDEFGHIJKLMNOP" && blank == PlayerProfile.DefaultName;
            Check("L2", ok, $"spaces='{spaces}' long='{longName}' length={longName.Length} blank='{blank}'");
        }

        private static void CheckL3()
        {
            bool set = PlayerProfile.SetName("Shandy Mauricio");
            string text = File.Exists(PlayerProfile.SavePath) ? File.ReadAllText(PlayerProfile.SavePath) : string.Empty;
            bool reloaded = PlayerProfile.Load();

            bool ok = set && reloaded && PlayerProfile.PlayerName == "Shandy Mauricio" && string.IsNullOrEmpty(PlayerProfile.LastError)
                && text.Contains("\"sig\"") && text.Contains("\"payload\"");

            Check("L3", ok, $"file={File.Exists(PlayerProfile.SavePath)} sig={(text.Contains("\"sig\""))} name='{PlayerProfile.PlayerName}' error='{PlayerProfile.LastError}'");
        }

        private static void CheckL4()
        {
            string text = File.ReadAllText(PlayerProfile.SavePath);
            string tampered = text.Replace("\"runs\": 0", "\"runs\": 5");
            PlayerProfile.WriteRawForTests(tampered);

            bool loaded = PlayerProfile.Load();
            bool quarantined = File.Exists(PlayerProfile.SavePath + ".bad");
            bool ok = !loaded && quarantined && PlayerProfile.Runs == 0
                && PlayerProfile.PlayerName == PlayerProfile.DefaultName
                && PlayerProfile.LastError.IndexOf("signature", StringComparison.OrdinalIgnoreCase) >= 0;

            Check("L4", ok, $"refused={!loaded} quarantined={quarantined} name='{PlayerProfile.PlayerName}' error='{PlayerProfile.LastError}'");
        }

        private static void CheckL5()
        {
            PlayerProfile.WriteRawForTests("{\"schema\":1,\"sig\":\"abc");
            bool loaded = PlayerProfile.Load();
            bool ok = !loaded && PlayerProfile.PlayerName == PlayerProfile.DefaultName && !string.IsNullOrEmpty(PlayerProfile.LastError);
            Check("L5", ok, $"refused={!loaded} name='{PlayerProfile.PlayerName}' error='{PlayerProfile.LastError}'");
        }

        private static void CheckL6()
        {
            ProfileEnvelope envelope = new ProfileEnvelope
            {
                schema = PlayerProfile.SchemaVersion + 5,
                sig = "irrelevant",
                payload = new ProfilePayload { schema = PlayerProfile.SchemaVersion + 5, playerName = "FUTURE" }
            };
            PlayerProfile.WriteRawForTests(JsonUtility.ToJson(envelope, true));

            bool loaded = PlayerProfile.Load();
            bool ok = !loaded && PlayerProfile.LastError.IndexOf("newer", StringComparison.OrdinalIgnoreCase) >= 0;
            Check("L6", ok, $"refused={!loaded} error='{PlayerProfile.LastError}'");
        }

        private static void CheckL7()
        {
            ProfilePayload payload = new ProfilePayload
            {
                schema = PlayerProfile.SchemaVersion,
                playerName = "CLAMP",
                runs = 3,
                clears = -5,
                bestScore = -9,
                totalMisses = -2,
                lastPlayedUtc = string.Empty,
                topRuns = new List<RunRecord>
                {
                    new RunRecord { score = -100, rounds = 42, millis = -5000, misses = -3 },
                    new RunRecord { score = 250, rounds = 3, millis = 4200, misses = 1 }
                }
            };

            PlayerProfile.WritePayloadForTests(payload);
            bool loaded = PlayerProfile.Load();
            bool ok = loaded
                && PlayerProfile.BestScore == 0
                && PlayerProfile.TotalMisses == 0
                && PlayerProfile.Clears == 0
                && PlayerProfile.BestRuns.Count == 2
                && PlayerProfile.BestRuns[0].score == 250
                && PlayerProfile.BestRuns[1].score == 0
                && PlayerProfile.BestRuns[1].rounds <= 10
                && PlayerProfile.BestRuns[1].millis == 0;

            Check("L7", ok, $"loaded={loaded} best={PlayerProfile.BestScore} misses={PlayerProfile.TotalMisses} clears={PlayerProfile.Clears} board={PlayerProfile.BestRuns.Count} first={PlayerProfile.BestRuns[0].score}");
        }

        private static void CheckL8(string scratch)
        {
            CleanScratch(scratch);
            PlayerPrefs.DeleteKey(GameManager.BestScoreKey);
            PlayerProfile.Load();

            int[] scores = { 100, 300, 200, 500, 400, 250, 600 };
            for (int i = 0; i < scores.Length; i++)
            {
                PlayerProfile.RecordRun(true, scores[i], 10, 40f - i, i);
            }

            bool sorted = PlayerProfile.BestRuns.Count == 5
                && PlayerProfile.BestRuns[0].score == 600
                && PlayerProfile.BestRuns[1].score == 500
                && PlayerProfile.BestRuns[2].score == 400
                && PlayerProfile.BestRuns[3].score == 300
                && PlayerProfile.BestRuns[4].score == 250;
            int boardCount = PlayerProfile.BestRuns.Count;
            int boardFirst = boardCount > 0 ? PlayerProfile.BestRuns[0].score : -1;

            PlayerProfile.ResetProfile();
            PlayerProfile.Load();
            PlayerProfile.RecordRun(true, 1000, 10, 9f, 0);
            PlayerProfile.RecordRun(true, 1000, 10, 3f, 0);
            bool tieBreak = PlayerProfile.BestRuns[0].millis < PlayerProfile.BestRuns[1].millis
                && PlayerProfile.BestRuns[0].millis == 3000;

            bool ok = sorted && tieBreak;
            Check("L8", ok, $"top5={sorted} first={boardFirst} count={boardCount} tie={tieBreak} tieMillis={PlayerProfile.BestRuns[0].millis}");
        }

        private static void CheckL9()
        {
            bool ok = PlayerProfile.ResetProfile();
            bool erased = !File.Exists(PlayerProfile.SavePath)
                && PlayerProfile.PlayerName == PlayerProfile.DefaultName
                && PlayerProfile.Runs == 0
                && PlayerProfile.BestRuns.Count == 0;

            Check("L9", ok && erased, $"returned={ok} file={File.Exists(PlayerProfile.SavePath)} name='{PlayerProfile.PlayerName}' runs={PlayerProfile.Runs} board={PlayerProfile.BestRuns.Count}");
        }

        private static void CheckL10(string scratch)
        {
            string blocked = Path.Combine(scratch, "blocked");
            PlayerProfile.SetDataDirectory(blocked);

            bool saved = false;
            try
            {
                if (Directory.Exists(blocked))
                {
                    Directory.Delete(blocked, true);
                }

                File.WriteAllText(blocked, "not a directory");
                saved = PlayerProfile.Save();
            }
            catch (Exception e)
            {
                Line($"NOTE  L10 setup: {e.Message}");
            }

            string error = PlayerProfile.LastError;
            PlayerProfile.SetDataDirectory(scratch);
            PlayerProfile.Load();

            bool ok = !saved && !string.IsNullOrEmpty(error);
            Check("L10", ok, $"saved={saved} error='{error}'");
        }

        private static void CheckL11(string scratch)
        {
            CleanScratch(scratch);
            PlayerProfile.Load();
            PlayerProfile.SetName("SALTED");
            string saved = File.ReadAllText(PlayerProfile.SavePath);
            string original = PlayerPrefs.GetString(PlayerProfile.SaltKey, string.Empty);

            PlayerPrefs.SetString(PlayerProfile.SaltKey, Convert.ToBase64String(new byte[16]));
            bool refused = !PlayerProfile.Load();

            PlayerPrefs.SetString(PlayerProfile.SaltKey, original);
            PlayerProfile.WriteRawForTests(saved);
            bool restored = PlayerProfile.Load() && PlayerProfile.PlayerName == "SALTED";

            bool ok = !string.IsNullOrEmpty(original) && refused && restored;
            Check("L11", ok, $"saltBytes={original.Length} refusedOnOtherSalt={refused} restored={restored}");
        }

        private static void CheckL12()
        {
            PlayerProfile.ResetProfile();
            PlayerPrefs.SetInt(GameManager.BestScoreKey, 1234);
            PlayerPrefs.Save();

            bool loaded = PlayerProfile.Load();
            bool ok = loaded && PlayerProfile.BestScore == 1234 && File.Exists(PlayerProfile.SavePath);
            Check("L12", ok, $"best={PlayerProfile.BestScore} file={File.Exists(PlayerProfile.SavePath)} name='{PlayerProfile.PlayerName}'");
        }

        private static void CheckL13()
        {
            PlayerProfile.ResetProfile();
            PlayerProfile.RecordRun(true, 800, 10, 30f, 1);
            PlayerProfile.RecordRun(false, 120, 4, 12f, 3);
            PlayerProfile.Save();
            PlayerProfile.Save();

            bool ok = PlayerProfile.Runs == 2 && PlayerProfile.Clears == 1 && PlayerProfile.BestRuns.Count == 2;
            Check("L13", ok, $"runs={PlayerProfile.Runs} clears={PlayerProfile.Clears} board={PlayerProfile.BestRuns.Count}");
        }

        private static void CheckL14()
        {
            string[] patterns = { "UnityWebRequest", "HttpClient", "System.Net", "Firebase", "PlayFab", "ClientSecret" };
            string root = Path.GetFullPath(Path.Combine(Application.dataPath, "Scripts"));
            string editorRoot = Path.GetFullPath(Path.Combine(Application.dataPath, "EditorTools"));
            int matches = 0;

            foreach (string folder in new[] { root, editorRoot })
            {
                if (!Directory.Exists(folder))
                {
                    continue;
                }

                foreach (string file in Directory.GetFiles(folder, "*.cs", SearchOption.AllDirectories))
                {
                    if (Path.GetFileName(file) == "Week13Checks.cs")
                    {
                        continue;
                    }

                    string content = File.ReadAllText(file);
                    foreach (string pattern in patterns)
                    {
                        if (content.IndexOf(pattern, StringComparison.OrdinalIgnoreCase) >= 0)
                        {
                            matches++;
                            Line($"NOTE  L14 {pattern} found in {Path.GetFileName(file)}");
                        }
                    }
                }
            }

            Check("L14", matches == 0, $"networkingOrServiceReferences={matches}");
        }

        private static void CheckL15()
        {
            Line("L15  documented limitation (not asserted): the signature proves the file was written by this install; the 16-byte salt lives on the same device as the file it signs, so a determined player can still edit the save. Nothing is encrypted, and the name and run history never leave the phone.");
            passed++;
        }

        private static void Check(string id, bool ok, string detail)
        {
            if (ok)
            {
                passed++;
                Line($"PASS  {id}  {detail}");
            }
            else
            {
                failed++;
                Line($"FAIL  {id}  {detail}");
                Debug.LogError($"[Week13] {id} failed: {detail}");
            }
        }

        private static void Line(string text)
        {
            log.AppendLine(Anonymise(text));
        }

        private static string Anonymise(string text)
        {
            string home = Environment.GetFolderPath(Environment.SpecialFolder.UserProfile);

            if (string.IsNullOrEmpty(home))
            {
                return text;
            }

            return text.Replace(home, "%USERPROFILE%").Replace(home.Replace('\\', '/'), "%USERPROFILE%");
        }

        private static void CleanScratch(string scratch)
        {
            try
            {
                if (Directory.Exists(scratch))
                {
                    Directory.Delete(scratch, true);
                }

                Directory.CreateDirectory(scratch);
            }
            catch (Exception e)
            {
                Line($"NOTE  scratch cleanup: {e.Message}");
            }
        }

        private static string WriteLog()
        {
            try
            {
                string folder = Path.GetFullPath(Path.Combine(Application.dataPath, "..", EvidenceFolder));
                Directory.CreateDirectory(folder);
                string path = Path.Combine(folder, LogName);
                File.WriteAllText(path, log.ToString(), new UTF8Encoding(false));
                return path;
            }
            catch (Exception e)
            {
                Debug.LogError($"[Week13] could not write the log: {e.Message}");
                return "(log not written)";
            }
        }
    }
}
