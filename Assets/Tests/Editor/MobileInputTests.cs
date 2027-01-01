using System;
using System.Reflection;
using NUnit.Framework;

public sealed class MobileInputTests
{
    private static readonly Type InputState = Type.GetType("MobileInputState, Assembly-CSharp", true);
    private static object Call(string method) { return InputState.GetMethod(method).Invoke(null, null); }

    [SetUp]
    public void Reset() { Call("Clear"); }

    [TestCase("Jump")]
    [TestCase("Lamp")]
    [TestCase("Push")]
    public void OneShotActionsAreConsumedOnce(string action)
    {
        Assert.That(Call("Consume" + action), Is.False);
        Call("Request" + action);
        Assert.That(Call("Consume" + action), Is.True);
        Assert.That(Call("Consume" + action), Is.False);
    }

    [Test]
    public void ClearResetsAllDirectionsAndRequests()
    {
        string[] fields = { "left", "right", "rotateLeft", "rotateRight", "forward", "backward" };
        foreach (string name in fields) InputState.GetField(name).SetValue(null, true);
        Call("RequestJump"); Call("RequestLamp"); Call("RequestPush");
        Call("Clear");
        foreach (string name in fields) Assert.That(InputState.GetField(name).GetValue(null), Is.False);
        Assert.That(Call("ConsumeJump"), Is.False);
        Assert.That(Call("ConsumeLamp"), Is.False);
        Assert.That(Call("ConsumePush"), Is.False);
    }
}
