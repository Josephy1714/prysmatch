using UnityEngine;
using Prysmatch.Core;
using Prysmatch.Formation;
using Prysmatch.Players;
using Prysmatch.Ball;

namespace Prysmatch.Teams
{
    /// Lightweight off-ball team shape and first-defender pressure.
    /// This is a gameplay prototype, not a complete tactical or decision-making AI.
    public sealed class TeamTacticalBrain : MonoBehaviour
    {
        [SerializeField] private TeamSide team = TeamSide.Home;
        [SerializeField] private MatchSquadSpawner squadSpawner;
        [SerializeField] private Transform formationAnchor;
        [SerializeField] private Transform ball;
        [SerializeField, Min(0.05f)] private float decisionInterval = 0.18f;
        [SerializeField, Min(1f)] private float pressureRange = 28f;
        [SerializeField, Min(0.1f)] private float arrivalDistance = 1.1f;
        [SerializeField] private BallGameplayController ballGameplay;
        [SerializeField] private Transform attackingGoal;
        [SerializeField, Min(0.2f)] private float possessionDecisionInterval = 1.1f;
        private float nextBallDecisionTime;

        private float nextDecisionTime;

        public void ConfigureRuntime(TeamSide side, MatchSquadSpawner spawner, Transform anchor,
            Transform matchBall, BallGameplayController gameplay, Transform goalTarget)
        {
            team = side;
            squadSpawner = spawner;
            formationAnchor = anchor;
            ball = matchBall;
            ballGameplay = gameplay;
            attackingGoal = goalTarget;
        }
        private PlayerAgent pressingPlayer;

        private void Update()
        {
            if (Time.time < nextDecisionTime) return;
            nextDecisionTime = Time.time + decisionInterval;

            if (squadSpawner == null || formationAnchor == null || ball == null) return;

            var players = squadSpawner.SpawnedPlayers;
            Quaternion teamDirection = team == TeamSide.Home
                ? Quaternion.identity
                : Quaternion.Euler(0f, 180f, 0f);

            Vector3 ballInAnchor = formationAnchor.InverseTransformPoint(ball.position);
            Vector3 ballInTeamSpace = teamDirection * ballInAnchor;

            FindPressingPlayer(players);
            UpdatePossessionDecision();
            bool ballAdvanced = ballInTeamSpace.z > 0f;

            foreach (PlayerAgent player in players)
            {
                if (player == null || player.Team != team || player.IsUserControlled ||
                    (ballGameplay != null && ballGameplay.CurrentOwner == player)) continue;

                Vector3 basePosition = Formation433.Positions[player.FormationSlot];

                if (player.Role == PlayerRole.Goalkeeper)
                {
                    // Keeper tracks the ball laterally and edges off the line when danger approaches.
                    float keeperX = Mathf.Clamp(ballInTeamSpace.x * 0.28f, -3.8f, 3.8f);
                    float keeperZ = basePosition.z;
                    if (ballInTeamSpace.z < -7f)
                        keeperZ = Mathf.Clamp(ballInTeamSpace.z + 5f, basePosition.z, basePosition.z + 7f);

                    Vector3 keeperTarget = formationAnchor.TransformPoint(
                        teamDirection * new Vector3(keeperX, 0f, keeperZ));
                    MovePlayerToward(player, keeperTarget, 0.45f);
                    continue;
                }
                float lateralShift = Mathf.Clamp(ballInTeamSpace.x * 0.22f, -8f, 8f);
                float lineShift = ballAdvanced ? 3.5f : -1.5f;
                Vector3 targetInTeamSpace = basePosition +
                    Vector3.right * lateralShift +
                    Vector3.forward * lineShift;

                Vector3 targetWorld = formationAnchor.TransformPoint(teamDirection * targetInTeamSpace);
                if (player == pressingPlayer && Vector3.Distance(player.transform.position, ball.position) < pressureRange)
                    targetWorld = ball.position;

                MovePlayerToward(player, targetWorld, arrivalDistance);
            }
        }

        private void UpdatePossessionDecision()
        {
            if (ballGameplay == null || attackingGoal == null ||
                ballGameplay.CurrentOwner == null || ballGameplay.CurrentOwner.Team != team ||
                Time.time < nextBallDecisionTime) return;

            nextBallDecisionTime = Time.time + possessionDecisionInterval;
            PlayerAgent owner = ballGameplay.CurrentOwner;
            if (owner.IsUserControlled) return;

            if (owner.Role == PlayerRole.Goalkeeper)
            {
                if (ballGameplay.TryLoftedPass()) return;
                owner.SetMoveInput(Vector2.zero, false);
                return;
            }
            float distanceToGoal = Vector3.Distance(owner.transform.position, attackingGoal.position);
            float shootingRating = owner.Attributes != null ? owner.Attributes.shooting / 99f : 0.6f;
            float roll = Random.value;

            if (distanceToGoal < 23f && roll < Mathf.Lerp(0.32f, 0.78f, shootingRating))
            {
                if (ballGameplay.TryShoot()) return;
            }

            if (distanceToGoal > 14f && roll > 0.30f && ballGameplay.TryPass()) return;

            Vector3 goalDirection = attackingGoal.position - owner.transform.position;
            goalDirection.y = 0f;
            if (goalDirection.sqrMagnitude > 0.01f)
                owner.SetMoveInput(new Vector2(goalDirection.normalized.x, goalDirection.normalized.z), true);
        }

        private void MovePlayerToward(PlayerAgent player, Vector3 targetWorld, float stopDistance)
        {
            Vector3 offset = targetWorld - player.transform.position;
            offset.y = 0f;
            if (offset.magnitude <= stopDistance)
            {
                player.SetMoveInput(Vector2.zero, false);
                return;
            }

            Vector3 direction = offset.normalized;
            player.SetMoveInput(new Vector2(direction.x, direction.z), offset.magnitude > 7f);
        }

        private void FindPressingPlayer(System.Collections.Generic.IReadOnlyList<PlayerAgent> players)
        {
            pressingPlayer = null;
            float nearestDistance = float.MaxValue;

            foreach (PlayerAgent player in players)
            {
                if (player == null || player.Team != team ||
                    player.Role == PlayerRole.Goalkeeper || player.IsUserControlled) continue;

                float distance = (player.transform.position - ball.position).sqrMagnitude;
                if (distance < nearestDistance)
                {
                    nearestDistance = distance;
                    pressingPlayer = player;
                }
            }
        }

        private void OnValidate()
        {
            decisionInterval = Mathf.Max(0.05f, decisionInterval);
            pressureRange = Mathf.Max(1f, pressureRange);
            arrivalDistance = Mathf.Max(0.1f, arrivalDistance);
        }
    }
}
