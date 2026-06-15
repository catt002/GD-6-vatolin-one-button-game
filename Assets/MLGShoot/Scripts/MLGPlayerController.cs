using UnityEngine;

namespace MLGShoot
{
    public class MLGPlayerController : MonoBehaviour
    {
        public CharacterData currentCharacter;
        private CircleCollider2D col;
        private SpriteRenderer sr;

        public bool isDead = false;
        private Camera mainCam;

        private AudioClip damageSound;
        private AudioSource pAudio;

        public float maxHealth = 3f;
        public float currentHealth;

        void Start()
        {
            maxHealth = 3f;
            currentHealth = maxHealth;
            transform.localScale = new Vector3(0.096f, 0.096f, 1f);

            mainCam = Camera.main;
            if (mainCam == null) mainCam = FindObjectOfType<Camera>();

            col = gameObject.GetComponent<CircleCollider2D>();
            if (col == null) col = gameObject.AddComponent<CircleCollider2D>();

            Rigidbody2D rb = gameObject.GetComponent<Rigidbody2D>();
            if (rb == null) rb = gameObject.AddComponent<Rigidbody2D>();
            rb.bodyType = RigidbodyType2D.Kinematic;

            sr = gameObject.GetComponent<SpriteRenderer>();
            if (sr == null) sr = gameObject.AddComponent<SpriteRenderer>();

            if (currentCharacter != null)
            {
                if (currentCharacter.characterSprite != null) sr.sprite = currentCharacter.characterSprite;
                col.radius = currentCharacter.hitboxRadius;
            }
            col.isTrigger = true;

            damageSound = Resources.Load<AudioClip>("MLG/player_damage");
            pAudio = gameObject.GetComponent<AudioSource>();
            if (pAudio == null) pAudio = gameObject.AddComponent<AudioSource>();
        }

        void Update()
        {
            if (isDead || Time.timeScale == 0 || mainCam == null) return;

            HandleAiming();
            HandleShooting();
        }

        private void HandleAiming()
        {
            Vector3 mousePos = mainCam.ScreenToWorldPoint(Input.mousePosition);
            Vector3 direction = mousePos - transform.position;
            float angle = Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg;

            transform.rotation = Quaternion.Euler(0, 0, angle);
        }

        private void HandleShooting()
        {
            if (Input.GetMouseButtonDown(0))
            {
                Vector3 mousePos = mainCam.ScreenToWorldPoint(Input.mousePosition);
                Vector2 mousePos2D = new Vector2(mousePos.x, mousePos.y);

                Collider2D[] hits = Physics2D.OverlapCircleAll(mousePos2D, 0.3f);
                foreach (var hitCol in hits)
                {
                    if (hitCol.CompareTag("Illuminati"))
                    {
                        MLGGameManager.Instance.PlayHitmarker(mousePos2D);
                        MLGGameManager.Instance.AddScore(10);
                        Destroy(hitCol.gameObject);
                        break;
                    }
                    else if (hitCol.CompareTag("Doritos"))
                    {
                        MLGGameManager.Instance.PlayHitmarker(mousePos2D);
                        MLGGameManager.Instance.AddScore(50);
                        Destroy(hitCol.gameObject);
                        break;
                    }
                    else if (hitCol.CompareTag("MountainDew"))
                    {
                        MLGGameManager.Instance.PlayHitmarker(mousePos2D);
                        MLGGameManager.Instance.AddScore(100);
                        Destroy(hitCol.gameObject);
                        break;
                    }
                    else if (hitCol.CompareTag("SwagGlasses"))
                    {
                        MLGGameManager.Instance.PlayHitmarker(mousePos2D);
                        MLGGameManager.Instance.ActivateMLGMode();
                        Destroy(hitCol.gameObject);
                        break;
                    }
                    else if (hitCol.CompareTag("IlluminatiAir"))
                    {
                        var healthComp = hitCol.GetComponent<EnemyHealth>();
                        if (healthComp != null)
                        {
                            healthComp.TakeDamage(1);
                            MLGGameManager.Instance.PlayHitmarker(mousePos2D);

                            if (healthComp.IsDead())
                            {
                                MLGGameManager.Instance.AddScore(30);
                                Destroy(hitCol.gameObject);
                            }

                            break;
                        }
                    }
                }
            }
        }

        private void OnTriggerEnter2D(Collider2D other)
        {
            if (isDead) return;

            if (other.CompareTag("Illuminati") || other.CompareTag("IlluminatiAir"))
            {
                TakeDamage(1f);
                Destroy(other.gameObject);
            }
        }

        public void TakeDamage(float amount)
        {
            if (isDead) return;
            if (MLGGameManager.Instance != null && MLGGameManager.Instance.isMLGModeActive) return; 

            currentHealth -= amount;
            if (currentHealth < 0) currentHealth = 0;

            if (MLGGameManager.Instance != null)
            {
                MLGGameManager.Instance.UpdateHealthUI(currentHealth, maxHealth);
            }

            if (damageSound != null && pAudio != null && currentHealth > 0)
            {
                pAudio.volume = PlayerPrefs.GetFloat("SFXVol", 1f);
                pAudio.PlayOneShot(damageSound, 0.30f);
            }
            StartCoroutine(DamageFlashRoutine());

            if (currentHealth <= 0)
            {
                Die();
            }
        }

        private System.Collections.IEnumerator DamageFlashRoutine()
        {
            if (sr == null) yield break;
            sr.color = new Color(1f, 0.4f, 0.4f); 
            yield return new WaitForSeconds(0.5f); 
            sr.color = Color.white;
        }

        private void Die()
        {
            isDead = true;

            GameObject explosionPrefab = Resources.Load<GameObject>("ExplosionEffect");
            if (explosionPrefab != null)
            {
                var exp = Instantiate(explosionPrefab, transform.position, Quaternion.identity);
                exp.transform.localScale = new Vector3(3f, 3f, 1f);
            }

            if (sr != null) sr.enabled = false;
            MLGGameManager.Instance.GameOver(transform.position);
        }
    }
}
