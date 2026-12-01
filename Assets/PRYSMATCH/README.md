# Unity source foundation

This folder contains the first C# foundation for PRYSMATCH.

## Current source modules

- Core: team identity and match phase/clock flow, including halftime and full-time.
- Players: data-driven player attributes and a CharacterController locomotion prototype with acceleration, turning, sprint and jump.
- Ball: Rigidbody-based football prototype with kick impulse, lift and spin.
- Formation: initial 4-3-3 local pitch positions.
- Input: UI-independent virtual joystick state for touch controls.

## Important status

These scripts are source foundations, not a complete playable match. The player controller is a locomotion prototype; it does not yet provide final animation assets, ball possession, passing/shooting input, opponent AI, referee logic, substitution UI or final character models. The 4-3-3 data is not yet connected to a full 22-player match scene.

## Scene setup still required

1. Create a Unity 6 URP project and merge this Assets/PRYSMATCH folder and Packages/manifest.json.
2. Add a pitch with dimensions approximately 105 x 68 Unity units.
3. Create a player prefab with a CharacterController and PlayerAgent.
4. Create a ball prefab with Rigidbody, SphereCollider and BallController.
5. Add MatchManager to a scene object.
6. Connect touch UI to VirtualJoystickState and PlayerAgent.SetMoveInput.
7. Validate compilation and gameplay in Unity Editor and on Android before calling this milestone playable.

The repository intentionally does not include generated or third-party player assets. Asset licences must be checked and retained before use.
