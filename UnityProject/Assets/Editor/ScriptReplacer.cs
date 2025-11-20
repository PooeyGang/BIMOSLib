#if UNITY_EDITOR
using UnityEditor;
using UnityEngine;

public class ScriptReplacer : EditorWindow
{
    [MenuItem("Tools/Script Replacer")]
    public static void OpenWindow() => GetWindow<ScriptReplacer>().Show();
    MonoBehaviour from;
    MonoScript to;
    private void OnGUI() {
        from = (MonoBehaviour)EditorGUILayout.ObjectField("Current Component", from, typeof(MonoBehaviour), true);
        to = (MonoScript)EditorGUILayout.ObjectField("New Component Mono Script", to, typeof(MonoScript), false);
        if (GUILayout.Button("Apply")) {
            EditorUtility.SetDirty(from);
            SerializedObject serialObj = new(from);
            SerializedProperty prop = serialObj.FindProperty("m_Script");
            prop.objectReferenceValue = to;
            AssetDatabase.SaveAssetIfDirty(from);
        }
    }
}
#endif