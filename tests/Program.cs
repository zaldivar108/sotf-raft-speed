using System;
using RaftSpeed;

int failed = 0;
void Check<T>(string name, T expected, T actual)
{
    bool ok = Equals(expected, actual);
    if (!ok) failed++;
    Console.WriteLine($"{(ok ? "ok  " : "FAIL")} {name}{(ok ? "" : $": expected {expected}, got {actual}")}");
}

var original = new RaftValues(ForwardForce: 100f, MaxSpeed: 4f);

Check("2x doubles force and speed cap", new RaftValues(200f, 8f), SpeedLogic.Scale(original, true, 2f));
Check("1x is the game's own speed", original, SpeedLogic.Scale(original, true, 1f));
Check("disabled restores the original", original, SpeedLogic.Scale(original, false, 3f));
Check("the original is not changed", new RaftValues(100f, 4f), original);
Check("hand-edited huge value is capped", SpeedLogic.MaxMultiplier, SpeedLogic.EffectiveMultiplier(true, 500f));
Check("hand-edited low value is raised to 1x", 1f, SpeedLogic.EffectiveMultiplier(true, 0f));
Check("negative value is raised to 1x", 1f, SpeedLogic.EffectiveMultiplier(true, -2f));
Check("NaN falls back to 1x", 1f, SpeedLogic.EffectiveMultiplier(true, float.NaN));

Console.WriteLine(failed == 0 ? "ALL PASSED" : $"{failed} FAILED");
return failed == 0 ? 0 : 1;
