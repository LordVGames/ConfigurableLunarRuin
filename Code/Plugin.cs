using System;
using BepInEx;
using RoR2;
using R2API;
using MonoDetour;
using MonoDetour.HookGen;
namespace ConfigurableLunarRuin;


[BepInAutoPlugin]
[BepInDependency(LanguageAPI.PluginGUID, BepInDependency.DependencyFlags.HardDependency)]
public partial class Plugin : BaseUnityPlugin
{
    public void Awake()
    {
        Log.Init(Logger);
        ConfigOptions.BindConfigOptions(Config);
        MonoDetourManager.InvokeHookInitializers(typeof(Plugin).Assembly);
        RoR2Application.onLoad += () =>
        {
            Main.UpdateLunarRuinDescription();
        };
    }
}
