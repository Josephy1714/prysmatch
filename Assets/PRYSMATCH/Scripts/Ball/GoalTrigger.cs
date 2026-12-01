using UnityEngine;
using Prysmatch.Core;

namespace Prysmatch.Ball
{
    /// Place this trigger volume inside each goal mouth, behind the goal line.
    /// DefendingTeam identifies the side whose goal this trigger protects.
    [RequireComponent(typeof(BoxCollider))]
    public sealed class GoalTrigger : MonoBehaviour
    {
        [SerializeField] private TeamSide defendingTeam;
        [SerializeField] private MatchManager matchManager;
        [SerializeField] private BallGameplayController ballGameplay;
        [SerializeField] private Transform centreSpot;
        [SerializeField, Min(0.1f)] private float restartDelay = 1.5f;

        private bool goalBeingProcessed;

        private void Reset()
        {
            BoxCollider trigger = GetComponent<BoxCollider>();
            trigger.isTrigger = true;
        }

        private void OnTriggerEnter(Collider other)
        {
            if (goalBeingProcessed || matchManager == null || ballGameplay == null) return;

            BallController enteredBall = other.GetComponentInParent<BallController>();
            if (enteredBall == null || enteredBall != ballGameplay.Ball) return;

            if (matchManager.Phase != MatchPhase.FirstHalf &&
                matchManager.Phase != MatchPhase.SecondHalf) return;

            goalBeingProcessed = true;
            TeamSide scoringTeam = defendingTeam == TeamSide.Home
                ? TeamSide.Away : TeamSide.Home;

            matchManager.RegisterGoal(scoringTeam);
            ballGameplay.ResetToKickoff(centreSpot != null
                ? centreSpot.position
                : Vector3.zero);

            Invoke(nameof(AllowNextGoal), restartDelay);
        }

        private void AllowNextGoal()
        {
            goalBeingProcessed = false;
        }

        private void OnValidate()
        {
            restartDelay = Mathf.Max(0.1f, restartDelay);
        }
    }
}