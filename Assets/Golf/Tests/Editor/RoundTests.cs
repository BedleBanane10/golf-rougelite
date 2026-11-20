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
            r.Aim(-90, .2);
            r.Aim(45, .8);
            for (int i = 0; i < 100; i++) r.Step();
            Assert.That(r.Angle, Is.EqualTo(45));
            Assert.That(r.Power, Is.EqualTo(.8));
            Assert.That(r.Strokes, Is.Zero);
            Assert.That(r.Remaining, Is.EqualTo(Round.DefaultStrokes));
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
            Assert.That(r.Remaining, Is.EqualTo(Round.DefaultStrokes));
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
            Assert.That(r.Remaining, Is.EqualTo(Round.DefaultStrokes - 1));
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
            Assert.That(r.Remaining, Is.EqualTo(Round.DefaultStrokes));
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

        [TestCase(21, .70, Phase.Holed)]
        [TestCase(0, .25, Phase.OutOfStrokes)]
        public void FinalStrokePlaysOutBeforeWinOrExhaustion(int aim, double power, Phase expected)
        {
            var r = new Round(startingStrokes: 1);
            r.Aim(aim, power);
            r.Strike();
            Assert.That(r.Remaining, Is.Zero);
            Assert.That(r.State, Is.EqualTo(Phase.Rolling));
            r.Step();
            r.Strike();
            Assert.That(r.Z, Is.GreaterThan(Round.TeeZ));
            Assert.That(r.Finished, Is.False);
            for (int i = 0; i < 800; i++) r.Step();
            Assert.That(r.State, Is.EqualTo(expected));
            Assert.That(r.Finished, Is.True);
            double finalZ = r.Z;
            r.Aim(90, 1);
            r.Strike();
            r.Step();
            Assert.That(r.State, Is.EqualTo(expected));
            Assert.That(r.Z, Is.EqualTo(finalZ));
            Assert.That(r.Remaining, Is.Zero);

            r.Restart();
            Assert.That(r.Remaining, Is.EqualTo(1));
            Assert.That(r.X, Is.EqualTo(Round.TeeX));
            Assert.That(r.Z, Is.EqualTo(Round.TeeZ));
            Assert.That(r.State, Is.EqualTo(Phase.Aiming));
            r.Strike();
            Assert.That(r.State, Is.EqualTo(Phase.Rolling));
        }

        [TestCase(1.5)]
        [TestCase(4.0)]
        public void ConfiguredFrictionDeterminesStoppingDistance(double deceleration)
        {
            var r = new Round(deceleration: deceleration);
            r.Aim(0, .20);
            r.Strike();
            for (int i = 0; i < 500; i++) r.Step();
            double expectedDistance = Math.Pow(11 * .20, 2) / (2 * deceleration);
            Assert.That(r.Z - Round.TeeZ, Is.EqualTo(expectedDistance).Within(.00001));
            Assert.That(r.State, Is.EqualTo(Phase.Aiming));
        }

        [TestCase(0.0)]
        [TestCase(0.5)]
        [TestCase(1.0)]
        public void EndWallReturnsConfiguredFractionOfSpeed(double restitution)
        {
            var r = new Round(deceleration: 2, restitution: restitution);
            r.Aim(0, .65);
            r.Strike();
            for (int i = 0; i < 600; i++) r.Step();
            double wall = Round.HalfLength - Round.BallRadius;
            double freeTravel = Math.Pow(11 * .65, 2) / 4;
            double beyondWall = freeTravel - (wall - Round.TeeZ);
            Assert.That(r.Z, Is.EqualTo(wall - beyondWall * restitution * restitution).Within(.05));
            Assert.That(r.State, Is.EqualTo(Phase.Aiming));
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
