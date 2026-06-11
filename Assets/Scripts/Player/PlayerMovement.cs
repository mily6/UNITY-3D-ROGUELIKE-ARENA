using UnityEngine;

namespace RoguelikeArena.Player
{
    [RequireComponent(typeof(Rigidbody))]
    [RequireComponent(typeof(PlayerStats))]
    public sealed class PlayerMovement : MonoBehaviour
    {
        [Header("Input")]
        [SerializeField] private KeyCode dashKey = KeyCode.Space;

        [Header("Aiming")]
        [SerializeField] private Camera playerCamera;
        [SerializeField] private LayerMask aimLayerMask = ~0;
        [SerializeField, Min(1f)] private float aimRayDistance = 200f;

        private Rigidbody body;
        private PlayerStats stats;
        private Vector3 movementDirection;
        private Quaternion targetRotation;
        private bool hasTargetRotation;
        private bool dashQueued;
        private bool isDashing;
        private Vector3 dashDirection;
        private float dashEndTime;
        private float nextDashTime;

        private void Awake()
        {
            body = GetComponent<Rigidbody>();
            stats = GetComponent<PlayerStats>();

            if (playerCamera == null)
            {
                playerCamera = Camera.main;
            }

            body.constraints |= RigidbodyConstraints.FreezeRotationX | RigidbodyConstraints.FreezeRotationZ;
            body.interpolation = RigidbodyInterpolation.Interpolate;
        }

        private void Update()
        {
            ReadMovementInput();
            ReadAimInput();

            if (Input.GetKeyDown(dashKey))
            {
                dashQueued = true;
            }
        }

        private void FixedUpdate()
        {
            RotateTowardsCursor();

            if (isDashing)
            {
                ContinueDash();
                return;
            }

            if (dashQueued && Time.time >= nextDashTime)
            {
                StartDash();
                dashQueued = false;
                return;
            }

            dashQueued = false;
            MoveNormally();
        }

        private void ReadMovementInput()
        {
            var input = new Vector2(Input.GetAxisRaw("Horizontal"), Input.GetAxisRaw("Vertical"));
            input = Vector2.ClampMagnitude(input, 1f);
            movementDirection = new Vector3(input.x, 0f, input.y);
        }

        private void ReadAimInput()
        {
            if (playerCamera == null)
            {
                return;
            }

            var ray = playerCamera.ScreenPointToRay(Input.mousePosition);

            if (Physics.Raycast(ray, out var hit, aimRayDistance, aimLayerMask, QueryTriggerInteraction.Ignore))
            {
                CacheTargetRotation(hit.point);
                return;
            }

            var aimPlane = new Plane(Vector3.up, transform.position);
            if (aimPlane.Raycast(ray, out var enter))
            {
                CacheTargetRotation(ray.GetPoint(enter));
            }
        }

        private void CacheTargetRotation(Vector3 worldPoint)
        {
            var direction = worldPoint - transform.position;
            direction.y = 0f;

            if (direction.sqrMagnitude < 0.001f)
            {
                return;
            }

            targetRotation = Quaternion.LookRotation(direction.normalized, Vector3.up);
            hasTargetRotation = true;
        }

        private void RotateTowardsCursor()
        {
            if (!hasTargetRotation)
            {
                return;
            }

            var t = 1f - Mathf.Exp(-stats.RotationSharpness * Time.fixedDeltaTime);
            body.MoveRotation(Quaternion.Slerp(body.rotation, targetRotation, t));
        }

        private void MoveNormally()
        {
            var horizontalVelocity = movementDirection * stats.MoveSpeed;
            body.linearVelocity = new Vector3(horizontalVelocity.x, body.linearVelocity.y, horizontalVelocity.z);
        }

        private void StartDash()
        {
            dashDirection = movementDirection.sqrMagnitude > 0.001f ? movementDirection.normalized : transform.forward;
            dashDirection.y = 0f;
            dashDirection.Normalize();

            isDashing = true;
            dashEndTime = Time.time + stats.DashDuration;
            nextDashTime = Time.time + stats.DashCooldown;
            ContinueDash();
        }

        private void ContinueDash()
        {
            var dashVelocity = dashDirection * stats.DashSpeed;
            body.linearVelocity = new Vector3(dashVelocity.x, body.linearVelocity.y, dashVelocity.z);

            if (Time.time >= dashEndTime)
            {
                isDashing = false;
            }
        }
    }
}
