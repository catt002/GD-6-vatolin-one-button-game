using UnityEngine;

namespace MLGShoot
{
    public class MLGShootObject : MonoBehaviour
    {
        public float moveSpeed = 3f;
        public float rotationSpeed = 50f;
        public Vector3 targetPosition = Vector3.zero;
        public Vector3 moveDirection = Vector3.right;

        void Update()
        {
            if (gameObject.CompareTag("Doritos") || gameObject.CompareTag("MountainDew") || gameObject.CompareTag("SwagGlasses"))
            {

                transform.Translate(moveDirection * moveSpeed * Time.deltaTime, Space.World);
                float angle = Mathf.Sin(Time.time * rotationSpeed * 0.1f) * 20f;
                transform.rotation = Quaternion.Euler(0, 0, angle);

                if (Mathf.Abs(transform.position.x) > 25f || Mathf.Abs(transform.position.y) > 25f)
                {
                    Destroy(gameObject);
                }
            }
            else if (gameObject.CompareTag("Illuminati") || gameObject.CompareTag("IlluminatiAir"))
            {

                transform.position = Vector3.MoveTowards(transform.position, targetPosition, moveSpeed * Time.deltaTime);
            }
        }
    }
}
