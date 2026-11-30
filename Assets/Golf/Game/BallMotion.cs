using System;

namespace Golf
{
    // Fixed-step motion in the horizontal X/Z plane, measured in metres.
    internal sealed class BallMotion
    {
        private readonly double deceleration, restitution;
        private double vx, vz;

        public bool Rolling => vx != 0 || vz != 0;
        public bool Holed { get; private set; }
        public double X { get; private set; }
        public double Z { get; private set; }

        public BallMotion(double deceleration, double restitution)
        {
            this.deceleration = deceleration;
            this.restitution = restitution;
        }

        public void PlaceOnTee()
        {
            X = Round.TeeX;
            Z = Round.TeeZ;
            vx = vz = 0;
            Holed = false;
        }

        public void Launch(double velocityX, double velocityZ)
        {
            vx = velocityX;
            vz = velocityZ;
        }

        public void Brake()
        {
            const double retainedSpeed = .35;
            vx *= retainedSpeed;
            vz *= retainedSpeed;
        }

        public void Step(bool bounceBall)
        {
            double speed = Math.Sqrt(vx * vx + vz * vz);
            if (speed == 0)
            {
                vx = vz = 0;
                return;
            }
            double endSpeed = Math.Max(0, speed - deceleration * Round.StepSeconds);
            double duration = Math.Min(Round.StepSeconds, speed / deceleration);
            double scale = duration * (1 + endSpeed / speed) / 2;
            double dx = vx * scale, dz = vz * scale;
            if (CrossesCup(dx, dz))
            {
                X = Round.CupX;
                Z = Round.CupZ;
                vx = vz = 0;
                Holed = true;
                return;
            }

            vx *= endSpeed / speed;
            vz *= endSpeed / speed;
            double rebound = bounceBall ? restitution + .82 * (1 - restitution) : restitution;
            X = Reflect(X + dx, Round.HalfWidth - Round.BallRadius, rebound, ref vx);
            Z = Reflect(Z + dz, Round.HalfLength - Round.BallRadius, rebound, ref vz);
        }

        private bool CrossesCup(double dx, double dz)
        {
            double toCupX = Round.CupX - X, toCupZ = Round.CupZ - Z;
            double lengthSquared = dx * dx + dz * dz;
            double t = lengthSquared > 0
                ? Math.Max(0, Math.Min(1, (toCupX * dx + toCupZ * dz) / lengthSquared))
                : 0;
            double missX = toCupX - t * dx, missZ = toCupZ - t * dz;
            double captureRadius = Round.CupRadius - Round.BallRadius * 0.4;
            return missX * missX + missZ * missZ <= captureRadius * captureRadius;
        }

        private static double Reflect(double position, double limit, double restitution, ref double velocity)
        {
            if (Math.Abs(position) <= limit) return position;
            double wall = Math.Sign(position) * limit;
            velocity *= -restitution;
            return wall - (position - wall) * restitution;
        }
    }
}
