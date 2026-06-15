using UnityEngine;

namespace MLGShoot
{
    public class AutoDestroy : MonoBehaviour
    {
        public float lifetime = 1.5f;
        private float timer = 0f;
        private UnityEngine.Video.VideoPlayer vp;
        private MeshRenderer mr;

        void Start()
        {
            vp = GetComponent<UnityEngine.Video.VideoPlayer>();
            mr = GetComponent<MeshRenderer>();

            if (vp != null && mr != null)
            {
                mr.sortingOrder = 999; 
                mr.enabled = false;

                var clip = Resources.Load<UnityEngine.Video.VideoClip>("explode_transparent");
                if (clip != null) vp.clip = clip;

                float vol = PlayerPrefs.GetFloat("SFXVol", 1f) * 0.4f;
                vp.SetDirectAudioVolume(0, vol);

                vp.prepareCompleted += (source) => { mr.enabled = true; };
                vp.Play();
            }
        }

        void Update()
        {

            timer += Time.unscaledDeltaTime;

            if (vp != null && mr != null)
            {
                if (vp.isPlaying && !mr.enabled)
                {
                    mr.enabled = true;
                }
            }

            if (timer >= lifetime)
            {
                Destroy(gameObject);
            }
        }
    }
}
