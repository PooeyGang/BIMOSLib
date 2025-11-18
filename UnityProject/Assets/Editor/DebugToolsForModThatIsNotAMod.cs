#if UNITY_EDITOR
using Mod;
using System.Collections;
using System.Collections.Generic;
using UnityEditor;
using UnityEngine;

public class DebugToolsForModThatIsNotAMod : EditorWindow
{
    [MenuItem("debugggggg/windowsXp")]
    public static void Open() {
        GetWindow<DebugToolsForModThatIsNotAMod>().Show();
    }

    private void OnGUI() {
        if (GUILayout.Button("spawn Spawn Gun")) {
            SpawnGun.SpawnSpawngun();
        }
        if (GUILayout.Button("spawn Spawn Gun Prefab")) {
            SpawnGun.Instance.SpawnPrefab();
        }
        if (GUILayout.Button("delete all spawned cache")) {
            SpawnGun.Instance.DeleteAll();
        }
        if (!CoreModReferences.Instance) {
            var coreModRef = EditorGUILayout.ObjectField("core ref", null, typeof(CoreModReferences), false) as CoreModReferences;
            if (coreModRef)
                coreModRef.SetMyselfAsInstance();
        }
    }
}
#endif