using UnityEngine;
using Prysmatch.Core;
using Prysmatch.Players;
using Prysmatch.Teams;

namespace Prysmatch.Ball
{
    /// First playable ball interaction layer: loose-ball control, ground pass and shot.
    /// Hook these public methods to the eventual touch HUD.
    public sealed class BallGameplayController : MonoBehaviour
    {
        [SerializeField] private BallController ball;
        [SerializeField] private MatchSquadSpawner squads;
        [SerializeField] private Transform homeGoalTarget;
        [SerializeField] private Transform awayGoalTarget;
        [SerializeField, Min(0.2f)] private float controlRadius = 1.65f;
        [SerializeField, Range(0.1f, 1f)] private float passPower = 0.48f;
        [SerializeField, Range(0.1f, 1f)] private float shotPower = 0.9f;
        [SerializeField, Range(0f, 1f)] private float loftedPassLift = 0.55f;

        public PlayerAgent CurrentOwner { get; private set; }
        public BallController Ball => ball;
        public Vector3 BallPosition => ball != null ? ball.transform.position : transform.position;
        public event System.Action<PlayerAgent> PossessionChanged;

        public void ConfigureRuntime(BallController runtimeBall, MatchSquadSpawner runtimeSquads,
            Transform homeTarget, Transform awayTarget)
        {
            ball = runtimeBall;
            squads = runtimeSquads;
            homeGoalTarget = homeTarget;
            awayGoalTarget = awayTarget;
        }

        private void Update()
        {
            if (ball == null || squads == null) return;

            if (CurrentOwner != null)
            {
                if (!ball.IsPossessed)
                {
                    SetOwner(null);
                    return;
                }
                return;
            }

            if (ball.IsPossessed) return;
            TryClaimLooseBall();
        }

        public bool TryPass()
        {
            if (CurrentOwner == null || ball == null) return false;
            PlayerAgent receiver = FindBestTeammate(CurrentOwner);
            if (receiver == null) return false;

            Vector3 target = receiver.transform.position + receiver.transform.forward * 1.2f;
            Vector3 direction = (target - ball.transform.position).normalized;
            ReleaseOwner();
            ball.Kick(direction, passPower);
            return true;
        }

        public bool TryLoftedPass()
        {
            if (CurrentOwner == null || ball == null) return false;
            PlayerAgent receiver = FindBestTeammate(CurrentOwner);
            if (receiver == null) return false;

            Vector3 target = receiver.transform.position + receiver.transform.forward * 1.5f;
            Vector3 direction = (target - ball.transform.position).normalized;
            ReleaseOwner();
            ball.Kick(direction, passPower * 0.92f, loftedPassLift);
            return true;
        }

        public bool TryThroughPass()
        {
            if (CurrentOwner == null || ball == null) return false;
            PlayerAgent receiver = FindBestTeammate(CurrentOwner, true);
            if (receiver == null) return false;
            Vector3 lead = receiver.transform.position + receiver.transform.forward * 5f;
            Vector3 direction = (lead - ball.transform.position).normalized;
            ReleaseOwner();
            ball.Kick(direction, passPower * 0.88f, 0.22f);
            return true;
        }

        public bool TryTackle(PlayerAgent tackler)
        {
            if (tackler == null || ball == null || CurrentOwner == null ||
                CurrentOwner.Team == tackler.Team) return false;
            float distance = Vector3.Distance(tackler.transform.position, CurrentOwner.transform.position);
            if (distance > 2.1f) return false;

            int defending = tackler.Attributes != null ? tackler.Attributes.defending : 55;
            int balance = CurrentOwner.Attributes != null ? CurrentOwner.Attributes.balance : 55;
            float successChance = Mathf.Clamp(0.42f + (defending - balance) * 0.006f, 0.18f, 0.78f);
            if (Random.value > successChance) return false;

            ball.Release();
            ball.ResetBall(tackler.BallControlAnchor.position);
            if (!ball.Acquire(tackler.BallControlAnchor)) return false;
            SetOwner(tackler);
            return true;
        }

        public bool TryShoot()
        {
            if (CurrentOwner == null || ball == null) return false;
            Transform target = CurrentOwner.Team == TeamSide.Home ? awayGoalTarget : homeGoalTarget;
            if (target == null) return false;

            Vector3 direction = (target.position - ball.transform.position).normalized;
            ReleaseOwner();
            ball.Kick(direction, shotPower, 0.08f);
            return true;
        }

        public void ForceRelease()
        {
            if (CurrentOwner == null) return;
            ReleaseOwner();
        }

        /// Resets the ball after a goal or at a new kick-off.
        public void ResetToKickoff(Vector3 position)
        {
            if (ball == null) return;
            ball.ResetBall(position);
            SetOwner(null);
        }

        private void TryClaimLooseBall()
        {
            PlayerAgent nearest = null;
            float nearestSqrDistance = float.MaxValue;

            foreach (PlayerAgent player in squads.SpawnedPlayers)
            {
                if (player == null) continue;
                float distance = (player.BallControlAnchor.position - ball.transform.position).sqrMagnitude;
                float playerControlRadius = player.Role == PlayerRole.Goalkeeper ? controlRadius * 1.45f : controlRadius;
                if (distance < playerControlRadius * playerControlRadius && distance < nearestSqrDistance)
                {
                    nearestSqrDistance = distance;
                    nearest = player;
                }
            }

            if (nearest != null && ball.Acquire(nearest.BallControlAnchor))
                SetOwner(nearest);
        }

        private PlayerAgent FindBestTeammate(PlayerAgent passer, bool prioritiseForwardRun = false)
        {
            PlayerAgent best = null;
            float bestScore = float.MinValue;

            foreach (PlayerAgent candidate in squads.SpawnedPlayers)
            {
                if (candidate == null || candidate == passer || candidate.Team != passer.Team) continue;

                Vector3 offset = candidate.transform.position - passer.transform.position;
                offset.y = 0f;
                float distance = offset.magnitude;
                if (distance < 2f || distance > 32f) continue;

                float forwardScore = Vector3.Dot(passer.Forward, offset.normalized);
                float score = forwardScore * (prioritiseForwardRun ? 26f : 18f) - distance * 0.22f;
                if (prioritiseForwardRun && offset.magnitude < 5f) score -= 12f;
                if (score > bestScore)
                {
                    bestScore = score;
                    best = candidate;
                }
            }
            return best;
        }

        private void ReleaseOwner()
        {
            ball.Release();
            SetOwner(null);
        }

        private void SetOwner(PlayerAgent player)
        {
            if (CurrentOwner == player) return;
            CurrentOwner = player;
            PossessionChanged?.Invoke(player);
        }

        private void OnValidate()
        {
            controlRadius = Mathf.Max(0.2f, controlRadius);
        }
    }
}
