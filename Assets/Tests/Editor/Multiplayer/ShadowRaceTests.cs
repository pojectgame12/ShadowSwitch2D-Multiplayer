using System;
using System.Reflection;
using NUnit.Framework;

public sealed class ShadowRaceTests
{
    private static readonly Type Race = Type.GetType("ShadowRaceLocal, Assembly-CSharp", true);
    private static readonly Type Outcome = Race.GetNestedType("Outcome");

    [TestCase(" abc123 ", "ABC123")]
    [TestCase("a1b2c3", "A1B2C3")]
    [TestCase(null, "")]
    public void RoomCodeNormalization(string value, string expected)
    {
        Assert.That(Race.GetMethod("NormalizeCode").Invoke(null, new object[] { value }), Is.EqualTo(expected));
    }

    [TestCase("ABC123", true)]
    [TestCase("ABC12", false)]
    [TestCase("ABC1234", false)]
    [TestCase("ABC-12", false)]
    [TestCase("", false)]
    [TestCase(null, false)]
    public void RoomCodeValidation(string value, bool expected)
    {
        Assert.That(Race.GetMethod("ValidCode").Invoke(null, new object[] { value }), Is.EqualTo(expected));
    }

    [TestCase("Running", "Running", "Pending")]
    [TestCase("Finished", "Running", "CoordinatorWins")]
    [TestCase("Running", "Finished", "OpponentWins")]
    [TestCase("Failed", "Running", "Pending")]
    [TestCase("Running", "Failed", "Pending")]
    [TestCase("Failed", "Finished", "OpponentWins")]
    [TestCase("Finished", "Failed", "CoordinatorWins")]
    [TestCase("Finished", "Finished", "Draw")]
    [TestCase("Failed", "Failed", "Draw")]
    public void CoordinatorDecision(string local, string rival, string expected)
    {
        MethodInfo resolve = Race.GetMethod("Resolve");
        object actual = resolve.Invoke(null, new[] { Enum.Parse(Outcome, local), Enum.Parse(Outcome, rival) });
        Assert.That(actual.ToString(), Is.EqualTo(expected));
    }
}
