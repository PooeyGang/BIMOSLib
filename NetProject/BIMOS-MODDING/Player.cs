using BIMOS;
using HarmonyLib;
using MelonLoader;

namespace BIMOS_MODDING {
    public static class Player {
        public static BIMOS.Player _Player {
            get; private set;
        }
        public static Action<BIMOS.Player> Spawned;
        [HarmonyPatch(typeof(BIMOS.Player))]
        public static class PlayerPatching {
            [HarmonyPatch("Awake"), HarmonyPrefix]
            public static void AwakePrefix(BIMOS.Player __instance) {
                _Player ??= __instance;
                MelonLogger.Msg($"Spawned Player: {__instance.name}({__instance.GetInstanceID()})");
                Spawned?.Invoke(_Player);
            }
        }
        public static Hand GetLeftHand() => GetHands()?.First(x => x.IsLeftHand);
        public static Hand GetRightHand() => GetHands()?.First(x => !x.IsLeftHand);
        public static Hand[] GetHands() => Object.FindObjectsOfType<Hand>();
    }
}
