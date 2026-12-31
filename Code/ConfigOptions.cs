using System;
using System.Collections.Generic;
using System.Text;
using BepInEx.Configuration;
using MiscFixes.Modules;
namespace ConfigurableLunarRuin;


public static class ConfigOptions
{
    private const string _configSectionName = "Lunar Ruin Damage Nerf";


    public static ConfigEntry<float> DamageIncreasePerLunarRuin;
    public static ConfigEntry<bool> EnableDiminishingDamage;
    public static ConfigEntry<float> LunarRuinDamageCap;
    public static ConfigEntry<bool> EnableLoggingDamageIncrease;
    private static void OnConfigOptionChanged(object sender, EventArgs e)
    {
        Main.UpdateLunarRuinDescription();
    }


    internal static void BindConfigOptions(ConfigFile config)
    {
        DamageIncreasePerLunarRuin = config.BindOptionSlider(
            _configSectionName,
            "Damage increase per lunar ruin stack",
            "The increase to incoming damage for each stack of lunar ruin. Value is a percentage, so 5 means lunar ruin will increase all incoming damage by 5%. Vanilla's value is 10.",
             10f
        );
        EnableDiminishingDamage = config.BindOption(
            _configSectionName,
            "Enable diminishing/hyperbolic scaling for lunar ruin`s damage increase.",
            "If enabled, will make the damage increase for each stack of lunar ruin smaller and smaller as it approaches the damage cap, so the damage cap needs to be set to something other than -1 or the numbers will be messed up. Vanilla does not use this.\nOld default: true",
            false
        );
        LunarRuinDamageCap = config.BindOptionSteppedSlider(
            _configSectionName,
            "Lunar ruin damage cap",
            "The maximum damage increase that stacking lunar ruin can reach. Vanilla does not have a maximum damage increase. Set to -1 for no maximum damage boost.\nOld default: 145",
            -1,
            1,
            -1, 1000
        );
        EnableLoggingDamageIncrease = config.BindOption(
            _configSectionName,
            "Enable logging the new damage increase from lunar ruin.",
            "If you're re-configuring the mod and want to know how much of a damage increase lunar ruin is giving, enable this option.",
            false
        );

        DamageIncreasePerLunarRuin.SettingChanged += OnConfigOptionChanged;
        EnableDiminishingDamage.SettingChanged += OnConfigOptionChanged;
        LunarRuinDamageCap.SettingChanged += OnConfigOptionChanged;
    }
}
