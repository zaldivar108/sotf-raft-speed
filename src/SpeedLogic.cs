using System;

namespace RaftSpeed;

/// <summary>The two raft settings that decide forward speed.</summary>
public readonly record struct RaftValues(float ForwardForce, float MaxSpeed);

/// <summary>The maths, kept free of game types so it can be tested outside the game.</summary>
public static class SpeedLogic
{
    public const float MinMultiplier = 1f;
    public const float MaxMultiplier = 5f;

    /// <summary>The multiplier to use, safe against hand-edited config values.</summary>
    public static float EffectiveMultiplier(bool enabled, float multiplier) =>
        !enabled || float.IsNaN(multiplier) ? 1f : Math.Clamp(multiplier, MinMultiplier, MaxMultiplier);

    /// <summary>
    /// Raft drag is linear, so N times the force gives N times the speed as long as the cap moves with it.
    /// </summary>
    public static RaftValues Scale(RaftValues original, bool enabled, float multiplier)
    {
        float factor = EffectiveMultiplier(enabled, multiplier);
        return new RaftValues(original.ForwardForce * factor, original.MaxSpeed * factor);
    }
}
