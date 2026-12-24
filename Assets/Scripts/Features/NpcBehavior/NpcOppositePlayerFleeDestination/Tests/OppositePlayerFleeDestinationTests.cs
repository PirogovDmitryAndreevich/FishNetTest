using System.Collections.Generic;
using NUnit.Framework;
using UnityEngine;

namespace Dreams.Features.NpcOppositePlayerFleeDestination.Tests
{
    public sealed class OppositePlayerFleeDestinationTests
    {
        private const float FleeDistance = 5f;
        private const float PositionTolerance = 0.001f;
        private const float DiagonalFactor = 0.70710678f;

        private static readonly Vector3 NpcPosition = Vector3.zero;

        private OppositePlayerFleeDestination _provider;
        private FakeNavMeshDestinationValidator _destinationValidator;

        [SetUp]
        public void SetUp()
        {
            _destinationValidator = new FakeNavMeshDestinationValidator();

            _provider = new OppositePlayerFleeDestination(
                FleeDistance, _destinationValidator);
        }

        [Test]
        public void WhenThreatPositionsAreNull_ThenReturnsFalse()
        {
            // Arrange

            // Act
            bool result = _provider.TryGetDestination(
                NpcPosition, null, out Vector3 destination);

            // Assert
            Assert.That(result, Is.False);
            Assert.That(destination, Is.EqualTo(Vector3.zero));
        }

        [Test]
        public void WhenThreatPositionsAreEmpty_ThenReturnsFalse()
        {
            // Arrange
            List<Vector3> threatPositions = new();

            // Act
            bool result = _provider.TryGetDestination(
                NpcPosition, threatPositions, out Vector3 destination);

            // Assert
            Assert.That(result, Is.False);
            Assert.That(destination, Is.EqualTo(Vector3.zero));
        }

        [TestCase(0f, 10f, 0f, -5f)]
        [TestCase(0f, -10f, 0f, 5f)]
        [TestCase(10f, 0f, -5f, 0f)]
        [TestCase(-10f, 0f, 5f, 0f)]
        [TestCase(10f, 10f, -3.535534f, -3.535534f)]
        [TestCase(-10f, 10f, 3.535534f, -3.535534f)]
        [TestCase(10f, -10f, -3.535534f, 3.535534f)]
        [TestCase(-10f, -10f, 3.535534f, 3.535534f)]
        public void WhenSingleThreatIsOnOneSide_ThenChoosesOppositeDirection(
            float threatX, float threatZ,
            float expectedOffsetX, float expectedOffsetZ)
        {
            // Arrange
            List<Vector3> threatPositions = CreateThreatPositions(
                new Vector3(threatX, 0f, threatZ));

            Vector3 expectedDestination = new(
                expectedOffsetX, 0f, expectedOffsetZ);

            // Act
            bool result = _provider.TryGetDestination(
                NpcPosition, threatPositions, out Vector3 destination);

            // Assert
            Assert.That(result, Is.True);
            Assert.That(
                Vector3.Distance(destination, expectedDestination),
                Is.LessThan(PositionTolerance));
        }

        [Test]
        public void WhenThreatsAreOnOneSide_ThenChoosesSafestDirection()
        {
            // Arrange
            List<Vector3> threatPositions = CreateThreatPositions(
                new Vector3(0f, 0f, 10f),
                new Vector3(2f, 0f, 10f));

            Vector3 expectedDestination = new(0f, 0f, -FleeDistance);

            // Act
            bool result = _provider.TryGetDestination(
                NpcPosition, threatPositions, out Vector3 destination);

            // Assert
            Assert.That(result, Is.True);
            Assert.That(destination, Is.EqualTo(expectedDestination));
        }

        [Test]
        public void WhenThreatsAreOnDifferentSides_ThenChoosesDirectionAwayFromBoth()
        {
            // Arrange
            List<Vector3> threatPositions = CreateThreatPositions(
                new Vector3(0f, 0f, 10f),
                new Vector3(10f, 0f, 0f));

            Vector3 expectedDestination = new(
                -DiagonalFactor * FleeDistance,
                0f,
                -DiagonalFactor * FleeDistance);

            // Act
            bool result = _provider.TryGetDestination(
                NpcPosition, threatPositions, out Vector3 destination);

            // Assert
            Assert.That(result, Is.True);
            Assert.That(
                Vector3.Distance(destination, expectedDestination),
                Is.LessThan(PositionTolerance));
        }

        [Test]
        public void WhenThreatsSurroundNpc_ThenChoosesFirstBestDirection()
        {
            // Arrange
            List<Vector3> threatPositions = CreateThreatPositions(
                new Vector3(0f, 0f, 10f),
                new Vector3(10f, 0f, 0f),
                new Vector3(0f, 0f, -10f),
                new Vector3(-10f, 0f, 0f));

            Vector3 expectedDestination = new(
                DiagonalFactor * FleeDistance,
                0f,
                DiagonalFactor * FleeDistance);

            // Act
            bool result = _provider.TryGetDestination(
                NpcPosition, threatPositions, out Vector3 destination);

            // Assert
            Assert.That(result, Is.True);
            Assert.That(destination, Is.EqualTo(expectedDestination));
        }

        [Test]
        public void WhenThreatOrderChanges_ThenReturnsSameDestination()
        {
            // Arrange
            List<Vector3> firstThreatPositions = CreateThreatPositions(
                new Vector3(0f, 0f, 10f),
                new Vector3(10f, 0f, 0f));

            List<Vector3> secondThreatPositions = CreateThreatPositions(
                new Vector3(10f, 0f, 0f),
                new Vector3(0f, 0f, 10f));

            _provider.TryGetDestination(
                NpcPosition, firstThreatPositions, out Vector3 firstDestination);

            // Act
            bool result = _provider.TryGetDestination(
                NpcPosition, secondThreatPositions, out Vector3 secondDestination);

            // Assert
            Assert.That(result, Is.True);
            Assert.That(secondDestination, Is.EqualTo(firstDestination));
        }

        [Test]
        public void WhenThreatPositionsContainDuplicates_ThenReturnsSameDestination()
        {
            // Arrange
            List<Vector3> threatPositions = CreateThreatPositions(
                new Vector3(0f, 0f, 10f),
                new Vector3(0f, 0f, 10f),
                new Vector3(0f, 0f, 10f));

            Vector3 expectedDestination = new(0f, 0f, -FleeDistance);

            // Act
            bool result = _provider.TryGetDestination(
                NpcPosition, threatPositions, out Vector3 destination);

            // Assert
            Assert.That(result, Is.True);
            Assert.That(destination, Is.EqualTo(expectedDestination));
        }

        [Test]
        public void WhenThreatsAreSymmetricallyPositioned_ThenChoosesFirstBestDirection()
        {
            // Arrange
            List<Vector3> threatPositions = CreateThreatPositions(
                new Vector3(10f, 0f, 0f),
                new Vector3(-10f, 0f, 0f));

            Vector3 expectedDestination = new(0f, 0f, FleeDistance);

            // Act
            bool result = _provider.TryGetDestination(
                NpcPosition, threatPositions, out Vector3 destination);

            // Assert
            Assert.That(result, Is.True);
            Assert.That(destination, Is.EqualTo(expectedDestination));
        }

        [Test]
        public void WhenThreatPositionMatchesNpcPosition_ThenReturnsValidDestination()
        {
            // Arrange
            List<Vector3> threatPositions = CreateThreatPositions(NpcPosition);

            // Act
            bool result = _provider.TryGetDestination(
                NpcPosition, threatPositions, out Vector3 destination);

            // Assert
            Assert.That(result, Is.True);
            Assert.That(
                Vector3.Distance(destination, NpcPosition),
                Is.EqualTo(FleeDistance).Within(PositionTolerance));
        }

        [Test]
        public void WhenNpcIsAwayFromWorldOrigin_ThenCalculatesDestinationRelativeToNpc()
        {
            // Arrange
            Vector3 npcPosition = new(20f, 3f, 15f);

            List<Vector3> threatPositions = CreateThreatPositions(
                new Vector3(20f, 3f, 25f));

            Vector3 expectedDestination = new(
                npcPosition.x,
                npcPosition.y,
                npcPosition.z - FleeDistance);

            // Act
            bool result = _provider.TryGetDestination(
                npcPosition, threatPositions, out Vector3 destination);

            // Assert
            Assert.That(result, Is.True);
            Assert.That(destination, Is.EqualTo(expectedDestination));
        }

        [Test]
        public void WhenThreatsHaveDifferentHeights_ThenIgnoresVerticalDistance()
        {
            // Arrange
            List<Vector3> threatPositions = CreateThreatPositions(
                new Vector3(0f, 100f, 10f),
                new Vector3(10f, -100f, 0f));

            Vector3 expectedDestination = new(
                -DiagonalFactor * FleeDistance,
                0f,
                -DiagonalFactor * FleeDistance);

            // Act
            bool result = _provider.TryGetDestination(
                NpcPosition, threatPositions, out Vector3 destination);

            // Assert
            Assert.That(result, Is.True);
            Assert.That(
                Vector3.Distance(destination, expectedDestination),
                Is.LessThan(PositionTolerance));
        }

        [Test]
        public void WhenDestinationIsCalculated_ThenKeepsConfiguredFleeDistance()
        {
            // Arrange
            List<Vector3> threatPositions = CreateThreatPositions(
                new Vector3(0f, 0f, 10f),
                new Vector3(10f, 0f, 0f));

            // Act
            bool result = _provider.TryGetDestination(
                NpcPosition, threatPositions, out Vector3 destination);

            // Assert
            Assert.That(result, Is.True);
            Assert.That(
                Vector3.Distance(NpcPosition, destination),
                Is.EqualTo(FleeDistance).Within(PositionTolerance));
        }

        [Test]
        public void WhenAllDestinationsAreInvalid_ThenReturnsFalse()
        {
            // Arrange
            _destinationValidator.IsValid = false;

            List<Vector3> threatPositions = CreateThreatPositions(
                new Vector3(0f, 0f, 10f));

            // Act
            bool result = _provider.TryGetDestination(
                NpcPosition, threatPositions, out Vector3 destination);

            // Assert
            Assert.That(result, Is.False);
            Assert.That(destination, Is.EqualTo(Vector3.zero));
        }

        private List<Vector3> CreateThreatPositions(params Vector3[] positions)
        {
            return new List<Vector3>(positions);
        }
    }
}
