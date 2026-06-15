using UnityEngine;

namespace MLGShoot
{
    public class MLGSpawner : MonoBehaviour
    {
        public GameObject[] illuminatiPrefabs;
        public GameObject illuminatiAirPrefab;
        public GameObject doritosPrefab;
        public GameObject mountainDewPrefab;
        public GameObject swagGlassesPrefab;

        public float nextGlassesSpawnTime = 26.0f;

        public float spawnInterval = 1.5f;
        public float minSpawnInterval = 0.4f;
        public float decreaseRate = 0.05f;

        private float timer = 0f;
        private Sprite[] doritosSprites;
        private bool hasSpawnedFirstAir = false;
        private bool hasSpawnedFirstGlasses = false;

        void Start()
        {
            var sprites = Resources.LoadAll<Sprite>("Doritos");
            var filteredList = new System.Collections.Generic.List<Sprite>();
            foreach (var s in sprites)
            {
                if (!s.name.Contains("doritos_chip"))
                {
                    filteredList.Add(s);
                }
            }
            doritosSprites = filteredList.ToArray();
        }

        void Update()
        {
            if (MLGGameManager.Instance != null && MLGGameManager.Instance.isGameOver) return;
            if (MLGGameManager.Instance != null && MLGGameManager.Instance.isMLGSpawnPaused) return;

            if (!hasSpawnedFirstGlasses && Time.timeSinceLevelLoad >= 40.0f && swagGlassesPrefab != null)
            {
                hasSpawnedFirstGlasses = true;
                SpawnChaotic(swagGlassesPrefab, "SwagGlasses", true); 
                nextGlassesSpawnTime = Time.timeSinceLevelLoad + 5f;
            }

            float timeRatio = Mathf.Clamp01(Time.timeSinceLevelLoad / 41f);
            spawnInterval = Mathf.Lerp(3.0f, 0.4f, timeRatio); 

            bool isAccumulationPhase = Time.timeSinceLevelLoad >= 34f && Time.timeSinceLevelLoad < 41f;

            timer += Time.deltaTime;

            if (!isAccumulationPhase)
            {

                bool isBurst = timer > spawnInterval * 2f;

                while (timer >= spawnInterval)
                {
                    timer -= spawnInterval;
                    SpawnEntity(isBurst);
                }
            }
        }

        private void SpawnEntity(bool forceIlluminatiOnly = false)
        {
            if (MLGGameManager.Instance != null && MLGGameManager.Instance.isMLGModeActive)
            {
                forceIlluminatiOnly = true;
            }

            if (!forceIlluminatiOnly && hasSpawnedFirstGlasses && Time.timeSinceLevelLoad >= nextGlassesSpawnTime && swagGlassesPrefab != null)
            {
                if (Random.value <= 0.05f)
                {
                    SpawnChaotic(swagGlassesPrefab, "SwagGlasses", false);

                    nextGlassesSpawnTime = Time.timeSinceLevelLoad + 5f;
                    return;
                }
            }

            float rnd = Random.value;

            if (!forceIlluminatiOnly && rnd < 0.05f && doritosPrefab != null && Time.timeSinceLevelLoad > 15f)
            {
                SpawnHorizontal(doritosPrefab, "Doritos");
            }

            else if (!forceIlluminatiOnly && rnd >= 0.05f && rnd < 0.10f && mountainDewPrefab != null && Time.timeSinceLevelLoad > 15f)
            {
                SpawnHorizontal(mountainDewPrefab, "MountainDew");
            }

            else if (illuminatiPrefabs != null && illuminatiPrefabs.Length > 0)
            {
                GameObject prefabToSpawn = illuminatiPrefabs[Random.Range(0, illuminatiPrefabs.Length)];

                if (Time.timeSinceLevelLoad > 15f && illuminatiAirPrefab != null)
                {
                    if (!hasSpawnedFirstAir)
                    {
                        prefabToSpawn = illuminatiAirPrefab;
                        hasSpawnedFirstAir = true;
                    }
                    else if (Random.value <= 0.20f)
                    {
                        if (GameObject.FindGameObjectsWithTag("IlluminatiAir").Length < 2)
                        {
                            prefabToSpawn = illuminatiAirPrefab;
                        }
                    }
                }

                float angle = Random.Range(0f, 360f) * Mathf.Deg2Rad;
                float radius = 11f; 
                Vector3 spawnPos = new Vector3(Mathf.Cos(angle) * radius, Mathf.Sin(angle) * radius, 0);

                GameObject ill = Instantiate(prefabToSpawn, spawnPos, Quaternion.identity);
                ill.transform.localScale = new Vector3(0.08f, 0.08f, 1f);

                var fo = ill.GetComponent<MLGShootObject>();
                if (fo != null)
                {
                    fo.targetPosition = Vector3.zero;

                    fo.moveSpeed = Random.Range(2f, 3.4f);
                }
            }
        }

        private void SpawnHorizontal(GameObject prefab, string tag)
        {
            bool fromLeft = Random.value > 0.5f;
            float startX = fromLeft ? -11f : 11f;

            float y = Random.value > 0.5f ? Random.Range(2f, 3.5f) : Random.Range(-3.5f, -2f);

            GameObject obj = Instantiate(prefab, new Vector3(startX, y, 0), Quaternion.identity);
            obj.transform.localScale = new Vector3(0.08f, 0.08f, 1f);

            if (tag == "Doritos" && doritosSprites != null && doritosSprites.Length > 0)
            {
                SpriteRenderer sr = obj.GetComponent<SpriteRenderer>();
                if (sr != null)
                {
                    sr.sprite = doritosSprites[Random.Range(0, doritosSprites.Length)];
                }
            }

            var fo = obj.GetComponent<MLGShootObject>();
            if (fo != null)
            {
                float baseSpeed = 4f;
                if (tag == "Doritos") baseSpeed = Random.Range(4.5f, 6.0f);
                else if (tag == "MountainDew") baseSpeed = Random.Range(5.5f, 7.5f);
                else if (tag == "SwagGlasses") baseSpeed = Random.Range(6.0f, 8.0f);

                fo.moveSpeed = fromLeft ? baseSpeed : -baseSpeed;
            }
        }

        private void SpawnChaotic(GameObject prefab, string tag, bool targetPlayer = false)
        {
            if (targetPlayer && prefab == swagGlassesPrefab)
            {

                Vector3 spawnTop = new Vector3(0f, 6.0f, 0f); 
                Vector3 moveDown = new Vector3(0f, -6f, 0f);

                GameObject tutObj = Instantiate(prefab, spawnTop, Quaternion.identity);
                tutObj.transform.localScale = new Vector3(0.08f, 0.08f, 1f);
                var tutFo = tutObj.GetComponent<MLGShootObject>();
                if (tutFo != null)
                {
                    tutFo.moveDirection = (moveDown - spawnTop).normalized;
                    tutFo.moveSpeed = 1.5f; 
                }
                return;
            }

            int edge = Random.Range(0, 4); 
            Vector3 startPos = Vector3.zero;
            Vector3 targetPos = Vector3.zero;

            switch (edge)
            {
                case 0: 
                    startPos = new Vector3(-11f, Random.Range(-4f, 4f), 0);
                    targetPos = new Vector3(Random.Range(0f, 11f), Random.Range(-4f, 4f), 0);
                    break;
                case 1: 
                    startPos = new Vector3(11f, Random.Range(-4f, 4f), 0);
                    targetPos = new Vector3(Random.Range(-11f, 0f), Random.Range(-4f, 4f), 0);
                    break;
                case 2: 
                    startPos = new Vector3(Random.Range(-8f, 8f), 6f, 0);
                    targetPos = new Vector3(Random.Range(-8f, 8f), Random.Range(-4f, 0f), 0);
                    break;
                case 3: 
                    startPos = new Vector3(Random.Range(-8f, 8f), -6f, 0);
                    targetPos = new Vector3(Random.Range(-8f, 8f), Random.Range(0f, 4f), 0);
                    break;
            }

            GameObject obj = Instantiate(prefab, startPos, Quaternion.identity);
            obj.transform.localScale = new Vector3(0.08f, 0.08f, 1f);

            var fo = obj.GetComponent<MLGShootObject>();
            if (fo != null)
            {
                fo.moveDirection = (targetPos - startPos).normalized;

                if (prefab == swagGlassesPrefab)
                {
                    fo.moveSpeed = Random.Range(3.5f, 5.0f); 
                }
                else
                {
                    fo.moveSpeed = Random.Range(6.0f, 8.0f);
                }
            }
        }
    }
}
