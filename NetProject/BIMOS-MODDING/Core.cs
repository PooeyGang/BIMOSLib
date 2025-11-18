global using Object = UnityEngine.Object;

using BoneLib;
using MelonLoader;
using System.Reflection;
using UnityEngine;
using Mod;
using BIMOS;
using UnityEngine.InputSystem;

[assembly: MelonInfo(typeof(BIMOS_MODDING.Core), "BIMOS-MODDING", "1.0.0", "freakycheesy", null)]
[assembly: MelonGame()]

namespace BIMOS_MODDING
{
    public class Core : MelonMod
    {
        AssetBundle core;
        public override void OnInitializeMelon() {
            LoggerInstance.Msg("Initialized.");
            HarmonyInstance.PatchAll();
            LoadAssetbundles();
            Player.Spawned += On_Spawned;
        }

        private void On_Spawned(BIMOS.Player player) {
            MelonLogger.Msg("Spawning SpawnGun");
            SpawnGun.SpawnSpawngun();
        }

        private void LoadAssetbundles() {
            var path = "BIMOS_MODDING.Resources.mod.pack";
            core = HelperMethods.LoadEmbeddedAssetBundle(MelonAssembly.Assembly, path);    
            core.LoadAllAssets();
            MelonLogger.Msg(core.GetAllAssetNames());
            MelonLogger.Msg(core.GetAllScenePaths());
        }

        public override void OnUpdate() {
            base.OnUpdate();
            if (Player._Player && Player.GetLeftHand()) {
                bool ready = Player.GetLeftHand().HandInputReader.SecondaryButton && Player.GetLeftHand().HandInputReader.TriggerButtonAction.action.WasPressedThisFrame();
                if (Keyboard.current.qKey.wasPressedThisFrame) ready = true;
                if (ready) {
                    SpawnGun.SpawnSpawngun();
                }
            }
        }
    }
}