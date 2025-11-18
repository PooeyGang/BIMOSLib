using System.Collections.Generic;
using UnityEngine;

namespace Mod
{
    [CreateAssetMenu(fileName = "ModRefs", menuName = "Mod/Mod Refs")]
    public class ModReferences : ScriptableObject {
        public static List<ModReferences> Cache = new List<ModReferences>();
        public ModReferences() {
            _author = "";
            Start();
        }
        public virtual void Start() {
            Cache.Add(this);
        }
        public string _author;
        public List<GameObject> _prefabs = new List<GameObject>();
    }
}
