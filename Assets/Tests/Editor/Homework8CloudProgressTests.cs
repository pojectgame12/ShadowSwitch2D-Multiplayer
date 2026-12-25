using System;
using System.Reflection;
using NUnit.Framework;

public sealed class Homework8CloudProgressTests
{
    private const string AssemblyName = "Assembly-CSharp";
    private const BindingFlags PublicInstance = BindingFlags.Public | BindingFlags.Instance;

    private static Type Find(string name)
    {
        return Type.GetType("ShadowHomework8." + name + ", " + AssemblyName, true);
    }

    private static object Run(string id, int index, string outcome, float time)
    {
        Type type = Find("CloudAttempt");
        object item = Activator.CreateInstance(type);
        type.GetField("id").SetValue(item, id);
        type.GetField("missionIndex").SetValue(item, index);
        type.GetField("outcome").SetValue(item, outcome);
        type.GetField("seconds").SetValue(item, time);
        return item;
    }

    [Test]
    public void WinUnlocksNextMissionAndBestTimeNeverGetsWorse()
    {
        Type type = Find("CloudProgressData");
        object progress = Activator.CreateInstance(type);
        MethodInfo add = type.GetMethod("Add", PublicInstance);
        MethodInfo next = type.GetMethod("NextMission", PublicInstance);
        Assert.That(next.Invoke(progress, null), Is.EqualTo(0));
        add.Invoke(progress, new[] { Run("loss", 0, "lost", 1f) });
        Assert.That(next.Invoke(progress, null), Is.EqualTo(0));
        add.Invoke(progress, new[] { Run("win", 0, "won", 10f) });
        Assert.That(next.Invoke(progress, null), Is.EqualTo(1));
        add.Invoke(progress, new[] { Run("slow", 0, "won", 15f) });
        var times = (float[])type.GetField("bestSeconds").GetValue(progress);
        Assert.That(times[0], Is.EqualTo(10f));
        add.Invoke(progress, new[] { Run("fast", 0, "won", 8f) });
        Assert.That(times[0], Is.EqualTo(8f));
        add.Invoke(progress, new[] { Run("fast", 0, "won", 8f) });
        Assert.That(type.GetField("totalAttempts").GetValue(progress), Is.EqualTo(4));
    }
}
