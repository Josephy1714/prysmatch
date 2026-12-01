using System;
using Prysmatch.Players;
using UnityEngine;

namespace Prysmatch.Teams
{
    /// <summary>Creates deterministic original 18-player squads and role-weighted attributes at runtime.</summary>
    public static class ProceduralSquadFactory
    {
        private static readonly PlayerRole[] StartingRoles =
        {
            PlayerRole.Goalkeeper, PlayerRole.LeftBack, PlayerRole.CentreBack, PlayerRole.CentreBack,
            PlayerRole.RightBack, PlayerRole.DefensiveMidfielder, PlayerRole.CentralMidfielder,
            PlayerRole.CentralMidfielder, PlayerRole.LeftWinger, PlayerRole.Striker, PlayerRole.RightWinger
        };

        private static readonly PlayerRole[] BenchRoles =
        {
            PlayerRole.Goalkeeper, PlayerRole.CentreBack, PlayerRole.LeftBack, PlayerRole.CentralMidfielder,
            PlayerRole.DefensiveMidfielder, PlayerRole.RightWinger, PlayerRole.Striker
        };

        private static readonly string[] FirstNames =
        {
            "Jay", "Joseph", "Lameck", "Scott", "Einstein", "Ernest", "Amari", "Kito", "Malik",
            "Tariq", "Noah", "Elias", "Amani", "Dylan", "Zuri", "Micah", "Theo", "Kelvin",
            "Andre", "Sam", "Niko", "David", "Rayan", "Leo", "Isaac", "Milan", "Khalid", "Ethan"
        };

        private static readonly string[] Surnames =
        {
            "Omondi", "Kamau", "Otieno", "Mwangi", "Barasa", "Njoroge", "Mensah", "Diallo",
            "Okafor", "Kiptoo", "Abdi", "Wekesa", "Musa", "Kariuki", "Banda", "Mutua",
            "Odhiambo", "Kimani", "Achieng", "Moraa", "Kibet", "Maina", "Ouma", "Ncube"
        };

        private static readonly string[] ClubNames =
        {
            "Nairobi Comets", "Coastal United", "Highlands Athletic", "Metro Rovers",
            "Savannah FC", "Lake City FC", "Red Valley", "Eastgate Sporting"
        };

        public static SquadDefinition Create(string teamName, int seed)
        {
            System.Random random = new System.Random(seed);
            SquadDefinition squad = ScriptableObject.CreateInstance<SquadDefinition>();
            squad.name = string.IsNullOrWhiteSpace(teamName)
                ? ClubNames[random.Next(ClubNames.Length)] : teamName;

            SquadPlayer[] roster = new SquadPlayer[18];
            for (int i = 0; i < roster.Length; i++)
            {
                PlayerRole role = i < 11 ? StartingRoles[i] : BenchRoles[i - 11];
                string first = FirstNames[(i + random.Next(FirstNames.Length)) % FirstNames.Length];
                string surname = Surnames[random.Next(Surnames.Length)];
                string displayName = first + " " + surname;
                PlayerAttributes attributes = CreateAttributes(displayName, role, random);
                roster[i] = new SquadPlayer
                {
                    displayName = displayName,
                    shirtNumber = i + 1,
                    role = role,
                    attributes = attributes,
                    isStarter = i < 11
                };
            }

            squad.ConfigureGenerated(squad.name, roster);
            return squad;
        }

        private static PlayerAttributes CreateAttributes(string displayName, PlayerRole role, System.Random random)
        {
            PlayerAttributes data = ScriptableObject.CreateInstance<PlayerAttributes>();
            data.name = displayName + "_Attributes";
            data.displayName = displayName;
            int baseline = 57 + random.Next(0, 24);
            data.overall = Mathf.Clamp(baseline + (role == PlayerRole.Goalkeeper ? 1 : 0), 45, 92);
            data.acceleration = Score(baseline, random, role == PlayerRole.CentreBack ? -4 : 3);
            data.sprintSpeed = Score(baseline, random, role == PlayerRole.Striker || role == PlayerRole.LeftWinger || role == PlayerRole.RightWinger ? 8 : 0);
            data.agility = Score(baseline, random, role == PlayerRole.CentreBack ? -2 : 6);
            data.balance = Score(baseline, random, 1);
            data.ballControl = Score(baseline, random, role == PlayerRole.Striker || role == PlayerRole.CentralMidfielder ? 6 : 0);
            data.passing = Score(baseline, random, role == PlayerRole.DefensiveMidfielder || role == PlayerRole.CentralMidfielder ? 10 : 0);
            data.shooting = Score(baseline, random, role == PlayerRole.Striker || role == PlayerRole.LeftWinger || role == PlayerRole.RightWinger ? 12 : -5);
            data.defending = Score(baseline, random, role == PlayerRole.CentreBack || role == PlayerRole.LeftBack || role == PlayerRole.RightBack ? 13 : -8);
            data.goalkeeping = Score(baseline, random, role == PlayerRole.Goalkeeper ? 34 : -42);
            return data;
        }

        private static int Score(int baseline, System.Random random, int roleBias)
        {
            return Mathf.Clamp(baseline + roleBias + random.Next(-12, 13), 1, 99);
        }
    }
}