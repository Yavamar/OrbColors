using BepInEx.Configuration;
using CodeTalker.Networking;
using HarmonyLib;
using Mirror;
using Nessie.ATLYSS.EasySettings;
using Nessie.ATLYSS.EasySettings.UIElements;

namespace OrbColors
{
    [HarmonyPatch(typeof(Player), "OnStartAuthority")]
    internal class PlayerPatch
    {
        public static void Postfix()
        {
            if (NetworkClient.active)
            {
                Plugin.InitConfig();
                Plugin.AddSettings();

                if (!AtlyssNetworkManager._current._soloMode)
                { 
                    CodeTalkerNetwork.SendNetworkPacket(new PlayerJoinPacket(), default);
                }

                Plugin.SetOfflineColors();
            }
        }
    }

    [HarmonyPatch(typeof(ConfigFile), "Save")]
    internal class ConfigFilePatch
    {
        public static bool Prefix(ConfigFile __instance)
        {
            
            if (NetworkClient.active && __instance.ConfigFilePath.EndsWith("OrbColors.cfg"))
            {
                //Plugin.Logger.LogMessage("Sending packet due to config being saved.");
                Plugin.SendOrbColorPacket();
                Plugin.SendPrismColorPacket();

                Plugin.SetOfflineColors();
            }

            return true;
        }
    }

    [HarmonyPatch(typeof(CharacterSelectManager), "Select_CharacterFile")]
    internal class CharacterSelectManagerPatch
    {
        public static void Prefix()
        {
            // Clear my orb color between sessions
            Plugin._color = [];
            Plugin._prismColor = [];

            // Clear the cache of steamIDs and colors between sessions.
            Plugin._playerOrbColors = [];
            Plugin._playerPrismColors = [];

            // Clear the OrbColors settings off the mod tab. They will be applied again later once the new character is chosen.
            foreach (BaseAtlyssElement element in Plugin._settingsElements)
            {
                Settings.ModTab.ContentElements.Remove(element);
                element.Root.gameObject.SetActive(false);
            }
            Plugin._settingsElements.Clear();
        }
    }
}
