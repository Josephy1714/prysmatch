using UnityEngine;
using Prysmatch.Ball;
using Prysmatch.Core;
using Prysmatch.Players;
using Prysmatch.Teams;

namespace Prysmatch.Input
{
    /// Bridges the virtual joystick and gameplay actions to the currently selected home player.
    /// UI buttons can call Pass, LoftedPass, Shoot, Jump and SwitchPlayer directly.
    public sealed class MatchPlayerInputRouter : MonoBehaviour
    {
        [SerializeField] private MatchSquadSpawner squads;
        [SerializeField] private VirtualJoystickState joystick;
        [SerializeField] private BallGameplayController ballGameplay;
        [SerializeField] private Transform gameplayCamera;
        [SerializeField] private TeamSide userTeam = TeamSide.Home;

        public PlayerAgent SelectedPlayer { get; private set; }

        public void ConfigureRuntime(MatchSquadSpawner runtimeSquads, VirtualJoystickState runtimeJoystick,
            BallGameplayController runtimeBallGameplay, Transform cameraTransform)
        {
            squads = runtimeSquads;
            joystick = runtimeJoystick;
            ballGameplay = runtimeBallGameplay;
            gameplayCamera = cameraTransform;
        }

        private void Start()
        {
            SelectNearestOutfieldPlayer();
        }

        private void Update()
        {
            if (SelectedPlayer == null) SelectNearestOutfieldPlayer();
            if (SelectedPlayer == null || joystick == null) return;

            Vector2 raw = joystick.Value;
            Vector3 forward = gameplayCamera != null ? gameplayCamera.forward : Vector3.forward;
            Vector3 right = gameplayCamera != null ? gameplayCamera.right : Vector3.right;
            forward.y = 0f;
            right.y = 0f;
            forward.Normalize();
            right.Normalize();

            Vector3 worldMove = right * raw.x + forward * raw.y;
            worldMove = Vector3.ClampMagnitude(worldMove, 1f);
            SelectedPlayer.SetMoveInput(new Vector2(worldMove.x, worldMove.z), joystick.SprintHeld);
        }

        public bool SwitchPlayer()
        {
            return SelectNextOutfieldPlayer();
        }

        public bool ThroughPass()
        {
            return ballGameplay != null && ballGameplay.CurrentOwner == SelectedPlayer &&
                   ballGameplay.TryThroughPass();
        }

        public bool Tackle()
        {
            return ballGameplay != null && SelectedPlayer != null &&
                   ballGameplay.TryTackle(SelectedPlayer);
        }

        public bool Pass()
        {
            return ballGameplay != null && ballGameplay.CurrentOwner == SelectedPlayer &&
                   ballGameplay.TryPass();
        }

        public bool LoftedPass()
        {
            return ballGameplay != null && ballGameplay.CurrentOwner == SelectedPlayer &&
                   ballGameplay.TryLoftedPass();
        }

        public bool Shoot()
        {
            return ballGameplay != null && ballGameplay.CurrentOwner == SelectedPlayer &&
                   ballGameplay.TryShoot();
        }

        public void Jump()
        {
            if (SelectedPlayer != null) SelectedPlayer.TriggerJump();
        }

        public void ReleaseMovement()
        {
            if (joystick != null) joystick.Release();
            if (SelectedPlayer != null) SelectedPlayer.SetMoveInput(Vector2.zero, false);
        }

        private bool SelectNextOutfieldPlayer()
        {
            if (squads == null) return false;
            System.Collections.Generic.List<PlayerAgent> candidates =
                new System.Collections.Generic.List<PlayerAgent>();
            foreach (PlayerAgent player in squads.SpawnedPlayers)
                if (player != null && player.Team == userTeam && player.Role != PlayerRole.Goalkeeper)
                    candidates.Add(player);
            if (candidates.Count == 0) return false;
            int current = candidates.IndexOf(SelectedPlayer);
            int next = (current + 1) % candidates.Count;
            SetSelectedPlayer(candidates[next]);
            return true;
        }

        private void SetSelectedPlayer(PlayerAgent player)
        {
            if (SelectedPlayer != null)
            {
                SelectedPlayer.SetUserControlled(false);
                SelectedPlayer.SetMoveInput(Vector2.zero, false);
            }
            SelectedPlayer = player;
            SelectedPlayer.SetUserControlled(true);
        }

        private bool SelectNearestOutfieldPlayer()
        {
            if (squads == null || ballGameplay == null) return false;

            PlayerAgent nearest = null;
            Vector3 reference = ballGameplay.BallPosition;
            float bestDistance = float.MaxValue;

            foreach (PlayerAgent player in squads.SpawnedPlayers)
            {
                if (player == null || player.Team != userTeam || player.Role == PlayerRole.Goalkeeper)
                    continue;

                float distance = (player.transform.position - reference).sqrMagnitude;
                if (distance < bestDistance)
                {
                    bestDistance = distance;
                    nearest = player;
                }
            }

            if (nearest == null) return false;
            SetSelectedPlayer(nearest);
            return true;
        }
    }
}
