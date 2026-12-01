using UnityEngine;
using Prysmatch.Ball;
using Prysmatch.Core;

namespace Prysmatch.Goals
{
    [RequireComponent(typeof(BoxCollider))]
    public sealed class GoalTrigger : MonoBehaviour
    {
        [SerializeField] private TeamSide defendingTeam;
        [SerializeField] private MatchManager match;
        [SerializeField] private BallGameplayController gameplay;
        [SerializeField] private Vector3 kickoffPosition;
        private bool locked;

        public void Configure(TeamSide defender, MatchManager manager, BallGameplayController ballGame, Vector3 restart)
        {
            defendingTeam = defender;
            match = manager;
            gameplay = ballGame;
            kickoffPosition = restart;
            BoxCollider trigger = GetComponent<BoxCollider>();
            trigger.isTrigger = true;
        }

        private void OnTriggerEnter(Collider other)
        {
            if (locked || match == null || gameplay == null) return;
            BallController ball = other.GetComponentInParent<BallController>();
            if (ball == null) return;
            locked = true;
            match.RegisterGoal(defendingTeam == TeamSide.Home ? TeamSide.Away : TeamSide.Home);
            gameplay.ForceRelease();
            gameplay.ResetToKickoff(kickoffPosition);
            Invoke(nameof(Unlock), 1.5f);
        }

        private void Unlock() => locked = false;
    }
}