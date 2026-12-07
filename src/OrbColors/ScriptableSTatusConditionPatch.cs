using System;
using System.Collections.Generic;
using System.Text;
using HarmonyLib;
using Mirror;
using UnityEngine;

namespace OrbColors
{
    [HarmonyPatch(typeof(ScriptableStatusCondition), "Init_ConditionEffect")]
    internal class ScriptableStatusConditionPatch
    {
        public static bool Prefix(ScriptableStatusCondition __instance, StatusEntity _targetEntity)
        {
            //Plugin.Logger.LogMessage("Hook activated: " + __instance._conditionName);
            Player player = _targetEntity._isPlayer;
            if (NetworkClient.active && __instance._conditionName == "Prism" && player != null)
            {
                Transform prismRender = player.gameObject.transform.Find("_conditionEffect_prism/_visual/_effect_init/_effect_prismRender");
                if (prismRender != null && Plugin._playerPrismColors.TryGetValue(player._steamID, out (bool _prismColorsEnabled, Color _color, float _size) value) && value._prismColorsEnabled)
                {
                    ParticleSystem visiblePrism = prismRender.gameObject.GetComponent<ParticleSystem>();
                    visiblePrism.startColor = value._color;
                    visiblePrism.startSize = value._size;
                }
            }
            return true;
        }
    }
}
