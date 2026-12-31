using System;
using System.Collections.Generic;
using System.Text;
using System.Linq;
using System.Collections;
using UnityEngine;
using UnityEngine.AddressableAssets;
using Mono.Cecil.Cil;
using MonoMod.Cil;
using RoR2;
using RoR2.UI;
using R2API;
using MonoDetour;
using MonoDetour.HookGen;
using MonoDetour.DetourTypes;
using MonoDetour.Cil;
namespace ConfigurableLunarRuin;


internal static class ILHooks
{
    [MonoDetourTargets(typeof(HealthComponent))]
    private static class LunarRuinEdit
    {
        [MonoDetourHookInitialize]
        internal static void Setup()
        {
            Mdh.RoR2.HealthComponent.TakeDamageProcess.ILHook(DoEdit);
        }

        private static void DoEdit(ILManipulationInfo info)
        {
            ILWeaver w = new(info);
            ILLabel skipOriginalDamageCalc = w.DefineLabel();
            int lunarRuinBuffCountILVariableNumber = 40;
            Instruction startOfVanillaLine = null!;
            Instruction endOfVanillaLine = null!;



            // going to line:
            // num3 *= 1f + 0.1f * num5;
            // might as well match for the entire IL for the line since we need parts from the start and end of it
            w.MatchRelaxed(
                x => x.MatchLdloc(out _) && w.SetInstructionTo(ref startOfVanillaLine, x),
                x => x.MatchLdcR4(1),
                x => x.MatchLdcR4(0.1f),
                x => x.MatchLdloc(out lunarRuinBuffCountILVariableNumber),
                x => x.MatchMul(),
                x => x.MatchAdd(),
                x => x.MatchMul() && w.SetCurrentTo(x),
                x => x.MatchStloc(out _) && w.SetInstructionTo(ref endOfVanillaLine, x)
            ).ThrowIfFailure()
            .InsertBeforeCurrent(
                w.Create(OpCodes.Ldarg_0),
                w.Create(OpCodes.Ldarg_1),
                w.Create(OpCodes.Ldloc, lunarRuinBuffCountILVariableNumber),
                w.CreateCall(ChangeDamageIncrease)
            );
            //w.InsertBranchOver(startOfVanillaLine, endOfVanillaLine);
        }


        private static float ChangeDamageIncrease(float oldValue, HealthComponent healthComponent, DamageInfo damageInfo, float lunarRuinCount)
        {
            float finalDamageIncrease;


            float lunarRuinDamageBuff = ConfigOptions.DamageIncreasePerLunarRuin.Value * lunarRuinCount;
            if (ConfigOptions.EnableDiminishingDamage.Value)
            {
                finalDamageIncrease = Main.GetHyperbolic(ConfigOptions.DamageIncreasePerLunarRuin.Value, ConfigOptions.LunarRuinDamageCap.Value, lunarRuinDamageBuff);
            }
            else if (ConfigOptions.LunarRuinDamageCap.Value != -1)
            {
                finalDamageIncrease = MathF.Min(lunarRuinDamageBuff, ConfigOptions.LunarRuinDamageCap.Value);
            }
            else
            {
                finalDamageIncrease = lunarRuinDamageBuff;
            }


            if (ConfigOptions.EnableLoggingDamageIncrease.Value)
            {
                Log.Info($"Lunar ruin's damage increase went from +{(lunarRuinCount * 0.1f) * 100}% to +{finalDamageIncrease}%");
            }
            // returned value needs to be a percentage of 1
            return 1 + (finalDamageIncrease * 0.01f);
        }
    }
}