using UnityEngine;

namespace RoguelikeArena.CameraSystem
{
    public sealed class TopDownCameraFollow : MonoBehaviour
    {
        [SerializeField] private Transform target;
        [SerializeField] private Vector3 offset = new Vector3(0f, 12f, -10f);
        [SerializeField, Min(0f)] private float followSharpness = 10f;
        [SerializeField] private bool lookAtTarget = true;

        private void Awake()
        {
            if (target == null)
            {
                var player = GameObject.FindGameObjectWithTag("Player");
                if (player != null)
                {
                    target = player.transform;
                }
            }
        }

        private void LateUpdate()
        {
            if (target == null)
            {
                return;
            }

            var desiredPosition = target.position + offset;
            var t = 1f - Mathf.Exp(-followSharpness * Time.deltaTime);
            transform.position = Vector3.Lerp(transform.position, desiredPosition, t);

            if (lookAtTarget)
            {
                transform.rotation = Quaternion.LookRotation(target.position - transform.position, Vector3.up);
            }
        }
    }
}
