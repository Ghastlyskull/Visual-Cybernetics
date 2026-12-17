using HarmonyLib;
using RimWorld;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UnityEngine;
using Verse;

namespace BodyAttachments
{
    public class Settings : ModSettings
    {
        private Dictionary<string, int> defaultSettingsDict = new Dictionary<string, int>();
        public Dictionary<string, int> hediffLayerDict = new Dictionary<string, int>();
        public Dictionary<string, bool> defaultSettingsEnabled = new Dictionary<string, bool>();
        public Dictionary<string, bool> hediffLayerEnabled = new Dictionary<string, bool>();


        public void CastChanges()
        {
           // Debug.Log("Casting changes to hediff layers"); 
            if (hediffLayerDict.NullOrEmpty() || hediffLayerEnabled.NullOrEmpty())
            {
                //Debug.Log("Hediff layer dict or enabled dict is null or empty, skipping casting changes");
                return;
            }
            foreach (KeyValuePair<string, int> item in hediffLayerDict)
            {
                HediffDef named = DefDatabase<HediffDef>.GetNamed(item.Key ?? "");
                PawnRenderNodeProperties props = named.RenderNodeProperties[0];
                props.useGraphic = hediffLayerEnabled[item.Key];
                DrawData.RotationalData rotationalData = (DrawData.RotationalData)AccessTools.Field(typeof(DrawData), "defaultData").GetValue(props.drawData);
                rotationalData.layer = item.Value;
                AccessTools.Field(typeof(DrawData), "defaultData").SetValue(named.RenderNodeProperties[0].drawData, rotationalData);
            }
            foreach (Pawn pawn in PawnsFinder.AllMaps_FreeColonists)
            {
                pawn.Drawer?.renderer?.SetAllGraphicsDirty();
            }

        }

        public void ResetLayersIfNeeded(bool forced = false)
        {
            if (!(hediffLayerDict.NullOrEmpty() || hediffLayerEnabled.NullOrEmpty() || forced))
            {
                return;
            }
            hediffLayerDict = new Dictionary<string, int>();
            hediffLayerEnabled = new Dictionary<string, bool>();
            foreach (HediffDef allDef in DefDatabase<HediffDef>.AllDefs)
            {
                if (defaultSettingsDict.TryGetValue(allDef.defName, out var value))
                {
                    hediffLayerDict.Add(allDef.defName, value);
                }
                if (defaultSettingsEnabled.TryGetValue(allDef.defName, out var enabled))
                {
                    hediffLayerEnabled.Add(allDef.defName, enabled);
                }
            }
            CastChanges();
        }

        public void FillDefaultSettings()
        {
            defaultSettingsDict = new Dictionary<string, int>();
            defaultSettingsEnabled = new Dictionary<string, bool>();

            foreach (HediffDef allDef in DefDatabase<HediffDef>.AllDefs)
            {
                DefModExtension_HediffLayer modExtension = allDef.GetModExtension<DefModExtension_HediffLayer>();
                if (modExtension != null && !allDef.RenderNodeProperties.NullOrEmpty())
                {
                    DrawData.RotationalData rotationalData = (DrawData.RotationalData)AccessTools.Field(typeof(DrawData), "defaultData").GetValue(allDef.RenderNodeProperties[0].drawData);
                    defaultSettingsDict.Add(allDef.defName, (int)rotationalData.layer.Value);

                    defaultSettingsEnabled.Add(allDef.defName, allDef.RenderNodeProperties[0].useGraphic);
                }
            }
        }

        public override void ExposeData()
        {
            base.ExposeData();
            Scribe_Collections.Look(ref hediffLayerDict, "hediffLayerDict", LookMode.Value, LookMode.Value);
            Scribe_Collections.Look(ref hediffLayerEnabled, "hediffLayerEnabled", LookMode.Value, LookMode.Value);
        }
    }
}
