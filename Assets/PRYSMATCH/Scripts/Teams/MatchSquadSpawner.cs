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

        [Header("Formation")]
        [SerializeField] private float pitchHalfLength = 52.5f;

        private readonly List<PlayerAgent> spawnedPlayers = new List<PlayerAgent>(22);

        public IReadOnlyList<PlayerAgent> SpawnedPlayers => spawnedPlayers;

        public bool TrySpawnStartingXIs()
        {
            if (!ValidateSetup()) return false;

            ClearSpawnedPlayers();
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

        private void OnValidate()
        {
            pitchHalfLength = Mathf.Max(35f, pitchHalfLength);
        }
    }
}
