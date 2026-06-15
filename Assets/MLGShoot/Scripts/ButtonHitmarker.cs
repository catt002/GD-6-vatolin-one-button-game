using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace MLGShoot
{
    public class ButtonHitmarker : MonoBehaviour, IPointerDownHandler
    {
        private static AudioSource globalAudioSource;
        private static AudioClip hitSound;
        private static Sprite[] hitmarkerSprites;

        public void OnPointerDown(PointerEventData eventData)
        {
            if (globalAudioSource == null)
            {
                GameObject obj = new GameObject("GlobalHitmarkerAudio");
                DontDestroyOnLoad(obj);
                globalAudioSource = obj.AddComponent<AudioSource>();
                globalAudioSource.ignoreListenerPause = true; 

                hitSound = Resources.Load<AudioClip>("hitmarker-sound-effect");
                hitmarkerSprites = Resources.LoadAll<Sprite>("hitmarker");
            }

            if (globalAudioSource != null && hitSound != null)
            {
                globalAudioSource.volume = PlayerPrefs.GetFloat("SFXVol", 1f);
                globalAudioSource.PlayOneShot(hitSound);
            }

            Canvas canvas = GetComponentInParent<Canvas>();
            if (canvas != null && hitmarkerSprites != null && hitmarkerSprites.Length > 0)
            {

                GameObject hm = new GameObject("HitmarkerUI");
                hm.transform.SetParent(canvas.transform, false);

                var img = hm.AddComponent<Image>();
                img.sprite = hitmarkerSprites[0];
                img.raycastTarget = false;

                var rect = hm.GetComponent<RectTransform>();
                RectTransformUtility.ScreenPointToLocalPointInRectangle(
                    canvas.transform as RectTransform, 
                    eventData.position, 
                    canvas.renderMode == RenderMode.ScreenSpaceOverlay ? null : canvas.worldCamera, 
                    out Vector2 localPoint);

                rect.anchoredPosition = localPoint;
                rect.sizeDelta = new Vector2(56, 56);
                rect.SetAsLastSibling();

                var autoDestroy = hm.AddComponent<AutoDestroyUI>();
                autoDestroy.lifetime = 0.3f;
            }
        }
    }

    public class AutoDestroyUI : MonoBehaviour
    {
        public float lifetime = 0.3f;
        private float timer = 0f;

        void Update()
        {
            timer += Time.unscaledDeltaTime;
            if (timer >= lifetime)
            {
                Destroy(gameObject);
            }
        }
    }
}
