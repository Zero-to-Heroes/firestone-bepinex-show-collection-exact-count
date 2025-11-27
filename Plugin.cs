using BepInEx;
using BepInEx.Logging;
using HarmonyLib;
using UnityEngine;

namespace FirestoneShowCollectionExactCount;

[BepInPlugin(MyPluginInfo.PLUGIN_GUID, MyPluginInfo.PLUGIN_NAME, MyPluginInfo.PLUGIN_VERSION)]
public class Plugin : BaseUnityPlugin
{
    internal static new ManualLogSource Logger;
        
    private void Awake()
    {
        // Plugin startup logic
        Logger = base.Logger;
        Logger.LogInfo($"Plugin {MyPluginInfo.PLUGIN_GUID} is loaded!");
         
        Config.Bind("General", "Name", MyPluginInfo.PLUGIN_NAME);
        Config.Bind("General", "Guid", MyPluginInfo.PLUGIN_GUID);
        Config.Bind("General", "Version", MyPluginInfo.PLUGIN_VERSION);
        Config.Bind("General", "DownloadLink", "https://github.com/Zero-to-Heroes/firestone-bepinex-show-collection-exact-count");

        var harmony = new Harmony("com.firestoneapp.FirestoneShowCollectionExactCount"); 
        harmony.PatchAll();
        Logger.LogInfo($"Harmony patch done");
    }

    [HarmonyPatch(typeof(CollectionCardCount), "UpdateVisibility")]
    public static class CollectionCardCountPatcher
    {
        [HarmonyPostfix]
        public static void Postfix(CollectionCardCount __instance, ref UberText ___m_normalCountText)
        {
            var count = __instance.GetCount();
            if (count >= 10)
            {
                ___m_normalCountText.Text = GameStrings.Format("GLUE_COLLECTION_CARD_COUNT", count);
            }
        }
    }
}
