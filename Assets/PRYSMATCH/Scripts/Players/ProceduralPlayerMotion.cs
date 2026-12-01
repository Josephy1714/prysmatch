using UnityEngine;

namespace Prysmatch.Players
{
    /// <summary>
    /// Lightweight procedural gait for generated mesh players. This is a first-pass
    /// locomotion layer; it is deliberately separate from authored Animator controllers.
    /// </summary>
    [DisallowMultipleComponent]
    public sealed class ProceduralPlayerMotion : MonoBehaviour
    {
        [SerializeField] private float gaitFrequency = 7.5f;
        [SerializeField] private float armSwing = 28f;
        [SerializeField] private float legSwing = 34f;
        [SerializeField] private float sprintMultiplier = 1.28f;

        private Transform leftArm;
        private Transform rightArm;
        private Transform leftThigh;
        private Transform rightThigh;
        private Transform leftCalf;
        private Transform rightCalf;
        private Transform leftHand;
        private Transform rightHand;
        private float locomotion;
        private bool sprinting;
        private bool grounded = true;
        private float phase;
        private Quaternion leftArmBase, rightArmBase, leftThighBase, rightThighBase, leftCalfBase, rightCalfBase;

        public void BindGeneratedRig(Transform root)
        {
            leftArm = root.Find("LeftUpperArm");
            rightArm = root.Find("RightUpperArm");
            leftThigh = root.Find("LeftThigh");
            rightThigh = root.Find("RightThigh");
            leftCalf = root.Find("LeftSockCalf");
            rightCalf = root.Find("RightSockCalf");
            leftHand = root.Find("LeftHand");
            rightHand = root.Find("RightHand");
            leftArmBase = BaseOf(leftArm); rightArmBase = BaseOf(rightArm);
            leftThighBase = BaseOf(leftThigh); rightThighBase = BaseOf(rightThigh);
            leftCalfBase = BaseOf(leftCalf); rightCalfBase = BaseOf(rightCalf);
        }

        public void SetMotion(float normalizedSpeed, bool isGrounded, bool isSprinting)
        {
            locomotion = Mathf.Clamp01(normalizedSpeed);
            grounded = isGrounded;
            sprinting = isSprinting;
        }

        private void Update()
        {
            float intensity = locomotion;
            float frequency = gaitFrequency * (sprinting ? sprintMultiplier : 1f);
            if (grounded && intensity > 0.025f) phase += Time.deltaTime * frequency;
            float wave = Mathf.Sin(phase);
            float opposite = Mathf.Sin(phase + Mathf.PI);
            float blend = intensity * (sprinting ? 1.15f : 1f);

            RotateFromBase(leftArm, leftArmBase, wave * armSwing * blend);
            RotateFromBase(rightArm, rightArmBase, opposite * armSwing * blend);
            RotateFromBase(leftThigh, leftThighBase, opposite * legSwing * blend);
            RotateFromBase(rightThigh, rightThighBase, wave * legSwing * blend);
            RotateFromBase(leftCalf, leftCalfBase, Mathf.Max(0f, wave) * 28f * blend);
            RotateFromBase(rightCalf, rightCalfBase, Mathf.Max(0f, opposite) * 28f * blend);

            if (leftHand != null) leftHand.localRotation = Quaternion.Euler(0f, 0f, wave * 5f * blend);
            if (rightHand != null) rightHand.localRotation = Quaternion.Euler(0f, 0f, opposite * 5f * blend);
        }

        private static Quaternion BaseOf(Transform limb) => limb != null ? limb.localRotation : Quaternion.identity;

        private static void RotateFromBase(Transform limb, Quaternion baseRotation, float angle)
        {
            if (limb == null) return;
            limb.localRotation = baseRotation * Quaternion.Euler(angle, 0f, 0f);
        }
    }
}