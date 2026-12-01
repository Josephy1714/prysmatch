using System.Collections.Generic;
using UnityEngine;
using Prysmatch.Players;

namespace Prysmatch.Core
{
    /// Match-official decision ledger and set-piece state.
    /// Decisions are currently called by gameplay/official AI; automatic foul and offside
    /// detection still requires collision, positioning and timing systems.
    public sealed class MatchRulesController : MonoBehaviour
    {
        [SerializeField] private MatchManager matchManager;
        [SerializeField, Min(1)] private int yellowCardsBeforeRed = 2;

        private readonly Dictionary<PlayerAgent, int> yellowCards =
            new Dictionary<PlayerAgent, int>();
        private readonly HashSet<PlayerAgent> sentOffPlayers =
            new HashSet<PlayerAgent>();

        public RestartType CurrentRestart { get; private set; }
        public TeamSide RestartTeam { get; private set; }
        public Vector3 RestartPosition { get; private set; }
        public int HomeFouls { get; private set; }
        public int AwayFouls { get; private set; }
        public int HomeYellowCards { get; private set; }
        public int AwayYellowCards { get; private set; }
        public int HomeRedCards { get; private set; }
        public int AwayRedCards { get; private set; }

        public event System.Action<RestartType, TeamSide, Vector3> RestartAwarded;
        public event System.Action<PlayerAgent, int> CardIssued;

        public bool AwardFoul(TeamSide fouledTeam, Vector3 position)
        {
            if (!MatchIsLive()) return false;

            if (fouledTeam == TeamSide.Home) AwayFouls++;
            else HomeFouls++;

            if (matchManager != null)
                matchManager.NotifyMatchEvent(MatchEventType.Foul);

            AwardRestart(RestartType.FreeKick, fouledTeam, position, MatchEventType.FreeKick);
            return true;
        }

        public bool AwardCorner(TeamSide attackingTeam, Vector3 position)
        {
            if (!MatchIsLive()) return false;
            AwardRestart(RestartType.Corner, attackingTeam, position, MatchEventType.Corner);
            return true;
        }

        public bool AwardThrowIn(TeamSide awardedTeam, Vector3 position)
        {
            if (!MatchIsLive()) return false;
            AwardRestart(RestartType.ThrowIn, awardedTeam, position, MatchEventType.ThrowIn);
            return true;
        }

        public bool AwardGoalKick(TeamSide defendingTeam, Vector3 position)
        {
            if (!MatchIsLive()) return false;
            AwardRestart(RestartType.GoalKick, defendingTeam, position, MatchEventType.GoalKick);
            return true;
        }

        public bool AwardPenalty(TeamSide attackingTeam, Vector3 spot)
        {
            if (!MatchIsLive()) return false;
            AwardRestart(RestartType.Penalty, attackingTeam, spot, MatchEventType.Penalty);
            return true;
        }

        public bool IssueYellowCard(PlayerAgent player)
        {
            if (!MatchIsLive() || player == null || sentOffPlayers.Contains(player)) return false;

            yellowCards.TryGetValue(player, out int count);
            count++;
            yellowCards[player] = count;

            if (player.Team == TeamSide.Home) HomeYellowCards++;
            else AwayYellowCards++;

            if (matchManager != null)
                matchManager.NotifyMatchEvent(MatchEventType.YellowCard);
            CardIssued?.Invoke(player, 1);

            if (count >= yellowCardsBeforeRed)
                IssueRedCardInternal(player);
            return true;
        }

        public bool IssueRedCard(PlayerAgent player)
        {
            if (!MatchIsLive() || player == null || sentOffPlayers.Contains(player)) return false;
            IssueRedCardInternal(player);
            return true;
        }

        public bool CompleteRestart()
        {
            if (CurrentRestart == RestartType.None || !MatchIsLive()) return false;
            CurrentRestart = RestartType.None;
            if (matchManager != null)
                matchManager.NotifyMatchEvent(MatchEventType.RestartTaken);
            return true;
        }

        public bool IsSentOff(PlayerAgent player)
        {
            return player != null && sentOffPlayers.Contains(player);
        }

        private void IssueRedCardInternal(PlayerAgent player)
        {
            sentOffPlayers.Add(player);
            if (player.Team == TeamSide.Home) HomeRedCards++;
            else AwayRedCards++;

            if (matchManager != null)
                matchManager.NotifyMatchEvent(MatchEventType.RedCard);
            CardIssued?.Invoke(player, 2);
            player.SetMoveInput(Vector2.zero, false);
            player.gameObject.SetActive(false);
        }

        private void AwardRestart(RestartType type, TeamSide team, Vector3 position,
            MatchEventType matchEvent)
        {
            CurrentRestart = type;
            RestartTeam = team;
            RestartPosition = position;
            if (matchManager != null)
                matchManager.NotifyMatchEvent(matchEvent);
            RestartAwarded?.Invoke(type, team, position);
        }

        private bool MatchIsLive()
        {
            return matchManager != null &&
                (matchManager.Phase == MatchPhase.FirstHalf ||
                 matchManager.Phase == MatchPhase.SecondHalf);
        }

        private void OnValidate()
        {
            yellowCardsBeforeRed = Mathf.Max(1, yellowCardsBeforeRed);
        }
    }
}