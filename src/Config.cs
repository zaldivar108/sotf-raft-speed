using System;
using RedLoader;

namespace RaftSpeed;

public static class Config
{
    private const float DefaultMultiplier = 2f;

    public static ConfigCategory Category { get; private set; } = null!;
    public static ConfigEntry<bool> Enabled { get; private set; } = null!;
    public static ConfigEntry<float> Multiplier { get; private set; } = null!;

    public static void Init(Action onChanged)
    {
        Category = ConfigSystem.CreateFileCategory("RaftSpeed", "Raft Speed", "RaftSpeed.cfg");
        Enabled = Category.CreateEntry("enabled", true, "Enabled", "Off: rafts and houseboats use the game's own speed.");
        Multiplier = Category.CreateEntry("speed_multiplier", DefaultMultiplier, "Speed multiplier",
            "How much faster rafts and houseboats sail. 1 is the game's own speed. Only works in single player or when you host.");
        Multiplier.SetRange(SpeedLogic.MinMultiplier, SpeedLogic.MaxMultiplier);

        Enabled.OnValueChanged.Subscribe((_, _) => onChanged());
        Multiplier.OnValueChanged.Subscribe((_, _) => onChanged());
    }
}
