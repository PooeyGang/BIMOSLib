using System.Collections;
using System.Collections.Generic;
using System.IO;
using UnityEditor;
using UnityEngine;

public class MissingScriptReplacer
{
    [MenuItem("GameObject/Korobeinik/Search And Replace Scripts", false, 0)]
    public static void SearchAndReplaceScripts()
    {
        GameObject gameObject = Selection.activeGameObject;
        if (gameObject == null) return;
        SearchAndReplaceScripts(gameObject);
    }

    public static void SearchAndReplaceScripts(GameObject gameObject)
    {
        MonoBehaviour[] components = gameObject.GetComponents<MonoBehaviour>();

        foreach (MonoBehaviour script in components)
        {
            if (script == null)
            {
                Debug.LogError($"Missing script on {gameObject.name}");
                continue;
            }

            MonoScript monoScript = MonoScript.FromMonoBehaviour(script);
            string path = AssetDatabase.GetAssetPath(monoScript);

            if (string.IsNullOrEmpty(path))
            {
                ReplaceScripts(script);
            }
        }

        //Recursive calls on children
        foreach (Transform child in gameObject.transform)
        {
            SearchAndReplaceScripts(child.gameObject);
        }
    }

    public static void ReplaceScripts(MonoBehaviour mono)
    {
        string scriptName = mono.GetType().Name;

        SerializedObject serialObj = new(mono);
        SerializedProperty prop = serialObj.FindProperty("m_Script");

        string[] guids = AssetDatabase.FindAssets(scriptName + " t:MonoScript");

        foreach (string guid in guids)
        {
            string path = AssetDatabase.GUIDToAssetPath(guid);
            MonoScript monoScript = AssetDatabase.LoadAssetAtPath<MonoScript>(path);

            if (scriptName == monoScript.name)
            {
                //Debug.Log($"{monoScript.name} -> {monoScript.GetClass()?.FullName} at {path}");

                prop.objectReferenceValue = monoScript;
                serialObj.ApplyModifiedProperties();
                Debug.Log($"{monoScript.name} Has Been Replaced.");
            }
        }
    }
}