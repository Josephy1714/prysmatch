using System.Collections.Generic;
using UnityEngine;
using Prysmatch.Core;
using Prysmatch.Formation;
using Prysmatch.Players;

namespace Prysmatch.Teams
{
    /// Spawns the 22 starting players from authored, rigged player prefabs.
    /// No primitive or capsule fallback is used: assign a real player prefab.
    public sealed class MatchSquadSpawner : MonoBehaviour
    {
        [Header("Team Data")]
        [SerializeField] private SquadDefinition homeSquad;
        [SerializeField] private SquadDefinition awaySquad;

        [Header("Player Asset")]
        [SerializeField] private PlayerAgent playerPrefab;

        [Header("Formation Anchors")]
        [SerializeField] private Transform homeAnchor;
        [SerializeField] private Transform awayAnchor;

        private readonly List<PlayerAgent> spawnedPlayers = new List<PlayerAgent>(22);
        private readonly HashSet<int> usedHomeSubstitutes = new HashSet<int>();
        private readonly HashSet<int> usedAwaySubstitutes = new HashSet<int>();
        private readonly HashSet<int> replacedHomeStarters = new HashSet<int>();
        private readonly HashSet<int> replacedAwayStarters = new HashSet<int>();

        public IReadOnlyList<PlayerAgent> SpawnedPlayers => spawnedPlayers;

        public void GenerateProceduralSquads(int seed)
        {
            homeSquad = ProceduralSquadFactory.Create("Nairobi Comets", seed);
            awaySquad = ProceduralSquadFactory.Create("Coastal United", unchecked(seed ^ 0x5A17C3));
        }

        public void ConfigureRuntime(SquadDefinition home, SquadDefinition away, PlayerAgent prefab,
            Transform homeFormationAnchor, Transform awayFormationAnchor)
        {
            homeSquad = home;
            awaySquad = away;
            playerPrefab = prefab;
            homeAnchor = homeFormationAnchor;
            awayAnchor = awayFormationAnchor;
        }
        public int HomeSubstitutionsUsed => usedHomeSubstitutes.Count;
        public int AwaySubstitutionsUsed => usedAwaySubstitutes.Count;

        public bool TrySpawnStartingXIs()
        {
            if (!ValidateSetup()) return false;

            ClearSpawnedPlayers();
            usedHomeSubstitutes.Clear();
            usedAwaySubstitutes.Clear();
            replacedHomeStarters.Clear();
            replacedAwayStarters.Clear();
            SpawnTeam(homeSquad, TeamSide.Home, homeAnchor, false);
            SpawnTeam(awaySquad, TeamSide.Away, awayAnchor, true);

            if (spawnedPlayers.Count != 22)
            {
                Debug.LogError($"PRYSMATCH: expected 22 starters, spawned {spawnedPlayers.Count}.", this);
                ClearSpawnedPlayers();
                return false;
            }

            return true;
        }

        private bool ValidateSetup()
        {
            if (playerPrefab == null || homeAnchor == null || awayAnchor == null ||
                homeSquad == null || awaySquad == null)
            {
                Debug.LogError("PRYSMATCH: assign both squads, the rigged PlayerAgent prefab and both formation anchors.", this);
                return false;
            }

            if (!homeSquad.Validate(out string homeError))
            {
                Debug.LogError(homeError, homeSquad);
                return false;
            }

            if (!awaySquad.Validate(out string awayError))
            {
                Debug.LogError(awayError, awaySquad);
                return false;
            }

            if (homeSquad == awaySquad)
            {
                Debug.LogError("PRYSMATCH: home and away must use separate SquadDefinition assets.", this);
                return false;
            }

            return true;
        }

        public bool TrySubstitute(TeamSide side, int outgoingShirtNumber, int incomingShirtNumber)
        {
            SquadDefinition squad = side == TeamSide.Home ? homeSquad : awaySquad;
            HashSet<int> usedSubs = side == TeamSide.Home ? usedHomeSubstitutes : usedAwaySubstitutes;
            HashSet<int> replacedStarters = side == TeamSide.Home ? replacedHomeStarters : replacedAwayStarters;

            if (squad == null || usedSubs.Count >= 5 || replacedStarters.Contains(outgoingShirtNumber) ||
                usedSubs.Contains(incomingShirtNumber))
                return false;

            PlayerAgent outgoing = spawnedPlayers.Find(p =>
                p != null && p.Team == side && p.ShirtNumber == outgoingShirtNumber);
            SquadPlayer incoming = System.Array.Find(squad.Players, p =>
                p != null && !p.isStarter && p.shirtNumber == incomingShirtNumber);

            if (outgoing == null || incoming == null || incoming.attributes == null)
                return false;

            int listIndex = spawnedPlayers.IndexOf(outgoing);
            Vector3 position = outgoing.transform.position;
            Quaternion rotation = outgoing.transform.rotation;
            Transform parent = outgoing.transform.parent;
            int slot = outgoing.FormationSlot;
            bool userControlled = outgoing.IsUserControlled;

            PlayerAgent replacement = Instantiate(playerPrefab, position, rotation, parent);
            replacement.Initialise(side, incoming.shirtNumber, userControlled, incoming.attributes);
            replacement.SetSquadIdentity(incoming.displayName, incoming.role);
            replacement.SetFormationSlot(slot);
            replacement.gameObject.SetActive(true);
            replacement.gameObject.name = $"{squad.TeamName}_{incoming.shirtNumber:00}_{incoming.displayName}";

            spawnedPlayers[listIndex] = replacement;
            usedSubs.Add(incomingShirtNumber);
            replacedStarters.Add(outgoingShirtNumber);
            Destroy(outgoing.gameObject);
            return true;
        }

        private void SpawnTeam(SquadDefinition squad, TeamSide side, Transform anchor, bool reverseDirection)
        {
            int formationIndex = 0;
            Quaternion direction = reverseDirection ? Quaternion.Euler(0f, 180f, 0f) : Quaternion.identity;

            foreach (SquadPlayer player in squad.Players)
            {
                if (!player.isStarter) continue;
                int slot = formationIndex++;
                Vector3 localPosition = Formation433.Positions[slot];
                localPosition = direction * localPosition;
                Vector3 worldPosition = anchor.TransformPoint(localPosition);

                PlayerAgent instance = Instantiate(playerPrefab, worldPosition,
                    anchor.rotation * direction, anchor);
                instance.Initialise(side, player.shirtNumber, false, player.attributes);
                instance.SetSquadIdentity(player.displayName, player.role);
                instance.SetFormationSlot(slot);
                instance.gameObject.SetActive(true);
                instance.gameObject.name = $"{squad.TeamName}_{player.shirtNumber:00}_{player.displayName}";
                spawnedPlayers.Add(instance);
            }
        }

        private void ClearSpawnedPlayers()
        {
            for (int i = spawnedPlayers.Count - 1; i >= 0; i--)
            {
                if (spawnedPlayers[i] != null) Destroy(spawnedPlayers[i].gameObject);
            }
            spawnedPlayers.Clear();
        }
    }
}
