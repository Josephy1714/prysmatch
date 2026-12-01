# Unity source foundation

This folder contains the first C# foundation for PRYSMATCH.

## Current source modules

- **Core:** team identity, match phase/clock flow including halftime and full-time, landscape-only mobile display defaults, plus a match-rules ledger for fouls, yellow/red cards, and free-kick/corner/throw-in/goal-kick/penalty restart awards.
- **Players:** data-driven player attributes, role identity, formation-slot tracking, CharacterController locomotion, plus a runtime procedural human-appearance generator. The generator creates deterministic player identities, varied body proportions, skin/hair/boot colours, face features and team-coloured kit meshes without primitive/capsule GameObjects. ProceduralSquadFactory creates two original 18-player rosters with role-weighted attributes, including the six requested fictional player names in its name pool. A first procedural gait driver swings generated arms and legs in response to PlayerAgent movement speed and sprint state. The runtime squad factory can supply complete 11-starter/7-substitute squad definitions, so no hand-authored player attribute assets are required for generated rosters. PlayerAgent adds this generated visual automatically when its prefab has no authored Renderer; existing authored models are preserved.
- **Ball:** Rigidbody football with controllable possession, release, ground passing, lofted passing, shooting toward assigned goal targets, goal-line detection, score registration and centre-spot kick-off reset.
- **Formation:** initial 4-3-3 local pitch positions.
- **Teams:** validated 18-player squad data (11 starters + 7 substitutes), a starting-XI spawner for 22 players, five-substitution limit logic, team-shape/first-defender-pressure AI, and basic goalkeeper lateral tracking/rush positioning.
- **Input:** UI-independent virtual joystick state and a match input router for camera-relative movement, sprint, jump, player switching, passing, lofted passing and shooting.

## Current milestone status

The code now has a data path for two 18-player squads and can spawn 22 starting players **when** valid squad assets, a rigged player prefab and formation anchors are assigned in a Unity scene. The tactical brain can move AI-controlled field players toward their shape targets and send the nearest outfield player to pressure the ball. BallGameplayController can claim a loose ball, attach it to a player's ball-control anchor, choose a teammate for a basic pass, play a lofted pass, or shoot toward an assigned goal target. MatchPlayerInputRouter routes joystick movement to the selected home player and exposes action methods for the touch HUD. GoalTrigger detects the ball crossing either goal line, registers the correct scoring side with MatchManager, and resets the ball to the centre spot. TeamTacticalBrain now includes basic goalkeeper tracking and rush positioning.

This is still a source foundation, not a playable match. The procedural generator is an initial original mesh-based visual system, not photorealistic scanned human art: it currently animates separate anatomical mesh sections with a procedural gait rather than a production deforming skeletal skinning rig or unified seamless body surface, and does not yet provide expressive facial animation, hair simulation, detailed texture maps, or polished football animation clips. The editor setup script automatically creates and registers a runtime match scene and exposes a batch-mode Android APK build entry point. The runtime match is still an early playable prototype rather than a complete commercial football game: advanced football decision AI, proper goalkeeper dive/catch/parry animations, automatic foul/offside detection, executable set-piece placement and restart animations, detailed stadium presentation, and a verified Android APK remain outstanding. The C# has not yet been compiled or tested in Unity. Android packaging requires a licensed Unity Editor with Android Build Support and a successful build; no APK is currently available.

## Scene setup still required

1. Open a Unity 6 URP project and merge this folder and `Packages/manifest.json`.
2. Create a pitch with dimensions approximately 105 x 68 Unity units.
3. Create a player prefab with a CharacterController and PlayerAgent. If the prefab has no Renderer, PlayerAgent automatically adds ProceduralPlayerAppearance to generate an original human-style visual at runtime. For authored models, add the appropriate skinned mesh, rig, Animator and compatible animation controller. Do not use primitive/capsule fallback characters.
4. Create a ball prefab with Rigidbody, SphereCollider and BallController.
5. Create two separate SquadDefinition assets with exactly 18 named players, unique shirt numbers, assigned PlayerAttributes and exactly 11 starters, or use ProceduralSquadFactory.Create(teamName, seed) to generate original rosters at runtime.
6. Add MatchSquadSpawner to a scene object; assign both squads, the rigged player prefab, and home/away formation anchors. Use TrySubstitute(team, outgoingShirtNumber, incomingShirtNumber) for a validated substitution (maximum five per side).
7. Add one TeamTacticalBrain for each side; assign the same spawner, ball transform, the correct team side and its formation anchor.
8. Add BallGameplayController; assign the ball, MatchSquadSpawner and both goal target transforms. Connect TryPass, TryLoftedPass and TryShoot to the future touch HUD.
9. Add a GoalTrigger with a BoxCollider set as a trigger behind each goal line. Set each trigger's defending team, MatchManager, BallGameplayController and centre-spot transform.
10. Add MatchManager and MatchRulesController; connect rule events to the referee, scoreboard and set-piece presentation.
11. Add MatchPlayerInputRouter and assign the squad spawner, joystick state, ball gameplay controller and gameplay camera. LandscapeDisplay enforces landscape at runtime; AndroidLandscapeDefaults applies landscape project settings in the Unity Editor.
12. Build the actual touch HUD and wire its buttons to MatchPlayerInputRouter actions.
13. Compile and validate the scene in Unity Editor, then profile and test on Android before calling this milestone playable.

## Asset and quality requirements

The repository intentionally does not include third-party player assets. The first procedural appearance generator creates original mesh-based body sections, facial features, skin/hair/boot colour variation and team kit at runtime. Its current geometry is a visual prototype; production-quality realism still requires refined topology, connected/skinned deformation, high-resolution texture maps, hair systems, facial animation and authored or procedurally generated motion. Any later third-party assets must have their licences checked and retained.
