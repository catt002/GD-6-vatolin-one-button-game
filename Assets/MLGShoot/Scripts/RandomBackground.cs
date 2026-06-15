using UnityEngine;

namespace MLGShoot
{
    public class RandomBackground : MonoBehaviour
    {
        void Start()
        {
            Sprite[] bgs = Resources.LoadAll<Sprite>("Backgrounds");
            if (bgs != null && bgs.Length > 0)
            {
                var sr = gameObject.GetComponent<SpriteRenderer>();
                if (sr == null) sr = gameObject.AddComponent<SpriteRenderer>();

                sr.sprite = bgs[Random.Range(0, bgs.Length)];

                Camera cam = Camera.main;
                if (cam != null)
                {
                    float screenHeight = cam.orthographicSize * 2f;
                    float screenWidth = screenHeight * cam.aspect;

                    float bgHeight = sr.sprite.bounds.size.y;
                    float bgWidth = sr.sprite.bounds.size.x;

                    float scale = Mathf.Max(screenWidth / bgWidth, screenHeight / bgHeight);
                    transform.localScale = new Vector3(scale, scale, 1f);
                }
            }
        }
    }
}
