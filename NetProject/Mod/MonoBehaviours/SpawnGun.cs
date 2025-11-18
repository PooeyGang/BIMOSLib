using BIMOS;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace Mod
{
    public class SpawnGun : MonoBehaviour
    {
        public static List<GameObject> SpawnedCache = new List<GameObject>();
        public static SpawnGun Instance;
        public GameObject SelectedPrefab;
        public LineRenderer LineRenderer;
        public ParticleSystem Barrel;
        public float LerpSpeed = 10;
        public Color StartColor = Color.blue;
        public Color EndColor = Color.magenta;

        private Rigidbody rb;
        private Color currentStartColor = Color.blue;
        private Vector3 spawnPosition;
        private Color currentEndColor = Color.magenta;
        public static void SpawnSpawngun() {
            var controllerRig = FindAnyObjectByType<ControllerRig>();
            var cameraTransform = controllerRig.CameraTransform;
            var forward = cameraTransform.forward * 0.5f;
            var spawnPosition = cameraTransform.position + forward;
            if (!Instance)         
                Instantiate(CoreModReferences.Instance.SpawnGun, spawnPosition, Quaternion.identity);
            else Instance.rb.position = spawnPosition;
        }
        private void Start() {
            if (Instance) {
                Destroy(gameObject);
                return;
            }
            rb = GetComponent<Rigidbody>();
            Instance = this;
            LineRenderer.useWorldSpace = true;
        }
        public void SpawnPrefab() {
            Barrel.Play();
            if (!SelectedPrefab)
                return;
            var spawned = Instantiate(SelectedPrefab, spawnPosition, Quaternion.identity);
            SpawnedCache.Add(spawned);
        }

        public void DeleteAll() {
            foreach (var spawned in SpawnedCache.ToList()) {
                Destroy(spawned);
            }
        }

        private void Update() {
            bool hasHit = Physics.Raycast(Barrel.transform.position, Barrel.transform.forward, out var hitInfo, 67, -1, QueryTriggerInteraction.Ignore);
            if (!hasHit) {
                spawnPosition = Barrel.transform.position;
            }
            else {
                spawnPosition = hitInfo.point;
            }
            if (LineRenderer) {
                LineColor();
                LinePosition();
            }
        }

        private void LinePosition() {
            LineRenderer.SetPosition(0, Barrel.transform.position);
            LineRenderer.SetPosition(1, spawnPosition);
        }

        private void LineColor() {
            float t = Mathf.PingPong(Time.time * LerpSpeed, 1.0f);
            currentStartColor = Color.Lerp(StartColor, EndColor, t);
            currentEndColor = Color.Lerp(EndColor, StartColor, t);
            LineRenderer.startColor = currentStartColor;
            LineRenderer.endColor = currentEndColor;
        }
    }
}
