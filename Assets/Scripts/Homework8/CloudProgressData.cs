using System;
using System.Collections.Generic;

namespace ShadowHomework8
{
    [Serializable]
    public sealed class CloudAttempt
    {
        public string id;
        public string finishedUtc;
        public int missionIndex;
        public string mission;
        public string profile;
        public string build;
        public string outcome;
        public float seconds;
        public int crystals;
        public int required;
        public int recoveries;
        public int bridgeActivations;
        public float minimumEnergy = -1f;
        public float finalEnergy = -1f;
        public int seed = -1;
    }

    [Serializable]
    public sealed class CloudProgressData
    {
        public const int MissionCount = 4;
        public const int FormatVersion = 1;
        public const int HistoryLimit = 200;
        public const string Win = "won";
        public const string Loss = "lost";
        public const string Abandoned = "abandoned";

        public int schema = FormatVersion;
        public bool[] completed = new bool[MissionCount];
        public float[] bestSeconds = { -1f, -1f, -1f, -1f };
        public int totalAttempts;
        public List<CloudAttempt> attempts = new List<CloudAttempt>();

        public bool IsValid()
        {
            return schema == FormatVersion && completed != null &&
                completed.Length == MissionCount && bestSeconds != null &&
                bestSeconds.Length == MissionCount && attempts != null &&
                totalAttempts >= attempts.Count;
        }

        public int NextMission()
        {
            for (int i = 0; i < MissionCount; i++)
            {
                if (!completed[i])
                {
                    return i;
                }
            }

            return MissionCount - 1;
        }

        public void Add(CloudAttempt attempt)
        {
            if (attempt == null || attempt.missionIndex < 0 || attempt.missionIndex >= MissionCount)
            {
                return;
            }

            if (attempts.Exists(item => item.id == attempt.id))
            {
                return;
            }

            totalAttempts++;
            attempts.Add(attempt);
            if (attempt.outcome == Win)
            {
                int i = attempt.missionIndex;
                completed[i] = true;
                if (bestSeconds[i] < 0f || attempt.seconds < bestSeconds[i])
                {
                    bestSeconds[i] = attempt.seconds;
                }
            }

            if (attempts.Count > HistoryLimit)
            {
                attempts.RemoveAt(0);
            }
        }
    }
}
