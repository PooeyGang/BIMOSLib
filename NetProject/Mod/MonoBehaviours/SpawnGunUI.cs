using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.UI;

namespace Mod
{
    public class SpawnGunUI : MonoBehaviour
    {
        private Dictionary<Button, ModReferences> modsCache = new Dictionary<Button, ModReferences>();
        private List<Button> prefabsCache = new List<Button>();
        private ModReferences current;
        [Header("Refs")]
        [SerializeField] private TextMesh spawnableText;
        [SerializeField] private SpawnGun gun;
        [SerializeField] private Transform modsContent;
        [SerializeField] private Transform modPrefabsContent;
        [SerializeField] private Button modButton;
        [SerializeField] private Button modPrefabButton;
        private void Start() {
            RefreshModsList();
        }
        public void RefreshModsList() {
            var cache = ModReferences.Cache.ToArray();
            foreach (var item in modsCache.ToArray()) {
                modsCache.Remove(item.Key);
                Destroy(item.Value);
            }
            foreach (var mod in cache) {
                var instance = Instantiate(modButton, modsContent);
                modsCache.Add(instance, mod);
                instance.GetComponentInChildren<Text>().text = mod.name;
                instance.onClick.AddListener(() => ChangeModReferences(instance));
            }
            RefreshModPrefabsList();
        }

        public void RefreshModPrefabsList() {
            var prefabs = current._prefabs;
            foreach (var item in prefabsCache.ToArray()) {
                prefabsCache.Remove(item);
                Destroy(item);
            }
            foreach (var prefab in prefabs) {
                var instance = Instantiate(modPrefabButton, modPrefabsContent);
                instance.GetComponentInChildren<Text>().text = prefab.name;
                instance.onClick.AddListener(() => SelectPrefab(prefab));
            }
        }

        private void SelectPrefab(GameObject prefab) {
            gun.SelectedPrefab = prefab;
            spawnableText.text = prefab.name;
        }

        public void ChangeModReferences(Button button) {
            current = modsCache[button];
            RefreshModPrefabsList();
        }
    }
}
