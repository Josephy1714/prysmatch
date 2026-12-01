using UnityEngine;
using Prysmatch.Ball;
using Prysmatch.Core;
using Prysmatch.Goals;
using Prysmatch.Input;
using Prysmatch.Players;
using Prysmatch.Teams;

namespace Prysmatch
{
    /// <summary>
    /// Code-only first-match assembly. Add this component to an otherwise empty scene.
    /// It creates a pitch, goals, ball, two generated squads, camera, AI and touch HUD.
    /// </summary>
    public sealed class RuntimeMatchBootstrap : MonoBehaviour
    {
        [SerializeField] private int matchSeed = 20261201;
        [SerializeField] private bool buildOnAwake = true;

        private void Awake()
        {
            if (buildOnAwake) BuildMatch();
        }

        [ContextMenu("Build PRYSMATCH Runtime Match")]
        public void BuildMatch()
        {
            if (FindObjectOfType<MatchSquadSpawner>() != null) return;

            CreateLighting();
            CreatePitch();

            Transform homeAnchor = CreateAnchor("HomeFormationAnchor", Vector3.zero, Quaternion.identity);
            Transform awayAnchor = CreateAnchor("AwayFormationAnchor", Vector3.zero, Quaternion.identity);

            MatchManager match = new GameObject("MatchManager").AddComponent<MatchManager>();
            match.name = "PRYSMATCH Match Manager";

            BallController ball = CreateBall();
            Transform homeGoal = CreateAnchor("HomeGoalTarget", new Vector3(0f, 0.2f, -51f), Quaternion.identity);
            Transform awayGoal = CreateAnchor("AwayGoalTarget", new Vector3(0f, 0.2f, 51f), Quaternion.identity);

            MatchSquadSpawner squads = new GameObject("MatchSquadSpawner").AddComponent<MatchSquadSpawner>();
            PlayerAgent playerTemplate = CreatePlayerTemplate();
            SquadDefinition homeSquad = ProceduralSquadFactory.Create("Nairobi Comets", matchSeed);
            SquadDefinition awaySquad = ProceduralSquadFactory.Create("Coastal United", unchecked(matchSeed ^ 0x5A17C3));
            squads.ConfigureRuntime(homeSquad, awaySquad, playerTemplate, homeAnchor, awayAnchor);
            if (!squads.TrySpawnStartingXIs())
                Debug.LogError("PRYSMATCH: initial 22-player spawn failed.", squads);

            BallGameplayController ballGame = new GameObject("BallGameplayController").AddComponent<BallGameplayController>();
            ballGame.ConfigureRuntime(ball, squads, homeGoal, awayGoal);

            CreateGoal("HomeGoalLine", TeamSide.Home, match, ballGame, new Vector3(0f, 0.2f, 0f),
                new Vector3(0f, 1.1f, -51.5f));
            CreateGoal("AwayGoalLine", TeamSide.Away, match, ballGame, new Vector3(0f, 0.2f, 0f),
                new Vector3(0f, 1.1f, 51.5f));

            TeamTacticalBrain homeAI = new GameObject("HomeTeamAI").AddComponent<TeamTacticalBrain>();
            homeAI.ConfigureRuntime(TeamSide.Home, squads, homeAnchor, ball.transform, ballGame, awayGoal);
            TeamTacticalBrain awayAI = new GameObject("AwayTeamAI").AddComponent<TeamTacticalBrain>();
            awayAI.ConfigureRuntime(TeamSide.Away, squads, awayAnchor, ball.transform, ballGame, homeGoal);

            Camera camera = CreateCamera();
            VirtualJoystickState joystick = new GameObject("VirtualJoystickState").AddComponent<VirtualJoystickState>();
            MatchPlayerInputRouter input = new GameObject("MatchPlayerInputRouter").AddComponent<MatchPlayerInputRouter>();
            input.ConfigureRuntime(squads, joystick, ballGame, camera.transform);
            RuntimeTouchHud hud = new GameObject("RuntimeTouchHUD").AddComponent<RuntimeTouchHud>();
            hud.Configure(input, joystick, match, squads, ballGame);

            Debug.Log("PRYSMATCH: runtime match assembled. Procedural 18-player squads and 22 starters created.");
        }

        private void CreateLighting()
        {
            RenderSettings.ambientLight = new Color(0.55f, 0.59f, 0.66f);
            GameObject lightObject = new GameObject("StadiumSun");
            Light sun = lightObject.AddComponent<Light>();
            sun.type = LightType.Directional;
            sun.intensity = 1.15f;
            lightObject.transform.rotation = Quaternion.Euler(48f, -32f, 0f);
        }

        private void CreatePitch()
        {
            GameObject ground = GameObject.CreatePrimitive(PrimitiveType.Plane);
            ground.name = "Pitch";
            ground.transform.position = new Vector3(0f, -0.08f, 0f);
            ground.transform.localScale = new Vector3(7f, 1f, 10.5f);
            ground.GetComponent<Renderer>().material.color = new Color(0.10f, 0.34f, 0.16f);

            CreateLine("HalfwayLine", new Vector3(0f, 0.015f, 0f), new Vector3(68f, 0.025f, 0.12f));
            CreateLine("LeftTouchline", new Vector3(-34f, 0.015f, 0f), new Vector3(0.12f, 0.025f, 105f));
            CreateLine("RightTouchline", new Vector3(34f, 0.015f, 0f), new Vector3(0.12f, 0.025f, 105f));
            CreateLine("TopGoalLine", new Vector3(0f, 0.015f, 52.5f), new Vector3(68f, 0.025f, 0.12f));
            CreateLine("BottomGoalLine", new Vector3(0f, 0.015f, -52.5f), new Vector3(68f, 0.025f, 0.12f));
            CreateLine("CentreCircleApprox", new Vector3(0f, 0.02f, 0f), new Vector3(18f, 0.025f, 0.12f));
            CreateGoalFrame("HomeGoalFrame", -52.5f);
            CreateGoalFrame("AwayGoalFrame", 52.5f);
        }

        private void CreateLine(string objectName, Vector3 position, Vector3 scale)
        {
            GameObject line = GameObject.CreatePrimitive(PrimitiveType.Cube);
            line.name = objectName;
            line.transform.position = position;
            line.transform.localScale = scale;
            line.GetComponent<Renderer>().material.color = Color.white;
            Collider collider = line.GetComponent<Collider>();
            if (collider != null) Destroy(collider);
        }

        private void CreateGoalFrame(string objectName, float z)
        {
            CreateLine(objectName + "_Crossbar", new Vector3(0f, 2.45f, z), new Vector3(7.4f, 0.12f, 0.12f));
            CreateLine(objectName + "_LeftPost", new Vector3(-3.65f, 1.2f, z), new Vector3(0.12f, 2.5f, 0.12f));
            CreateLine(objectName + "_RightPost", new Vector3(3.65f, 1.2f, z), new Vector3(0.12f, 2.5f, 0.12f));
        }

        private Transform CreateAnchor(string objectName, Vector3 position, Quaternion rotation)
        {
            GameObject anchor = new GameObject(objectName);
            anchor.transform.SetPositionAndRotation(position, rotation);
            return anchor.transform;
        }

        private BallController CreateBall()
        {
            GameObject ballObject = GameObject.CreatePrimitive(PrimitiveType.Sphere);
            ballObject.name = "MatchBall";
            ballObject.transform.position = new Vector3(0f, 0.22f, 0f);
            ballObject.transform.localScale = Vector3.one * 0.44f;
            SphereCollider sphere = ballObject.GetComponent<SphereCollider>();
            Rigidbody body = ballObject.AddComponent<Rigidbody>();
            body.mass = 0.43f;
            BallController controller = ballObject.AddComponent<BallController>();
            ballObject.GetComponent<Renderer>().material.color = Color.white;
            return controller;
        }

        private PlayerAgent CreatePlayerTemplate()
        {
            GameObject template = new GameObject("InactiveGeneratedPlayerTemplate");
            CharacterController character = template.AddComponent<CharacterController>();
            character.height = 1.82f;
            character.radius = 0.27f;
            character.center = new Vector3(0f, 0.91f, 0f);
            PlayerAgent agent = template.AddComponent<PlayerAgent>();
            template.SetActive(false);
            return agent;
        }

        private void CreateGoal(string objectName, TeamSide defendingTeam, MatchManager match,
            BallGameplayController ballGame, Vector3 restart, Vector3 position)
        {
            GameObject goal = new GameObject(objectName);
            goal.transform.position = position;
            BoxCollider trigger = goal.AddComponent<BoxCollider>();
            trigger.size = new Vector3(7.2f, 2.5f, 1.2f);
            trigger.isTrigger = true;
            GoalTrigger goalTrigger = goal.AddComponent<GoalTrigger>();
            goalTrigger.Configure(defendingTeam, match, ballGame, restart);
        }

        private Camera CreateCamera()
        {
            GameObject cameraObject = new GameObject("BroadcastCamera");
            Camera camera = cameraObject.AddComponent<Camera>();
            camera.fieldOfView = 52f;
            cameraObject.transform.position = new Vector3(0f, 42f, -47f);
            cameraObject.transform.LookAt(new Vector3(0f, 0f, 3f));
            cameraObject.tag = "MainCamera";
            return camera;
        }
    }
}