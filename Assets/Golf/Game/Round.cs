using System;

namespace Golf
{
    public enum Phase { Aiming, Rolling, Holed }

    // Metres in the horizontal X/Z plane. Rendering and input share this one course.
    public sealed class Round
    {
        public const double HalfWidth = 3.6, HalfLength = 6.2;
        public const double TeeX = -1.8, TeeZ = -4.45, CupX = 1.55, CupZ = 4.25;
        public const double BallRadius = 0.135, CupRadius = 0.32;
        public const double StepSeconds = 1.0 / 100;
        private const double RollingDeceleration = 2.65, Restitution = 0.78;
        private double vx, vz;

        public Phase State { get; private set; }
        public int Strokes { get; private set; }
        public double X { get; private set; }
        public double Z { get; private set; }
        public double Angle { get; private set; }
        public double Power { get; private set; }

        public Round() => Restart();

        public void Restart()
        {
            State = Phase.Aiming;
            Strokes = 0;
            X = TeeX;
            Z = TeeZ;
            vx = vz = 0;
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
            vx = Math.Sin(radians) * speed;
            vz = Math.Cos(radians) * speed;
            Strokes++;
            State = Phase.Rolling;
        }

        public void Step()
        {
            if (State != Phase.Rolling) return;
            double speed = Math.Sqrt(vx * vx + vz * vz);
            double endSpeed = Math.Max(0, speed - RollingDeceleration * StepSeconds);
            double duration = Math.Min(StepSeconds, speed / RollingDeceleration);
            double scale = duration * (speed + endSpeed) / (2 * speed);
            double dx = vx * scale, dz = vz * scale;
            if (CrossesCup(dx, dz))
            {
                X = CupX;
                Z = CupZ;
                vx = vz = 0;
                State = Phase.Holed;
                return;
            }

            vx *= endSpeed / speed;
            vz *= endSpeed / speed;
            X = Reflect(X + dx, HalfWidth - BallRadius, ref vx);
            Z = Reflect(Z + dz, HalfLength - BallRadius, ref vz);
            if (endSpeed == 0) State = Phase.Aiming;
        }

        private bool CrossesCup(double dx, double dz)
        {
            double toCupX = CupX - X, toCupZ = CupZ - Z;
            double lengthSquared = dx * dx + dz * dz;
            double t = lengthSquared > 0
                ? Math.Max(0, Math.Min(1, (toCupX * dx + toCupZ * dz) / lengthSquared))
                : 0;
            double missX = toCupX - t * dx, missZ = toCupZ - t * dz;
            double captureRadius = CupRadius - BallRadius * 0.4;
            return missX * missX + missZ * missZ <= captureRadius * captureRadius;
        }

        private static double Reflect(double position, double limit, ref double velocity)
        {
            if (Math.Abs(position) <= limit) return position;
            double wall = Math.Sign(position) * limit;
            velocity *= -Restitution;
            return wall - (position - wall) * Restitution;
        }
    }
}
