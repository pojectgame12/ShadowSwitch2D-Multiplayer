/// <summary>Shared touch input; one-shot actions are consumed exactly once.</summary>
public static class MobileInputState
{
    public static bool left, right, rotateLeft, rotateRight, forward, backward;
    private static bool jumpRequested, lampRequested, pushRequested;

    public static void RequestJump() { jumpRequested = true; }
    public static void RequestLamp() { lampRequested = true; }
    public static void RequestPush() { pushRequested = true; }
    public static bool ConsumeJump() { bool v = jumpRequested; jumpRequested = false; return v; }
    public static bool ConsumeLamp() { bool v = lampRequested; lampRequested = false; return v; }
    public static bool ConsumePush() { bool v = pushRequested; pushRequested = false; return v; }

    public static void Clear()
    {
        left = right = rotateLeft = rotateRight = forward = backward = false;
        jumpRequested = lampRequested = pushRequested = false;
    }
}
