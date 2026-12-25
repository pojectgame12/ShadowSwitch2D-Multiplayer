#if SHADOW_FUSION
using Fusion;
using UnityEngine;

/// <summary>One state-authoritative race avatar per peer; the remote avatar is a non-colliding ghost.</summary>
public sealed class ShadowRacePeer : NetworkBehaviour
{
    public enum MatchPhase { Waiting, Countdown, Running, Resolved }

    private const float GhostAlpha = 0.72f;
    private const float GhostFollow = 20f;
    private const int GhostSortingOffset = 1;

    [Networked] public Vector2 Position { get; set; }
    [Networked] public NetworkBool FacingLeft { get; set; }
    [Networked] public NetworkBool Ready { get; set; }
    [Networked] public NetworkBool Coordinator { get; set; }
    [Networked] public int Crystals { get; set; }
    [Networked] public float Energy { get; set; }
    [Networked] public int LocalResult { get; set; }
    [Networked] public int Phase { get; set; }
    [Networked] public TickTimer StartClock { get; set; }
    [Networked] public int Result { get; set; }

    private SpriteRenderer ghost;
    private bool ghostPlaced;

    public override void Spawned()
    {
        ShadowRaceScreen screen = ShadowRaceScreen.Instance;
        if (screen == null) return;
        screen.Register(this);
        if (Object.HasStateAuthority)
        {
            Coordinator = Runner.IsSharedModeMasterClient;
            Phase = (int)MatchPhase.Waiting;
            Result = (int)ShadowRaceLocal.Decision.Pending;
            LocalResult = (int)ShadowRaceLocal.Outcome.Waiting;
        }
        else
        {
            ghost = gameObject.AddComponent<SpriteRenderer>();
            ghost.color = new Color(1f, 0.35f, 0.85f, GhostAlpha);
            ghost.enabled = false;
        }
    }

    public override void FixedUpdateNetwork()
    {
        if (!Object.HasStateAuthority) return;
        ShadowRaceScreen screen = ShadowRaceScreen.Instance;
        if (screen == null || screen.LocalPlayer == null) return;

        PlayerController player = screen.LocalPlayer;
        Position = player.transform.position;
        SpriteRenderer sprite = player.GetComponent<SpriteRenderer>();
        FacingLeft = sprite != null && sprite.flipX;
        Ready = true;
        LocalResult = (int)ShadowRaceLocal.State;
        Crystals = ShadowRaceLocal.State == ShadowRaceLocal.Outcome.Waiting ? 0 : GameSession.Instance.crystalsCollected;
        Energy = LampController.Instance == null ? 0f : LampController.Instance.Energy;

        if (!Coordinator || !Runner.IsSharedModeMasterClient) return;
        ShadowRacePeer opponent = screen.Opponent(this);
        if (opponent == null || !opponent.Ready || screen.PlayerCount != ShadowRaceLocal.Capacity) return;

        switch ((MatchPhase)Phase)
        {
            case MatchPhase.Waiting:
                // Lock the room to new peers before both start on the shared countdown.
                Runner.SessionInfo.IsOpen = false;
                StartClock = TickTimer.CreateFromSeconds(Runner, ShadowRaceLocal.CountdownSeconds);
                Phase = (int)MatchPhase.Countdown;
                break;
            case MatchPhase.Countdown:
                if (StartClock.Expired(Runner)) Phase = (int)MatchPhase.Running;
                break;
            case MatchPhase.Running:
                ShadowRaceLocal.Decision decision = ShadowRaceLocal.Resolve(
                    (ShadowRaceLocal.Outcome)LocalResult, (ShadowRaceLocal.Outcome)opponent.LocalResult);
                if (decision != ShadowRaceLocal.Decision.Pending)
                {
                    Result = (int)decision;
                    Phase = (int)MatchPhase.Resolved;
                }
                break;
        }
    }

    public override void Render()
    {
        if (ghost == null) return;
        ShadowRaceScreen screen = ShadowRaceScreen.Instance;
        if (screen == null || screen.LocalPlayer == null || !Ready)
        {
            ghost.enabled = false;
            return;
        }
        SpriteRenderer model = screen.LocalPlayer.GetComponent<SpriteRenderer>();
        if (model == null || model.sprite == null) return;
        ghost.sprite = model.sprite;
        ghost.sortingLayerID = model.sortingLayerID;
        ghost.sortingOrder = model.sortingOrder + GhostSortingOffset;
        ghost.flipX = FacingLeft;
        transform.localScale = model.transform.lossyScale;
        Vector3 target = new Vector3(Position.x, Position.y, model.transform.position.z);
        transform.position = ghostPlaced
            ? Vector3.Lerp(transform.position, target, Mathf.Clamp01(Time.unscaledDeltaTime * GhostFollow))
            : target;
        ghostPlaced = true;
        ghost.enabled = true;
    }

    public override void Despawned(NetworkRunner runner, bool hasState)
    {
        if (ShadowRaceScreen.Instance != null) ShadowRaceScreen.Instance.Unregister(this);
    }
}
#endif
