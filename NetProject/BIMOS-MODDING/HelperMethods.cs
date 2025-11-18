using MelonLoader;
using System.Text.RegularExpressions;
using UnityEngine;
using System.Reflection;
using UnityEngine.SceneManagement;


namespace BoneLib {
    public static class HelperMethods {
        /// <summary>
        /// Removes things like [2] and (Clone)
        /// </summary>
        public static string GetCleanObjectName(string name) {
            Regex regex = new Regex(@"\[\d+\]|\(\d+\)"); // Stuff like (1) or [24]
            name = regex.Replace(name, "");
            name = name.Replace("(Clone)", "");
            return name.Trim();
        }

        /// <summary>
        /// Checks if the user is running MelonLoader on Android
        /// </summary>
        public static bool IsAndroid() => isAndroid;

        private static readonly bool isAndroid = MelonUtils.CurrentPlatform == (MelonPlatformAttribute.CompatiblePlatforms)3;


        public static AssetBundle LoadEmbeddedAssetBundle(Assembly assembly, string name) {
            string[] manifestResources = assembly.GetManifestResourceNames();
            AssetBundle bundle = null;
            if (manifestResources.Contains(name)) {
                MelonLogger.Msg($"Loading embedded resource data {name}...");
                using Stream str = assembly.GetManifestResourceStream(name);
                using MemoryStream memoryStream = new MemoryStream();

                str.CopyTo(memoryStream);
                MelonLogger.Msg("Done!");
                byte[] resource = memoryStream.ToArray();

                MelonLogger.Msg($"Loading assetBundle from data {name}, please be patient...");
                bundle = AssetBundle.LoadFromMemory(resource);
                MelonLogger.Msg("Done!");
            }
            return bundle;
        }

        /// <summary>
        /// Loads an asset from an assetbundle
        /// </summary>
        public static T LoadPersistentAsset<T>(this AssetBundle assetBundle, string name) where T : UnityEngine.Object {
            UnityEngine.Object asset = assetBundle.LoadAsset(name);

            if (asset != null) {
                asset.hideFlags = HideFlags.DontUnloadUnusedAsset;
                return asset as T;
            }

            return null;
        }

        /// <summary>
        /// Gets the raw bytes of an embedded resource
        /// </summary>
        public static byte[] GetResourceBytes(Assembly assembly, string name) {
            foreach (string resource in assembly.GetManifestResourceNames()) {
                if (resource.Contains(name)) {
                    using (Stream resFilestream = assembly.GetManifestResourceStream(resource)) {
                        if (resFilestream == null)
                            return null;
                        byte[] byteArr = new byte[resFilestream.Length];
                        resFilestream.Read(byteArr, 0, byteArr.Length);
                        return byteArr;
                    }
                }
            }
            return null;
        }

        ///<summary>
        /// Checks if an assembly is loaded from name
        /// </summary>
        public static bool CheckIfAssemblyLoaded(string name) {
            var assemblies = AppDomain.CurrentDomain.GetAssemblies();

            for (int i = 0; i < assemblies.Length; i++) {
                string asmName = assemblies[i].GetName().Name;
                if (asmName.ToLower() == name.ToLower()) {
                    return true;
                }
            }

            return false;
        }
    }
}