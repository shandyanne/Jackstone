using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Security.Cryptography;
using System.Text;
using UnityEngine;

namespace Jackstone
{
    [Serializable]
    public class RunRecord
    {
        public int score;
        public int rounds;
        public int millis;
        public int misses;
        public string whenUtc;

        public float Seconds { get { return millis / 1000f; } }
    }

    [Serializable]
    public class ProfilePayload
    {
        public int schema;
        public string playerName;
        public int runs;
        public int clears;
        public int bestScore;
        public int totalMisses;
        public string lastPlayedUtc;
        public List<RunRecord> topRuns = new List<RunRecord>();
    }

    [Serializable]
    public class ProfileEnvelope
    {
        public int schema;
        public string sig;
        public ProfilePayload payload;
    }

    public static class PlayerProfile
    {
        public const int SchemaVersion = 1;
        public const int MaxNameLength = 16;
        public const int MaxTopRuns = 5;
        public const string DefaultName = "PLAYER";
        public const string SaltKey = "Jacks.ProfileSalt";

        private const string FolderName = "Jacks";
        private const string FileName = "profile.json";

        private static string dataDirectoryOverride;
        private static readonly List<RunRecord> topRuns = new List<RunRecord>();

        public static string PlayerName { get; private set; } = DefaultName;
        public static int Runs { get; private set; }
        public static int Clears { get; private set; }
        public static int BestScore { get; private set; }
        public static int TotalMisses { get; private set; }
        public static string LastPlayedUtc { get; private set; } = string.Empty;
        public static string LastError { get; private set; } = string.Empty;
        public static bool IsLoaded { get; private set; }
        public static IReadOnlyList<RunRecord> BestRuns { get { return topRuns; } }

        public static string DataDirectory
        {
            get
            {
                return string.IsNullOrEmpty(dataDirectoryOverride)
                    ? Path.Combine(Application.persistentDataPath, FolderName)
                    : dataDirectoryOverride;
            }
        }

        public static string SavePath { get { return Path.Combine(DataDirectory, FileName); } }
        public static bool HasSaveFile { get { return File.Exists(SavePath); } }

        public static bool Load()
        {
            ResetInMemory();
            IsLoaded = true;

            if (!File.Exists(SavePath))
            {
                int legacy = PlayerPrefs.GetInt(GameManager.BestScoreKey, 0);
                if (legacy > 0)
                {
                    BestScore = legacy;
                    bool saved = Save();
                    Debug.Log($"[Jacks] Profile: migrated v0.2 best score {legacy} saved={saved}");
                }
                else
                {
                    Debug.Log("[Jacks] Profile: no save file, defaults");
                }

                return true;
            }

            string text;
            try
            {
                text = File.ReadAllText(SavePath, Encoding.UTF8);
            }
            catch (Exception e)
            {
                LastError = $"could not read {SavePath}: {e.Message}";
                Debug.LogWarning($"[Jacks] Profile load failed: {LastError}");
                return false;
            }

            ProfilePayload payload;
            string error;
            if (!TryParse(text, out payload, out error))
            {
                Quarantine(error);
                return false;
            }

            Apply(payload);
            Debug.Log($"[Jacks] Profile loaded name={PlayerName} runs={Runs} clears={Clears} best={BestScore} board={topRuns.Count}");
            return true;
        }

        public static bool Save()
        {
            try
            {
                Directory.CreateDirectory(DataDirectory);
                ProfilePayload payload = ToPayload();
                ProfileEnvelope envelope = new ProfileEnvelope
                {
                    schema = SchemaVersion,
                    sig = ComputeSignature(JsonUtility.ToJson(payload)),
                    payload = payload
                };
                File.WriteAllText(SavePath, JsonUtility.ToJson(envelope, true), new UTF8Encoding(false));
                LastError = string.Empty;
                return true;
            }
            catch (Exception e)
            {
                LastError = $"could not write {SavePath}: {e.Message}";
                Debug.LogError($"[Jacks] Profile save failed: {LastError}");
                return false;
            }
        }

        public static bool SetName(string raw)
        {
            string clean = SanitizeName(raw);
            if (clean == PlayerName)
            {
                Debug.Log($"[Jacks] Profile name unchanged: {clean}");
                return true;
            }

            PlayerName = clean;
            bool saved = Save();
            Debug.Log($"[Jacks] Profile name set to '{PlayerName}' saved={saved}");
            return saved;
        }

        public static bool SetBestScore(int score)
        {
            int clamped = Mathf.Max(0, score);
            if (clamped <= BestScore)
            {
                return true;
            }

            BestScore = clamped;
            return Save();
        }

        public static bool RecordRun(bool cleared, int score, int rounds, float seconds, int misses)
        {
            Runs++;
            if (cleared)
            {
                Clears++;
            }

            BestScore = Mathf.Max(BestScore, Mathf.Max(0, score));
            TotalMisses += Mathf.Max(0, misses);
            LastPlayedUtc = DateTime.UtcNow.ToString("yyyy-MM-ddTHH:mm:ssZ", CultureInfo.InvariantCulture);

            topRuns.Add(new RunRecord
            {
                score = Mathf.Max(0, score),
                rounds = Mathf.Clamp(rounds, 0, 10),
                millis = Mathf.Clamp(Mathf.RoundToInt(seconds * 1000f), 0, 600000),
                misses = Mathf.Max(0, misses),
                whenUtc = LastPlayedUtc
            });

            SortTop();
            TrimTop();
            bool saved = Save();
            Debug.Log($"[Jacks] Profile run recorded cleared={cleared} score={score} runs={Runs} clears={Clears} best={BestScore} board={topRuns.Count} saved={saved}");
            return saved;
        }

        public static bool ResetProfile()
        {
            bool ok = true;
            try
            {
                if (File.Exists(SavePath))
                {
                    File.Delete(SavePath);
                }

                string bad = SavePath + ".bad";
                if (File.Exists(bad))
                {
                    File.Delete(bad);
                }
            }
            catch (Exception e)
            {
                ok = false;
                LastError = $"could not delete {SavePath}: {e.Message}";
                Debug.LogError($"[Jacks] Profile reset failed: {LastError}");
            }

            ResetInMemory();
            if (ok)
            {
                LastError = string.Empty;
            }

            Debug.Log($"[Jacks] Profile reset ok={ok} file={HasSaveFile}");
            return ok;
        }

        public static bool TryParse(string text, out ProfilePayload payload, out string error)
        {
            payload = null;
            error = null;

            if (string.IsNullOrWhiteSpace(text))
            {
                error = "the file is empty";
                return false;
            }

            ProfileEnvelope envelope;
            try
            {
                envelope = JsonUtility.FromJson<ProfileEnvelope>(text);
            }
            catch (Exception e)
            {
                error = $"the file is not valid JSON ({e.Message})";
                return false;
            }

            if (envelope == null || envelope.payload == null)
            {
                error = "the file has no profile payload";
                return false;
            }

            if (envelope.schema > SchemaVersion)
            {
                error = $"the save uses schema {envelope.schema}, newer than this build's {SchemaVersion}";
                return false;
            }

            string expected = ComputeSignature(JsonUtility.ToJson(envelope.payload));
            if (!string.Equals(envelope.sig, expected, StringComparison.Ordinal))
            {
                error = "the signature does not match the contents (the file was edited by hand)";
                return false;
            }

            payload = envelope.payload;
            return true;
        }

        public static string SanitizeName(string raw)
        {
            if (string.IsNullOrEmpty(raw))
            {
                return DefaultName;
            }

            StringBuilder builder = new StringBuilder(raw.Length);
            bool lastWasSpace = false;
            foreach (char c in raw)
            {
                if (char.IsControl(c))
                {
                    continue;
                }

                if (char.IsWhiteSpace(c))
                {
                    if (lastWasSpace)
                    {
                        continue;
                    }

                    builder.Append(' ');
                    lastWasSpace = true;
                    continue;
                }

                builder.Append(c);
                lastWasSpace = false;
            }

            string clean = builder.ToString().Trim();
            if (clean.Length > MaxNameLength)
            {
                clean = clean.Substring(0, MaxNameLength).TrimEnd();
            }

            return clean.Length == 0 ? DefaultName : clean;
        }

        public static string DeviceSalt()
        {
            string salt = PlayerPrefs.GetString(SaltKey, string.Empty);
            if (!string.IsNullOrEmpty(salt))
            {
                return salt;
            }

            byte[] bytes = new byte[16];
            using (RandomNumberGenerator rng = RandomNumberGenerator.Create())
            {
                rng.GetBytes(bytes);
            }

            salt = Convert.ToBase64String(bytes);
            PlayerPrefs.SetString(SaltKey, salt);
            PlayerPrefs.Save();
            Debug.Log("[Jacks] Profile salt generated for this device");
            return salt;
        }

        public static string ComputeSignature(string payloadJson)
        {
            string material = payloadJson + "|" + DeviceSalt();
            using (SHA256 sha = SHA256.Create())
            {
                byte[] hash = sha.ComputeHash(Encoding.UTF8.GetBytes(material));
                StringBuilder builder = new StringBuilder(hash.Length * 2);
                foreach (byte b in hash)
                {
                    builder.Append(b.ToString("x2", CultureInfo.InvariantCulture));
                }

                return builder.ToString();
            }
        }

        public static string BoardLine(int index, RunRecord run)
        {
            if (run == null)
            {
                return string.Empty;
            }

            return $"{index}. {run.score}  -  {run.Seconds:0.0} s";
        }

        public static void SetDataDirectory(string path)
        {
            dataDirectoryOverride = string.IsNullOrEmpty(path) ? null : path;
        }

        public static void WriteRawForTests(string text)
        {
            Directory.CreateDirectory(DataDirectory);
            File.WriteAllText(SavePath, text, new UTF8Encoding(false));
        }

        public static bool WritePayloadForTests(ProfilePayload payload)
        {
            try
            {
                Directory.CreateDirectory(DataDirectory);
                ProfileEnvelope envelope = new ProfileEnvelope
                {
                    schema = SchemaVersion,
                    sig = ComputeSignature(JsonUtility.ToJson(payload)),
                    payload = payload
                };
                File.WriteAllText(SavePath, JsonUtility.ToJson(envelope, true), new UTF8Encoding(false));
                return true;
            }
            catch (Exception e)
            {
                LastError = $"could not write {SavePath}: {e.Message}";
                return false;
            }
        }

        private static ProfilePayload ToPayload()
        {
            return new ProfilePayload
            {
                schema = SchemaVersion,
                playerName = PlayerName,
                runs = Runs,
                clears = Clears,
                bestScore = BestScore,
                totalMisses = TotalMisses,
                lastPlayedUtc = LastPlayedUtc,
                topRuns = new List<RunRecord>(topRuns)
            };
        }

        private static void Apply(ProfilePayload payload)
        {
            PlayerName = SanitizeName(payload.playerName);
            Runs = Mathf.Max(0, payload.runs);
            Clears = Mathf.Clamp(payload.clears, 0, Runs);
            BestScore = Mathf.Max(0, payload.bestScore);
            TotalMisses = Mathf.Max(0, payload.totalMisses);
            LastPlayedUtc = payload.lastPlayedUtc ?? string.Empty;

            topRuns.Clear();
            if (payload.topRuns != null)
            {
                foreach (RunRecord run in payload.topRuns)
                {
                    if (run == null)
                    {
                        continue;
                    }

                    topRuns.Add(new RunRecord
                    {
                        score = Mathf.Max(0, run.score),
                        rounds = Mathf.Clamp(run.rounds, 0, 10),
                        millis = Mathf.Clamp(run.millis, 0, 600000),
                        misses = Mathf.Max(0, run.misses),
                        whenUtc = run.whenUtc ?? string.Empty
                    });
                }
            }

            SortTop();
            TrimTop();
        }

        private static void SortTop()
        {
            topRuns.Sort((a, b) =>
            {
                if (a.score != b.score)
                {
                    return b.score.CompareTo(a.score);
                }

                return a.millis.CompareTo(b.millis);
            });
        }

        private static void TrimTop()
        {
            if (topRuns.Count > MaxTopRuns)
            {
                topRuns.RemoveRange(MaxTopRuns, topRuns.Count - MaxTopRuns);
            }
        }

        private static void ResetInMemory()
        {
            PlayerName = DefaultName;
            Runs = 0;
            Clears = 0;
            BestScore = 0;
            TotalMisses = 0;
            LastPlayedUtc = string.Empty;
            topRuns.Clear();
        }

        private static void Quarantine(string reason)
        {
            LastError = reason;
            try
            {
                string bad = SavePath + ".bad";
                if (File.Exists(bad))
                {
                    File.Delete(bad);
                }

                File.Move(SavePath, bad);
                LastError = $"{reason} - the file was moved to {Path.GetFileName(bad)}";
            }
            catch (Exception e)
            {
                LastError = $"{reason} - the file could not be quarantined: {e.Message}";
            }

            Debug.LogWarning($"[Jacks] Profile refused: {LastError}");
        }
    }
}
