using System;
using UnityEngine;
using Prysmatch.Players;

namespace Prysmatch.Teams
{
    [Serializable]
    public sealed class SquadPlayer
    {
        public string displayName = "New Player";
        [Range(1, 99)] public int shirtNumber = 1;
        public PlayerRole role;
        public PlayerAttributes attributes;
        public bool isStarter;
    }

    [CreateAssetMenu(menuName = "PRYSMATCH/Team/Squad Definition", fileName = "SquadDefinition")]
    public sealed class SquadDefinition : ScriptableObject
    {
        [SerializeField] private string teamName = "New Club";
        [SerializeField] private SquadPlayer[] players = new SquadPlayer[18];

        public string TeamName => teamName;
        public SquadPlayer[] Players => players;

        public void ConfigureGenerated(string generatedTeamName, SquadPlayer[] generatedPlayers)
        {
            teamName = string.IsNullOrWhiteSpace(generatedTeamName) ? "Generated Club" : generatedTeamName;
            players = generatedPlayers ?? Array.Empty<SquadPlayer>();
        }

        public bool Validate(out string error)
        {
            if (players == null || players.Length != 18)
            {
                error = $"{teamName}: a match squad must contain exactly 18 players (11 starters and 7 substitutes).";
                return false;
            }

            int starters = 0;
            var shirtNumbers = new System.Collections.Generic.HashSet<int>();
            foreach (SquadPlayer player in players)
            {
                if (player == null || string.IsNullOrWhiteSpace(player.displayName))
                {
                    error = $"{teamName}: every squad entry needs a player name.";
                    return false;
                }

                if (player.shirtNumber < 1 || player.shirtNumber > 99 || !shirtNumbers.Add(player.shirtNumber))
                {
                    error = $"{teamName}: shirt numbers must be unique and between 1 and 99.";
                    return false;
                }

                if (player.isStarter) starters++;
                if (player.attributes == null)
                {
                    error = $"{teamName}: assign Player Attributes to {player.displayName}.";
                    return false;
                }
            }

            if (starters != 11)
            {
                error = $"{teamName}: mark exactly 11 players as starters; found {starters}.";
                return false;
            }

            error = null;
            return true;
        }
    }
}
