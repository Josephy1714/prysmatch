using UnityEngine;
using Prysmatch.Core;

namespace Prysmatch.Players
{
    [RequireComponent(typeof(CharacterController))]
    public sealed class PlayerAgent : MonoBehaviour
    {
        [SerializeField] private PlayerAttributes attributes;
        [SerializeField] private Animator animator;
        [SerializeField] private float rotationSharpness = 12f;
        [SerializeField] private float gravity = -22f;
        [SerializeField] private float jumpHeight = 1.15f;

        private CharacterController controller;
        private Vector3 verticalVelocity;
        private Vector3 planarVelocity;
        private Vector2 moveInput;
        private bool sprintHeld;
        private Transform ballControlAnchor;
        private ProceduralPlayerMotion proceduralMotion;

        public TeamSide Team { get; private set; }
        public int ShirtNumber { get; private set; }
        public bool IsUserControlled { get; private set; }
        public string DisplayName { get; private set; }
        public PlayerRole Role { get; private set; }
        public int FormationSlot { get; private set; }
        public PlayerAttributes Attributes => attributes;
        public Vector3 Forward => transform.forward;
        public Transform BallControlAnchor => ballControlAnchor;

        private void Awake()
        {
            controller = GetComponent<CharacterController>();
            if (animator == null) animator = GetComponentInChildren<Animator>();
            // A prefab without an authored skinned model receives the original procedural visual.
            // Existing artist-authored models are preserved and never overwritten.
            if (GetComponentInChildren<Renderer>() == null)
                gameObject.AddComponent<ProceduralPlayerAppearance>();
            proceduralMotion = GetComponentInChildren<ProceduralPlayerMotion>();
            ConfigureGeneratedAppearance();
            proceduralMotion = GetComponentInChildren<ProceduralPlayerMotion>();
            if (ballControlAnchor == null)
            {
                GameObject anchor = new GameObject("BallControlAnchor");
                ballControlAnchor = anchor.transform;
                ballControlAnchor.SetParent(transform, false);
                ballControlAnchor.localPosition = new Vector3(0f, 0.55f, 0.9f);
            }
        }

        public void Initialise(TeamSide team, int shirtNumber, bool userControlled, PlayerAttributes playerData = null)
        {
            Team = team;
            ShirtNumber = shirtNumber;
            IsUserControlled = userControlled;
            if (playerData != null) attributes = playerData;
            gameObject.name = $"{team}_Player_{shirtNumber:00}";
            ConfigureGeneratedAppearance();
        }

        public void SetFormationSlot(int slot)
        {
            FormationSlot = Mathf.Clamp(slot, 0, 10);
        }

        public void SetSquadIdentity(string displayName, PlayerRole role)
        {
            DisplayName = string.IsNullOrWhiteSpace(displayName) ? gameObject.name : displayName;
            Role = role;
            ConfigureGeneratedAppearance();
        }

        private void ConfigureGeneratedAppearance()
        {
            ProceduralPlayerAppearance generated = GetComponent<ProceduralPlayerAppearance>();
            if (generated == null) return;
            int seed = (int)Team * 100000 + ShirtNumber * 7919;
            string identity = string.IsNullOrWhiteSpace(DisplayName) ? gameObject.name : DisplayName;
            for (int i = 0; i < identity.Length; i++) seed = unchecked(seed * 31 + identity[i]);
            Color primary = Team == TeamSide.Home
                ? new Color(0.06f, 0.16f, 0.78f)
                : new Color(0.78f, 0.07f, 0.09f);
            Color secondary = Team == TeamSide.Home ? Color.white : new Color(0.96f, 0.82f, 0.12f);
            generated.ConfigureIdentity(identity, seed, primary, secondary);
        }

        public void SetUserControlled(bool controlled) { IsUserControlled = controlled; }

        public void SetMoveInput(Vector2 input, bool sprint)
        {
            moveInput = Vector2.ClampMagnitude(input, 1f);
            sprintHeld = sprint;
        }

        public void TriggerJump()
        {
            if (controller.isGrounded) verticalVelocity.y = Mathf.Sqrt(jumpHeight * -2f * gravity);
        }

        private void Update()
        {
            float speed = attributes != null ? attributes.MoveSpeed : 5f;
            float acceleration = attributes != null ? attributes.AccelerationRate : 12f;
            if (sprintHeld) speed *= 1.22f;

            Vector3 desired = new Vector3(moveInput.x, 0f, moveInput.y) * speed;
            planarVelocity = Vector3.MoveTowards(planarVelocity, desired, acceleration * Time.deltaTime);

            if (planarVelocity.sqrMagnitude > 0.04f)
            {
                Quaternion target = Quaternion.LookRotation(planarVelocity.normalized, Vector3.up);
                transform.rotation = Quaternion.Slerp(transform.rotation, target, rotationSharpness * Time.deltaTime);
            }

            if (controller.isGrounded && verticalVelocity.y < 0f) verticalVelocity.y = -2f;
            verticalVelocity.y += gravity * Time.deltaTime;
            controller.Move((planarVelocity + Vector3.up * verticalVelocity.y) * Time.deltaTime);

            if (animator != null)
            {
                animator.SetFloat("MoveSpeed", planarVelocity.magnitude / 7f, 0.12f, Time.deltaTime);
                animator.SetBool("Grounded", controller.isGrounded);
                animator.SetBool("Sprinting", sprintHeld && moveInput.sqrMagnitude > 0.1f);
            }

            if (proceduralMotion != null)
                proceduralMotion.SetMotion(planarVelocity.magnitude / Mathf.Max(0.1f, speed),
                    controller.isGrounded, sprintHeld && moveInput.sqrMagnitude > 0.1f);
        }
    }
}
