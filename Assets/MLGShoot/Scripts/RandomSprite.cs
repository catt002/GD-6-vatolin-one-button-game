using UnityEngine;

namespace MLGShoot
{
    public class RandomSprite : MonoBehaviour
    {
        public Sprite[] sprites;

        void Awake()
        {
            if (sprites != null && sprites.Length > 0)
            {
                var sr = GetComponent<SpriteRenderer>();
                if (sr != null)
                {
                    sr.sprite = sprites[Random.Range(0, sprites.Length)];

                    var pcol = GetComponent<PolygonCollider2D>();
                    if (pcol != null)
                    {
                        Destroy(pcol);
                        var newCol = gameObject.AddComponent<PolygonCollider2D>();
                        newCol.isTrigger = true;
                    }
                }
            }
        }
    }
}
