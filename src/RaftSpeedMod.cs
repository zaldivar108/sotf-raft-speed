using System;
using System.Collections.Generic;
using HarmonyLib;
using RedLoader;
using Sons.Gameplay;
using SonsSdk;
using SUI;

namespace RaftSpeed;

/// <summary>
/// Scales the forward force and speed cap that the game reads from each raft type's RaftControllerDefinition.
/// Only the host simulates rafts, so this does nothing for a player who joined someone else's game.
/// Changes live in memory only, never in the save. Undo: delete RaftSpeed.dll and the RaftSpeed folder from Mods.
/// </summary>
public class RaftSpeedMod : SonsMod
{
    private sealed record TrackedRaft(RaftControllerDefinition Definition, RaftValues Original);

    // Raft types share one definition per type, so remember the game's values once and always scale from those.
    private static readonly Dictionary<int, TrackedRaft> Tracked = new();

    protected override void OnInitializeMod()
    {
        Config.Init(ApplyToAll);
        HarmonyInstance.Patch(
            AccessTools.Method(typeof(RaftController), nameof(RaftController.Awake)),
            postfix: new HarmonyMethod(AccessTools.Method(typeof(RaftSpeedMod), nameof(AfterRaftAwake))));
    }

    protected override void OnSdkInitialized() => SettingsRegistry.CreateSettings(this, null, typeof(Config));

    private static void AfterRaftAwake(RaftController __instance)
    {
        try
        {
            RaftControllerDefinition? definition = __instance._definition;
            if (definition == null)
            {
                RLog.Warning($"[RaftSpeed] {__instance.name} has no raft definition. Its speed is unchanged.");
                return;
            }

            Apply(Track(definition));
        }
        catch (Exception ex)
        {
            RLog.Error($"[RaftSpeed] Could not change the speed of a raft: {ex}");
        }
    }

    private static TrackedRaft Track(RaftControllerDefinition definition)
    {
        int id = definition.GetInstanceID();
        if (Tracked.TryGetValue(id, out TrackedRaft? known) && known.Definition != null)
        {
            return known;
        }

        var added = new TrackedRaft(definition, new RaftValues(definition.ForwardForce, definition.VelocityClampXZ));
        Tracked[id] = added;
        RLog.Msg($"[RaftSpeed] Found {definition.name}: force {added.Original.ForwardForce}, max speed {added.Original.MaxSpeed}, "
            + $"multiplier {SpeedLogic.EffectiveMultiplier(Config.Enabled.Value, Config.Multiplier.Value)}.");
        return added;
    }

    private static void Apply(TrackedRaft raft)
    {
        RaftValues scaled = SpeedLogic.Scale(raft.Original, Config.Enabled.Value, Config.Multiplier.Value);
        raft.Definition._ForwardForce_k__BackingField = scaled.ForwardForce;
        raft.Definition._VelocityClampXZ_k__BackingField = scaled.MaxSpeed;
    }

    /// <summary>Runs when a setting changes, so the slider works without a restart.</summary>
    private static void ApplyToAll()
    {
        try
        {
            foreach (TrackedRaft raft in Tracked.Values)
            {
                if (raft.Definition != null)
                {
                    Apply(raft);
                }
            }
        }
        catch (Exception ex)
        {
            RLog.Error($"[RaftSpeed] Could not apply the new speed: {ex}");
        }
    }
}
