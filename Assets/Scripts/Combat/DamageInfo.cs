using UnityEngine;

namespace RoguelikeArena.Combat
{
    public readonly struct DamageInfo
    {
        public DamageInfo(float amount, GameObject source, Vector3 point, Vector3 direction, float knockback)
        {
            Amount = Mathf.Max(0f, amount);
            Source = source;
            Point = point;
            Direction = direction.sqrMagnitude > 0.001f ? direction.normalized : Vector3.zero;
            Knockback = Mathf.Max(0f, knockback);
        }

        public float Amount { get; }
        public GameObject Source { get; }
        public Vector3 Point { get; }
        public Vector3 Direction { get; }
        public float Knockback { get; }
    }
}
