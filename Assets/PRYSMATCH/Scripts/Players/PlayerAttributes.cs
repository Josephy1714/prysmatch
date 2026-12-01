using UnityEngine;

namespace Prysmatch.Players
{
    [CreateAssetMenu(menuName = "PRYSMATCH/Player Attributes", fileName = "PlayerAttributes")]
    public sealed class PlayerAttributes : ScriptableObject
    {
        [Header("Identity")]
        public string displayName = "New Player";
        [Range(1, 99)] public int overall = 70;

        [Header("Movement")]
        [Range(1, 99)] public int acceleration = 70;
        [Range(1, 99)] public int sprintSpeed = 70;
        [Range(1, 99)] public int agility = 70;
        [Range(1, 99)] public int balance = 70;

        [Header("Technical")]
        [Range(1, 99)] public int ballControl = 70;
        [Range(1, 99)] public int passing = 70;
        [Range(1, 99)] public int shooting = 70;
        [Range(1, 99)] public int defending = 50;
        [Range(1, 99)] public int goalkeeping = 10;

        public float MoveSpeed => Mathf.Lerp(3.2f, 6.8f, sprintSpeed / 99f);
        public float AccelerationRate => Mathf.Lerp(8f, 20f, acceleration / 99f);
    }
}
