using System;
using UnityEngine;

namespace Prysmatch.Core
{
    /// Match flow authority. Clock values are match minutes, not wall-clock minutes.
    public sealed class MatchManager : MonoBehaviour
    {
        [SerializeField, Min(1f)] private float halfLengthMatchMinutes = 6f;
        [SerializeField, Min(0f)] private float halftimeDurationSeconds = 8f;
        [SerializeField] private bool startOnPlay = true;

        public MatchPhase Phase { get; private set; } = MatchPhase.PreMatch;
        public int HomeGoals { get; private set; }
        public int AwayGoals { get; private set; }
        public float MatchMinutes { get; private set; }
        public event Action<MatchPhase> PhaseChanged;
        public event Action<int, int> ScoreChanged;
        public event Action<float> ClockChanged;
        public event Action<MatchEventType> MatchEvent;

        private float halftimeTimer;
        private MatchPhase phaseBeforePause;

        private void Start()
        {
            if (startOnPlay) StartFirstHalf();
        }

        private void Update()
        {
            if (Phase == MatchPhase.HalfTime)
            {
                halftimeTimer -= Time.deltaTime;
                if (halftimeTimer <= 0f) StartSecondHalf();
                return;
            }
            if (Phase != MatchPhase.FirstHalf && Phase != MatchPhase.SecondHalf) return;

            MatchMinutes += Time.deltaTime / 60f;
            ClockChanged?.Invoke(MatchMinutes);
            float elapsedThisHalf = Phase == MatchPhase.FirstHalf
                ? MatchMinutes : MatchMinutes - halfLengthMatchMinutes;

            if (elapsedThisHalf >= halfLengthMatchMinutes)
            {
                if (Phase == MatchPhase.FirstHalf) BeginHalfTime();
                else FinishMatch();
            }
        }

        public void StartFirstHalf()
        {
            HomeGoals = 0;
            AwayGoals = 0;
            MatchMinutes = 0f;
            ScoreChanged?.Invoke(HomeGoals, AwayGoals);
            SetPhase(MatchPhase.FirstHalf);
            MatchEvent?.Invoke(MatchEventType.KickOff);
        }

        public void NotifyMatchEvent(MatchEventType matchEvent)
        {
            MatchEvent?.Invoke(matchEvent);
        }

        public void RegisterGoal(TeamSide scoringTeam)
        {
            if (Phase != MatchPhase.FirstHalf && Phase != MatchPhase.SecondHalf) return;
            if (scoringTeam == TeamSide.Home) HomeGoals++;
            else AwayGoals++;
            ScoreChanged?.Invoke(HomeGoals, AwayGoals);
            MatchEvent?.Invoke(MatchEventType.Goal);
        }

        public void PauseMatch()
        {
            if (Phase == MatchPhase.Paused || Phase == MatchPhase.FullTime) return;
            phaseBeforePause = Phase;
            SetPhase(MatchPhase.Paused);
        }

        public void ResumeMatch()
        {
            if (Phase != MatchPhase.Paused) return;
            SetPhase(phaseBeforePause);
        }

        private void BeginHalfTime()
        {
            SetPhase(MatchPhase.HalfTime);
            halftimeTimer = halftimeDurationSeconds;
            MatchEvent?.Invoke(MatchEventType.HalfTime);
        }

        private void StartSecondHalf()
        {
            SetPhase(MatchPhase.SecondHalf);
            MatchEvent?.Invoke(MatchEventType.SecondHalfKickOff);
        }

        private void FinishMatch()
        {
            SetPhase(MatchPhase.FullTime);
            MatchEvent?.Invoke(MatchEventType.FullTime);
        }

        private void SetPhase(MatchPhase next)
        {
            Phase = next;
            PhaseChanged?.Invoke(next);
        }
    }
}
