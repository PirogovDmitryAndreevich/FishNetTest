using NUnit.Framework;
using UnityEngine;

namespace Dreams.Features.NpcFieldOfViewSensor.Tests
{
    public sealed class FieldOfViewRulesTests
    {
        private const float ViewAngle = 90f;

        private readonly FieldOfViewRules _rules = new(ViewAngle);

        [TestCase(0f, true)]
        [TestCase(30f, true)]
        [TestCase(45f, true)]
        [TestCase(60f, false)]
        [TestCase(90f, false)]
        [TestCase(180f, false)]
        public void WhenTargetHasAngle_ThenVisibilityMatchesViewAngle(
            float targetAngle, bool expected)
        {
            // Arrange
            Vector3 forward = Vector3.forward;
            Vector3 direction = Quaternion.Euler(0f, targetAngle, 0f) * forward;

            // Act
            bool isVisible = _rules.IsTargetInViewAngle(forward, direction);

            // Assert
            Assert.That(isVisible, Is.EqualTo(expected));
        }
    }
}