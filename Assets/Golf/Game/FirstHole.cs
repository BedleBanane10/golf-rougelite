using UnityEngine;
using UnityEngine.InputSystem;

namespace Golf
{
    public sealed class FirstHole : MonoBehaviour
    {
        [SerializeField] private Shader fairwayShader;
        [Header("Startwerte der Bahn")]
        [SerializeField, Min(1), Tooltip("Verfügbare Schläge pro Versuch.")]
        private int startingStrokes = Round.DefaultStrokes;
        [SerializeField, Min(.01f), Tooltip("Rollverzögerung in m/s².")]
        private float rollingDeceleration = Round.DefaultDeceleration;
        [SerializeField, Range(0, 1), Tooltip("Erhaltener Anteil der Geschwindigkeit senkrecht zur Bande.")]
        private float restitution = Round.DefaultRestitution;
        private Round round;
        private CourseView view;
        private CourseHud hud;
        private double pending;

        private void Awake()
        {
            round = new Round(startingStrokes, rollingDeceleration, restitution);
            view = new CourseView(transform, fairwayShader);
            hud = new CourseHud(transform, round, Confirm, RotateCamera);
            Application.targetFrameRate = 60;
        }

        private void Update()
        {
            HandleControls();
            // A suspended app resumes from the displayed lie without simulating the time away.
            if (round.State == Phase.Rolling)
            {
                pending += Mathf.Min(Time.deltaTime, .1f);
                while (pending >= Round.StepSeconds && round.State == Phase.Rolling)
                {
                    round.Step();
                    pending -= Round.StepSeconds;
                }
            }
            if (round.State != Phase.Rolling) pending = 0;
        }

        private void LateUpdate()
        {
            hud.Layout();
            hud.Refresh(round);
            view.Draw(round, hud.Viewport);
        }

        private void HandleControls()
        {
            var keys = Keyboard.current;
            var pad = Gamepad.current;
            if (round.State == Phase.ChoosingBuild)
            {
                if (keys?.digit1Key.wasPressedThisFrame == true || pad?.dpad.left.wasPressedThisFrame == true)
                    round.ChooseBuild(StartBuild.BounceBall);
                else if (keys?.digit2Key.wasPressedThisFrame == true || pad?.dpad.right.wasPressedThisFrame == true)
                    round.ChooseBuild(StartBuild.BrakeGlove);
                return;
            }

            if (keys?.bKey.wasPressedThisFrame == true || pad?.buttonWest.wasPressedThisFrame == true)
                round.TryBrake();

            if (round.State == Phase.Aiming)
            {
                Vector2 stick = pad != null ? pad.leftStick.ReadValue() : Vector2.zero;
                if (keys != null)
                {
                    if (keys.leftArrowKey.isPressed) stick.x -= 1;
                    if (keys.rightArrowKey.isPressed) stick.x += 1;
                    if (keys.upArrowKey.isPressed) stick.y += 1;
                    if (keys.downArrowKey.isPressed) stick.y -= 1;
                }
                if (stick.sqrMagnitude > 0)
                {
                    double angle = round.Angle + Mathf.Clamp(stick.x, -1, 1) * 75 * Time.deltaTime;
                    if (angle > 180) angle -= 360;
                    if (angle < -180) angle += 360;
                    round.Aim(angle, round.Power + Mathf.Clamp(stick.y, -1, 1) * .55 * Time.deltaTime);
                }
                if (keys?.qKey.wasPressedThisFrame == true || pad?.leftShoulder.wasPressedThisFrame == true)
                    RotateCamera(-15);
                if (keys?.eKey.wasPressedThisFrame == true || pad?.rightShoulder.wasPressedThisFrame == true)
                    RotateCamera(15);
            }

            if (keys?.spaceKey.wasPressedThisFrame == true || pad?.buttonSouth.wasPressedThisFrame == true)
                Confirm();
        }

        private void Confirm()
        {
            if (round.Finished)
            {
                round.Restart();
                view.ResetOrbit();
            }
            else round.Strike();
        }

        private void RotateCamera(float degrees)
        {
            if (round.State == Phase.Aiming) view.Orbit(degrees);
        }

        private void OnDestroy() => view?.Dispose();
    }
}
