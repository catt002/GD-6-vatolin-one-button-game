using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using TMPro;

namespace MLGShoot
{
    public class MLGGameManager : MonoBehaviour
    {
        public static MLGGameManager Instance;

        [Header("UI")]
        public int currentScore = 0;
        public TextMeshProUGUI scoreText;
        public GameObject gameOverPanel;
        public UnityEngine.UI.Slider healthSlider;
        public TextMeshProUGUI finalScoreText;
        public TextMeshProUGUI bestScoreText;
        public GameObject pauseMenuPanel;
        public UnityEngine.UI.Slider musicSlider;
        public UnityEngine.UI.Slider sfxSlider;
        private AudioSource musicSource;

        public GameObject hitmarkerPrefab;
        public AudioClip hitmarkerSound;
        public AudioSource audioSource;

        public UnityEngine.Video.VideoPlayer videoPlayer;
        public UnityEngine.Video.VideoClip explosionVideo;
        public AudioClip explosionSound;

        [Header("MLG Mode")]
        public UnityEngine.Video.VideoClip[] mlgVideoClips;
        public AudioClip[] mlgAudioClips;

        private float survivalTimer = 0f;
        public bool isGameOver = false;
        private bool isPaused = false;
        private bool wasVideoPlaying = false;
        public bool isMLGModeActive = false;
        public bool isMLGSpawnPaused = false;

        void Awake()
        {
            Instance = this;

            if (pauseMenuPanel != null)
            {
                var textsTMP = pauseMenuPanel.GetComponentsInChildren<TMPro.TextMeshProUGUI>(true);
                foreach (var t in textsTMP)
                {
                    if (t.text.ToUpper().Contains("PAUSE"))
                    {
                        var rt = t.GetComponent<RectTransform>();
                        if (rt != null) rt.anchoredPosition = new Vector2(rt.anchoredPosition.x, rt.anchoredPosition.y + 90f);
                    }
                }
                var textsUI = pauseMenuPanel.GetComponentsInChildren<UnityEngine.UI.Text>(true);
                foreach (var t in textsUI)
                {
                    if (t.text.ToUpper().Contains("PAUSE"))
                    {
                        var rt = t.GetComponent<RectTransform>();
                        if (rt != null) rt.anchoredPosition = new Vector2(rt.anchoredPosition.x, rt.anchoredPosition.y + 90f);
                    }
                }

                var sliders = pauseMenuPanel.GetComponentsInChildren<UnityEngine.UI.Slider>(true);
                foreach (var s in sliders)
                {
                    var rt = s.GetComponent<RectTransform>();
                    if (rt != null) rt.sizeDelta = new Vector2(rt.sizeDelta.x, 30f);

                    var texts = s.GetComponentsInChildren<UnityEngine.UI.Graphic>(true);
                    foreach (var txt in texts)
                    {
                        if (txt is TMPro.TextMeshProUGUI || txt is UnityEngine.UI.Text)
                        {
                            txt.raycastTarget = false;
                        }
                    }
                }
            }

            Time.timeScale = 1f;
            AudioListener.volume = 1f;
            AudioListener.pause = false;

            var cam = Camera.main;
            if (cam != null && cam.GetComponent<AudioListener>() == null)
            {
                cam.gameObject.AddComponent<AudioListener>();
            }
            if (cam != null)
            {
                musicSource = cam.GetComponent<AudioSource>();
                if (musicSource != null)
                {
                    if (musicSource.clip == null)
                    {
                        musicSource.clip = Resources.Load<AudioClip>("mlg_music");
                    }
                    if (!musicSource.isPlaying)
                    {
                        musicSource.Play();
                    }
                }
            }

            if (explosionSound == null)
            {
                explosionSound = Resources.Load<AudioClip>("explosion");
            }

            ApplyAudioSettings();

            if (mlgVideoClips == null || mlgVideoClips.Length < 4 || mlgVideoClips[0] == null)
            {
                mlgVideoClips = new UnityEngine.Video.VideoClip[4];
                mlgVideoClips[0] = Resources.Load<UnityEngine.Video.VideoClip>("MLG/mlg_greenscreen_1");
                mlgVideoClips[1] = Resources.Load<UnityEngine.Video.VideoClip>("MLG/mlg_greenscreen_2");
                mlgVideoClips[2] = Resources.Load<UnityEngine.Video.VideoClip>("MLG/mlg_greenscreen_3");
                mlgVideoClips[3] = Resources.Load<UnityEngine.Video.VideoClip>("MLG/mlg_greenscreen_4");

                mlgAudioClips = new AudioClip[4];
                mlgAudioClips[0] = Resources.Load<AudioClip>("MLG/mlg_audio_1");
                mlgAudioClips[1] = Resources.Load<AudioClip>("MLG/mlg_audio_2");
                mlgAudioClips[2] = Resources.Load<AudioClip>("MLG/mlg_audio_3");
                mlgAudioClips[3] = Resources.Load<AudioClip>("MLG/mlg_audio_4");
            }

#if UNITY_EDITOR
            if (hitmarkerPrefab == null)
            {
                hitmarkerPrefab = UnityEditor.AssetDatabase.LoadAssetAtPath<GameObject>("Assets/MLGShoot/Prefabs/Hitmarker.prefab");
            }
#endif
        }

        void Update()
        {
            if (isGameOver) return;

            if (Input.GetKeyDown(KeyCode.Escape))
            {
                TogglePause();
            }
        }

        public void AddScore(int amount)
        {
            currentScore += amount;
            UpdateScoreUI();
        }

        public void UpdateHealthUI(float currentHealth, float maxHealth)
        {
            if (healthSlider != null)
            {
                healthSlider.value = currentHealth / maxHealth;
            }
        }

        private void UpdateScoreUI()
        {
            if (scoreText != null) scoreText.text = "Score: " + currentScore;
        }

        public void PlayHitmarker(Vector3 pos, float volumeMultiplier = 1.0f, bool playSound = true)
        {
            if (hitmarkerPrefab != null)
            {
                GameObject hm = Instantiate(hitmarkerPrefab, pos, Quaternion.identity);
                hm.transform.localScale = new Vector3(0.056f, 0.056f, 1f);
                var sr = hm.GetComponent<SpriteRenderer>();
                if (sr != null) sr.sortingOrder = 999;
            }
            if (playSound && hitmarkerSound != null && audioSource != null)
            {
                audioSource.PlayOneShot(hitmarkerSound, volumeMultiplier);
            }
        }

        public void GameOver(Vector3 deathPos)
        {
            isGameOver = true;
            if (musicSource != null) musicSource.Stop();

            if (explosionSound != null && audioSource != null)
            {
                audioSource.PlayOneShot(explosionSound, PlayerPrefs.GetFloat("SFXVol", 1f) * 0.4f);
            }

            if (videoPlayer != null && explosionVideo != null)
            {
                videoPlayer.transform.position = new Vector3(deathPos.x, deathPos.y, videoPlayer.transform.position.z);
                videoPlayer.clip = explosionVideo;
                videoPlayer.SetDirectAudioVolume(0, PlayerPrefs.GetFloat("SFXVol", 1f) * 0.4f);
                videoPlayer.Play();
            }

            int bestScore = PlayerPrefs.GetInt("MLGBestScore", 0);
            if (currentScore > bestScore)
            {
                bestScore = currentScore;
                PlayerPrefs.SetInt("MLGBestScore", bestScore);
            }

            if (finalScoreText != null) finalScoreText.text = "Score: " + currentScore;
            if (bestScoreText != null) bestScoreText.text = "Best: " + bestScore;

            StartCoroutine(ShowGameOverRealtime());
        }

        private System.Collections.IEnumerator ShowGameOverRealtime()
        {

            yield return new WaitForSecondsRealtime(1.5f);
            Time.timeScale = 0f;
            if (gameOverPanel != null) 
            {
                gameOverPanel.SetActive(true);
                var img = gameOverPanel.GetComponent<UnityEngine.UI.Image>();
                if (img != null)
                {

                    img.color = new Color(0.2f, 0.2f, 0.2f, 0.8f);
                }
            }

            AudioClip sadMusic = Resources.Load<AudioClip>("sad_music");
            if (sadMusic != null && audioSource != null)
            {
                audioSource.PlayOneShot(sadMusic);
            }
        }

        public void TogglePause()
        {
            if (isGameOver) return;
            isPaused = !isPaused;

            if (pauseMenuPanel != null) 
            {
                pauseMenuPanel.SetActive(isPaused);
                var canvas = pauseMenuPanel.GetComponentInParent<Canvas>();
                if (canvas != null)
                {
                    canvas.sortingOrder = 9999;
                }
            }

            Time.timeScale = isPaused ? 0f : 1f;

            if (isPaused)
            {
                wasVideoPlaying = (videoPlayer != null && videoPlayer.isPlaying);
                if (wasVideoPlaying) videoPlayer.Pause();
                AudioListener.pause = true;
            }
            else
            {
                if (wasVideoPlaying && videoPlayer != null) videoPlayer.Play();
                AudioListener.pause = false;
            }
        }

        public void ApplyAudioSettings()
        {
            float mVol = PlayerPrefs.GetFloat("MusicVol", 1f);
            float sVol = PlayerPrefs.GetFloat("SFXVol", 1f);

            if (musicSource != null) musicSource.volume = mVol * 0.3f;
            if (audioSource != null) audioSource.volume = sVol;

            if (musicSlider != null) musicSlider.value = mVol;
            if (sfxSlider != null) sfxSlider.value = sVol;
        }

        public void SetMusicVolume(float val)
        {
            PlayerPrefs.SetFloat("MusicVol", val);
            if (musicSource != null) musicSource.volume = val * 0.3f;
        }

        public void SetSFXVolume(float val)
        {
            PlayerPrefs.SetFloat("SFXVol", val);
            if (audioSource != null) audioSource.volume = val;

            var globalHitmarker = GameObject.Find("GlobalHitmarkerAudio");
            if (globalHitmarker != null)
            {
                var src = globalHitmarker.GetComponent<AudioSource>();
                if (src != null) src.volume = val;
            }
        }

        public void RestartGame()
        {
            Time.timeScale = 1f;
            AudioListener.pause = false;
            SceneManager.LoadScene(SceneManager.GetActiveScene().name);
        }

        public void ReturnToMenu()
        {
            Time.timeScale = 1f;
            AudioListener.pause = false;
            SceneManager.LoadScene("MLGMainMenu");
        }

        public void ActivateMLGMode()
        {
            if (mlgVideoClips == null || mlgVideoClips.Length == 0) 
            {
                return;
            }

            int randomIndex = Random.Range(0, mlgVideoClips.Length);
            var clip = mlgVideoClips[randomIndex];
            double duration = 7.0; 

            if (videoPlayer != null)
            {
                videoPlayer.clip = clip;
                videoPlayer.time = 0f; 

                videoPlayer.aspectRatio = UnityEngine.Video.VideoAspectRatio.Stretch;

                videoPlayer.audioOutputMode = UnityEngine.Video.VideoAudioOutputMode.None;

                videoPlayer.Play();
            }

            if (mlgAudioClips != null && randomIndex < mlgAudioClips.Length && mlgAudioClips[randomIndex] != null && audioSource != null)
            {
                float sVol = PlayerPrefs.GetFloat("SFXVol", 1f);
                audioSource.PlayOneShot(mlgAudioClips[randomIndex], 0.5f * sVol); 
            }

            var spawner = Object.FindFirstObjectByType<MLGSpawner>();
            if (spawner != null)
            {
                spawner.nextGlassesSpawnTime = float.MaxValue; 
            }

            StartCoroutine(MLGModeRoutine((float)duration));
        }

        private System.Collections.IEnumerator MLGModeRoutine(float duration)
        {
            isMLGModeActive = true;
            isMLGSpawnPaused = false;
            float elapsed = 0f;
            int loopCount = 0;
            while (elapsed < duration)
            {
                if (isGameOver) 
                {
                    yield break;
                }

                loopCount++;
                DamageVisibleEnemies();

                if (duration - elapsed <= 2.1f)
                {
                    isMLGSpawnPaused = true;
                }

                yield return new WaitForSeconds(0.5f);
                elapsed += 0.5f;
            }

            isMLGModeActive = false;
            isMLGSpawnPaused = false;

            if (videoPlayer != null)
            {
                videoPlayer.Stop();
                videoPlayer.clip = null;
            }

            var spawner = Object.FindFirstObjectByType<MLGSpawner>();
            if (spawner != null)
            {
                spawner.nextGlassesSpawnTime = Time.timeSinceLevelLoad + 10f;
            }
        }

        private void DamageVisibleEnemies()
        {
            string[] tags = { "Illuminati", "IlluminatiAir", "IlluminatiArmored", "Doritos", "MountainDew" };
            var allVisible = new System.Collections.Generic.List<GameObject>();

            int totalFound = 0;
            foreach (var t in tags)
            {
                try
                {
                    var objs = GameObject.FindGameObjectsWithTag(t);
                    foreach (var obj in objs)
                    {
                        if (obj == null || !obj.activeInHierarchy) continue;
                        totalFound++;

                        Renderer r = obj.GetComponent<Renderer>();
                        bool isOnScreen = (r != null && r.isVisible) || 
                                          (Mathf.Abs(obj.transform.position.x) < 9.5f && Mathf.Abs(obj.transform.position.y) < 5.5f);

                        if (isOnScreen)
                        {
                            allVisible.Add(obj);
                        }
                    }
                }
                catch (UnityException e)
                {

                }
            }

            bool playedSoundThisCall = false;

            foreach (var obj in allVisible)
            {
                if (obj == null) continue;
                Vector3 pos = obj.transform.position;
                var healthComp = obj.GetComponent<EnemyHealth>();

                if (healthComp != null)
                {
                    int hpBefore = healthComp.health;

                    healthComp.TakeDamage(100);

                    PlayHitmarker(pos, 1.0f, !playedSoundThisCall);
                    playedSoundThisCall = true;

                    if (obj != null && healthComp.IsDead())
                    {
                        AddScore(30);
                        Destroy(obj);
                    }
                }
                else
                {
                    int pts = 10;
                    if (obj.CompareTag("Doritos")) pts = 20;
                    else if (obj.CompareTag("MountainDew")) pts = 15;

                    AddScore(pts);
                    PlayHitmarker(pos, 1.0f, !playedSoundThisCall);
                    playedSoundThisCall = true;
                    if (obj != null) Destroy(obj);
                }
            }
        }
    }

    public class MLGDeathMarker : MonoBehaviour {}
}
