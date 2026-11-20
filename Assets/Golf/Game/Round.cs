using System;

namespace Golf
{
    public enum Phase { Aiming, Rolling, Holed, OutOfStrokes }

    public sealed class Round
    {
        public const double HalfWidth = 3.6, HalfLength = 6.2;
        public const double TeeX = -1.8, TeeZ = -4.45, CupX = 1.55, CupZ = 4.25;
        public const double BallRadius = 0.135, CupRadius = 0.32;
        public const double StepSeconds = 1.0 / 100;
        public const int DefaultStrokes = 5;
        public const float DefaultDeceleration = 2.65f, DefaultRestitution = .78f;

        private readonly int startingStrokes;
        private readonly BallMotion ball;

        public Phase State
        {
            get
            {
                if (ball.Holed) return Phase.Holed;
                if (ball.Rolling) return Phase.Rolling;
                return Remaining == 0 ? Phase.OutOfStrokes : Phase.Aiming;
            }
        }

        public bool Finished => State == Phase.Holed || State == Phase.OutOfStrokes;
        public int Remaining { get; private set; }
        public int Strokes => startingStrokes - Remaining;
        public double X => ball.X;
        public double Z => ball.Z;
        public double Angle { get; private set; }
        public double Power { get; private set; }

        public Round(int startingStrokes = DefaultStrokes, double deceleration = DefaultDeceleration,
            double restitution = DefaultRestitution)
        {
            this.startingStrokes = Math.Max(1, startingStrokes);
            ball = new BallMotion(Math.Max(.01, deceleration), Math.Max(0, Math.Min(1, restitution)));
            Restart();
        }

        public void Restart()
        {
            ball.PlaceOnTee();
            Remaining = startingStrokes;
            Angle = 0;
            Power = 0.60;
        }

        public void Aim(double degrees, double power)
        {
            if (State != Phase.Aiming) return;
            Angle = Math.Max(-180, Math.Min(180, degrees));
            Power = Math.Max(0, Math.Min(1, power));
        }

        public void Strike()
        {
            if (State != Phase.Aiming || Power <= 0) return;
            double speed = 11 * Power;
            double radians = Angle * Math.PI / 180;
            ball.Launch(Math.Sin(radians) * speed, Math.Cos(radians) * speed);
            Remaining--;
        }

        public void Step()
        {
            if (ball.Rolling) ball.Step();
        }
    }
}
