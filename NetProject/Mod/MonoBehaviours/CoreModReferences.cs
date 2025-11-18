using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Mod
{
    [CreateAssetMenu(fileName = "CoreModRefs", menuName = "Mod/Core Mod Refs")]
    public class CoreModReferences : ModReferences {
        public static CoreModReferences Instance;
        public GameObject SpawnGun;
        public override void Start() {
            SetMyselfAsInstance();
        }
        public void SetMyselfAsInstance() {
            Instance = this;
        }
    }
}
