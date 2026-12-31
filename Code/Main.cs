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


internal static class Main
{
    [MonoDetourTargets(typeof(CharacterSelectController))]
    internal static class CSCManagement
    {
        internal static CharacterSelectController CharacterSelectController = null;
        internal static bool IsCharacterSelectControllerValid
        {
            get
            {
                if (CharacterSelectController == null)
                {
                    return false;
                }
                if (CharacterSelectController.characterSelectBarController == null)
                {
                    return false;
                }
                return true;
            }
        }

        [MonoDetourHookInitialize]
        private static void Setup()
        {
            Mdh.RoR2.UI.CharacterSelectController.Awake.Postfix(CharacterSelectController_Awake);
            Mdh.RoR2.UI.CharacterSelectController.OnDisable.Postfix(CharacterSelectController_OnDisable);
        }

        private static void CharacterSelectController_Awake(CharacterSelectController self)
        {
            CharacterSelectController = self;
        }

        private static void CharacterSelectController_OnDisable(CharacterSelectController self)
        {
            CharacterSelectController = null;
        }
    }


    // from WellRoundedBalance's SharedBase.cs
    internal static float GetHyperbolic(float firstStack, float cap, float chance)
    {
        if (firstStack >= cap) return cap * (chance / firstStack);
        float count = chance / firstStack;
        float coeff = 100 * firstStack / (cap - firstStack);
        return cap * (1 - (100 / ((count * coeff) + 100)));
    }


    internal static void UpdateLunarRuinDescription()
    {
        Log.Debug("UpdateLunarRuinDescription");
        string newLunarRuinDescription;
        string extraNotes = "";
        bool extraNotesAdded = false;


        if (ConfigOptions.LunarRuinDamageCap.Value != -1)
        {
            extraNotes = Language.GetStringFormatted("KEYWORD_LUNARRUIN_DAMAGECAPPED", ConfigOptions.LunarRuinDamageCap.Value);
            extraNotesAdded = true;
        }
        if (ConfigOptions.EnableDiminishingDamage.Value)
        {
            if (ConfigOptions.LunarRuinDamageCap.Value != -1)
            {
                extraNotes += " ";
            }
            extraNotes += Language.GetString("KEYWORD_LUNARRUIN_HYPERBOLICSTACKING");
            extraNotesAdded = true;
        }
        if (extraNotesAdded)
        {
            extraNotes = " " + extraNotes;
        }
        Log.Debug(extraNotes);


        newLunarRuinDescription = Language.GetStringFormatted("KEYWORD_LUNARRUIN_NEW", ConfigOptions.DamageIncreasePerLunarRuin.Value, extraNotes);
        Log.Debug(newLunarRuinDescription);
        LanguageAPI.AddOverlay("KEYWORD_LUNARRUIN", newLunarRuinDescription);
        // bandaid fix for the keyword text not updating after changing the token's text
        ReselectFalseSonIfSelected();
    }
    private static void ReselectFalseSonIfSelected()
    {
        if (!CSCManagement.IsCharacterSelectControllerValid)
        {
            return;
        }
        if (CSCManagement.CharacterSelectController.currentSurvivorDef.bodyPrefab.GetComponent<CharacterBody>() != DLC2Content.BodyPrefabs.FalseSonBody)
        {
            return;
        }
        SurvivorDef falseSonDef = CSCManagement.CharacterSelectController.currentSurvivorDef;
        // edited from RandomCharacterSelection mod's code because i don't wanna load the survivordef asset
        SurvivorDef commandoDef = SurvivorCatalog.orderedSurvivorDefs.Where((SurvivorDef survivorDef) => (survivorDef.displayNameToken == "COMMANDO_BODY_NAME")).ElementAt(0);
        CSCManagement.CharacterSelectController.characterSelectBarController.PickIconBySurvivorDef(commandoDef);
        CSCManagement.CharacterSelectController.StartCoroutine(DelaySelectFalseSon(falseSonDef));
    }
    private static IEnumerator DelaySelectFalseSon(SurvivorDef falseSonDef)
    {
        yield return null;
        if (!CSCManagement.IsCharacterSelectControllerValid)
        {
            yield break;
        }
        CSCManagement.CharacterSelectController.characterSelectBarController.PickIconBySurvivorDef(falseSonDef);
    }
}
