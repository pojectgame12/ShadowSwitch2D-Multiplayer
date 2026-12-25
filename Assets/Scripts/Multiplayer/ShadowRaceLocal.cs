using UnityEngine;
using UnityEngine.SceneManagement;

/// <summary>Local race lane. The original single-player scenes never enter this mode.</summary>
public static class ShadowRaceLocal
{
    public const string SceneName = "ShadowRace";
    public const int Capacity = 2;
    public const int CodeLength = 6;
    public const string RoomPrefix = "shadow-race-v1-";
    public const string PeerResource = "ShadowRace/RacePeer";
    public const float CountdownSeconds = 4f;

    public enum Outcome { Waiting, Running, Finished, Failed, Cancelled }

    public static Outcome State { get; private set; }
    public static bool Active => SceneManager.GetActiveScene().name == SceneName;
    public static bool Blocked => Active && State != Outcome.Running;

    public static void Reset()
    {
        State = Outcome.Waiting;
        MobileInputState.Clear();
    }

    public static void Begin()
    {
        if (!Active || State != Outcome.Waiting) return;
        GameSession.Instance.BeginLevel();
        State = Outcome.Running;
    }

    public static void Complete(bool success)
    {
        if (State == Outcome.Running)
            State = success ? Outcome.Finished : Outcome.Failed;
        MobileInputState.Clear();
    }

    public static void Cancel()
    {
        State = Outcome.Cancelled;
        MobileInputState.Clear();
    }

    public static string NormalizeCode(string code)
    {
        return (code ?? string.Empty).Trim().ToUpperInvariant();
    }

    public static bool ValidCode(string code)
    {
        if (string.IsNullOrEmpty(code) || code.Length != CodeLength) return false;
        foreach (char character in code)
            if (!((character >= 'A' && character <= 'Z') || (character >= '0' && character <= '9')))
                return false;
        return true;
    }

    public enum Decision { Pending, CoordinatorWins, OpponentWins, Draw }

    // Coordinator applies this rule once; both clients display the replicated decision.
    public static Decision Resolve(Outcome coordinator, Outcome opponent)
    {
        if (coordinator == Outcome.Finished && opponent == Outcome.Finished) return Decision.Draw;
        if (coordinator == Outcome.Finished) return Decision.CoordinatorWins;
        if (opponent == Outcome.Finished) return Decision.OpponentWins;
        if (coordinator == Outcome.Failed && opponent == Outcome.Failed) return Decision.Draw;
        return Decision.Pending;
    }
}
