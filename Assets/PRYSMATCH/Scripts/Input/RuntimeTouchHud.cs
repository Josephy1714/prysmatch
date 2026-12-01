using UnityEngine;
using Prysmatch.Ball;
using Prysmatch.Core;
using Prysmatch.Teams;

namespace Prysmatch.Input
{
    /// <summary>Runtime landscape touch HUD for the first assembled match prototype.</summary>
    public sealed class RuntimeTouchHud : MonoBehaviour
    {
        private MatchPlayerInputRouter input;
        private VirtualJoystickState joystick;
        private MatchManager match;
        private MatchSquadSpawner squads;
        private BallGameplayController ballGame;
        private bool joystickHeld;
        private Vector2 joystickOrigin;
        private Vector2 joystickValue;
        private bool sprintHeld;
        private GUIStyle buttonStyle;
        private GUIStyle labelStyle;

        public void Configure(MatchPlayerInputRouter router, VirtualJoystickState stick,
            MatchManager manager, MatchSquadSpawner spawner, BallGameplayController gameplay)
        {
            input = router;
            joystick = stick;
            match = manager;
            squads = spawner;
            ballGame = gameplay;
        }

        private void Update()
        {
            if (joystick != null)
            {
                joystick.SetValue(joystickValue);
                joystick.SetSprint(sprintHeld);
            }
        }

        private void OnGUI()
        {
            if (input == null) return;
            EnsureStyles();
            float scale = Mathf.Clamp(Screen.height / 480f, 0.85f, 1.55f);
            float pad = 18f * scale;
            float stickSize = 148f * scale;
            Rect stickRect = new Rect(pad, Screen.height - stickSize - pad, stickSize, stickSize);
            HandleStick(stickRect);

            GUI.Box(stickRect, "MOVE");
            Vector2 centre = new Vector2(stickRect.x + stickRect.width * 0.5f, stickRect.y + stickRect.height * 0.5f);
            float knobSize = 48f * scale;
            Rect knob = new Rect(centre.x + joystickValue.x * 43f * scale - knobSize * 0.5f,
                centre.y - joystickValue.y * 43f * scale - knobSize * 0.5f, knobSize, knobSize);
            GUI.Box(knob, "");

            float buttonWidth = 82f * scale;
            float buttonHeight = 54f * scale;
            float right = Screen.width - pad;
            float bottom = Screen.height - pad;
            if (GUI.Button(new Rect(right - buttonWidth, bottom - buttonHeight, buttonWidth, buttonHeight), "SHOOT", buttonStyle))
                input.Shoot();
            if (GUI.Button(new Rect(right - buttonWidth * 2.12f, bottom - buttonHeight * 0.55f, buttonWidth, buttonHeight), "PASS", buttonStyle))
                input.Pass();
            if (GUI.Button(new Rect(right - buttonWidth, bottom - buttonHeight * 2.05f, buttonWidth, buttonHeight), "LOFT", buttonStyle))
                input.LoftedPass();
            if (GUI.Button(new Rect(right - buttonWidth * 2.12f, bottom - buttonHeight * 1.75f, buttonWidth, buttonHeight), "SWITCH", buttonStyle))
                input.SwitchPlayer();
            if (GUI.Button(new Rect(right - buttonWidth * 2.12f, bottom - buttonHeight * 2.75f, buttonWidth, buttonHeight), "JUMP", buttonStyle))
                input.Jump();
            if (GUI.Button(new Rect(right - buttonWidth, bottom - buttonHeight * 3.05f, buttonWidth, buttonHeight), "THROUGH", buttonStyle))
                input.ThroughPass();
            if (GUI.Button(new Rect(right - buttonWidth * 2.12f, bottom - buttonHeight * 3.65f, buttonWidth, buttonHeight), "TACKLE", buttonStyle))
                input.Tackle();

            sprintHeld = GUI.RepeatButton(new Rect(stickRect.x + stickRect.width + 12f * scale,
                bottom - buttonHeight, buttonWidth, buttonHeight), "SPRINT", buttonStyle);

            string score = match != null
                ? $"NCO {match.HomeGoals} - {match.AwayGoals} COA     {FormatClock(match.MatchMinutes)}"
                : "PRYSMATCH";
            GUI.Box(new Rect((Screen.width - 310f * scale) * 0.5f, pad, 310f * scale, 38f * scale), score, labelStyle);
            if (match != null && match.Phase == MatchPhase.HalfTime)
                GUI.Box(new Rect(Screen.width * 0.5f - 90f, Screen.height * 0.42f, 180f, 48f), "HALF TIME");
            if (match != null && match.Phase == MatchPhase.FullTime)
                GUI.Box(new Rect(Screen.width * 0.5f - 90f, Screen.height * 0.42f, 180f, 48f), "FULL TIME");
        }

        private void HandleStick(Rect area)
        {
            Event e = Event.current;
            Vector2 point = e.mousePosition;
            if (e.type == EventType.MouseDown && area.Contains(point))
            {
                joystickHeld = true;
                joystickOrigin = point;
                joystickValue = Vector2.zero;
                e.Use();
            }
            else if (e.type == EventType.MouseDrag && joystickHeld)
            {
                Vector2 delta = point - joystickOrigin;
                joystickValue = Vector2.ClampMagnitude(new Vector2(delta.x, -delta.y) / (area.width * 0.34f), 1f);
                e.Use();
            }
            else if (e.type == EventType.MouseUp && joystickHeld)
            {
                joystickHeld = false;
                joystickValue = Vector2.zero;
                e.Use();
            }
        }

        private void EnsureStyles()
        {
            if (buttonStyle != null) return;
            buttonStyle = new GUIStyle(GUI.skin.button)
            {
                fontSize = 15,
                fontStyle = FontStyle.Bold,
                alignment = TextAnchor.MiddleCenter
            };
            labelStyle = new GUIStyle(GUI.skin.box)
            {
                fontSize = 17,
                fontStyle = FontStyle.Bold,
                alignment = TextAnchor.MiddleCenter
            };
        }

        private static string FormatClock(float minutes)
        {
            int whole = Mathf.FloorToInt(minutes);
            int seconds = Mathf.FloorToInt((minutes - whole) * 60f);
            return $"{whole:00}:{seconds:00}";
        }
    }
}