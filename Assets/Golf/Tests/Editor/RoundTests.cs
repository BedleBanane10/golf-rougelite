using System;
using NUnit.Framework;

namespace Golf.Tests
{
    public class RoundTests
    {
        [Test]
        public void AdjustingAimAndPowerLeavesBallOnTee()
        {
            var r = new Round();
            r.Aim(45, .8);
            for (int i = 0; i < 100; i++) r.Step();
            Assert.That(r.Angle, Is.EqualTo(45));
            Assert.That(r.Power, Is.EqualTo(.8));
            Assert.That(r.Strokes, Is.Zero);
            Assert.That(r.X, Is.EqualTo(Round.TeeX));
            Assert.That(r.Z, Is.EqualTo(Round.TeeZ));
        }

        [Test]
        public void ZeroPowerRequiresAnotherAdjustment()
        {
            var r = new Round();
            r.Aim(0, -1);
            r.Strike();
            Assert.That(r.State, Is.EqualTo(Phase.Aiming));
            Assert.That(r.Strokes, Is.Zero);
        }

        [Test]
        public void RollingBallIgnoresAimAndRepeatedConfirmation()
        {
            var r = new Round();
            r.Aim(90, 1);
            r.Strike();
            r.Aim(-90, .1);
            r.Strike();
            Assert.That(r.Angle, Is.EqualTo(90));
            Assert.That(r.Power, Is.EqualTo(1));
            Assert.That(r.Strokes, Is.EqualTo(1));
            r.Step();
            Assert.That(r.X, Is.GreaterThan(Round.TeeX));
        }

        [Test]
        public void SideWallReflectsAndNextStrokeStartsAtRestingPosition()
        {
            var r = new Round();
            r.Aim(90, 1);
            r.Strike();
            bool returned = false;
            for (int i = 0; i < 800 && r.State == Phase.Rolling; i++)
            {
                double before = r.X;
                r.Step();
                Assert.That(Math.Abs(r.X), Is.LessThanOrEqualTo(Round.HalfWidth - Round.BallRadius));
                returned |= r.X < before;
            }
            Assert.That(returned, Is.True);
            Assert.That(r.State, Is.EqualTo(Phase.Aiming));
            double lie = r.X;
            r.Aim(0, .25);
            r.Strike();
            r.Step();
            Assert.That(r.X, Is.EqualTo(lie));
            Assert.That(r.Strokes, Is.EqualTo(2));
        }

        [Test]
        public void DirectPuttHolesOutAndRestartRestoresTee()
        {
            var r = new Round();
            double target = Math.Atan2(Round.CupX - r.X, Round.CupZ - r.Z) * 180 / Math.PI;
            r.Aim(target, .7);
            r.Strike();
            for (int i = 0; i < 800; i++) r.Step();
            Assert.That(r.State, Is.EqualTo(Phase.Holed));
            Assert.That(r.X, Is.EqualTo(Round.CupX));
            Assert.That(r.Z, Is.EqualTo(Round.CupZ));
            r.Strike();
            Assert.That(r.Strokes, Is.EqualTo(1));
            r.Restart();
            Assert.That(r.State, Is.EqualTo(Phase.Aiming));
            Assert.That(r.Strokes, Is.Zero);
            Assert.That(r.X, Is.EqualTo(Round.TeeX));
            Assert.That(r.Z, Is.EqualTo(Round.TeeZ));
            Assert.That(r.Angle, Is.Zero);
            Assert.That(r.Power, Is.EqualTo(.6));
        }

        [TestCase(21, 70)]
        [TestCase(42, 95)]
        public void DocumentedShotsReachCupUsingWholeSliderValues(int degrees, int percent)
        {
            var r = new Round();
            r.Aim(degrees, percent / 100.0);
            r.Strike();
            bool bounced = false;
            for (int i = 0; i < 800 && r.State == Phase.Rolling; i++)
            {
                double before = r.X;
                r.Step();
                if (r.State == Phase.Rolling && r.X < before) bounced = true;
            }
            Assert.That(r.State, Is.EqualTo(Phase.Holed));
            Assert.That(bounced, Is.EqualTo(degrees == 42));
        }

        [Test]
        public void HigherPowerTravelsFurther()
        {
            double Travel(double power)
            {
                var r = new Round();
                r.Aim(0, power);
                r.Strike();
                for (int i = 0; i < 600; i++) r.Step();
                Assert.That(r.State, Is.EqualTo(Phase.Aiming));
                return r.Z - Round.TeeZ;
            }
            Assert.That(Travel(.4), Is.GreaterThan(Travel(.2)));
        }
    }
}
