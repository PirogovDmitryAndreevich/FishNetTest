using System.Collections.Generic;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.AI;

namespace Dreams.Features.NpcOppositePlayerFleeDestination.Tests
{
    public sealed class NavMeshDestinationValidatorTests
    {
        private const float SampleDistance = 1f;
        private const float IslandSize = 4f;
        private const float IslandHeight = 0.2f;
        private const float SecondIslandPosition = 10f;

        private NavMeshData _navMeshData;
        private NavMeshDataInstance _navMeshInstance;

        [SetUp]
        public void SetUp()
        {
            NavMeshBuildSettings settings =
                NavMesh.GetSettingsByID(0);

            var sources = new List<NavMeshBuildSource>
            {
                CreateIsland(Vector3.zero),
                CreateIsland(new Vector3(SecondIslandPosition, 0f, 0f))
            };

            var bounds = new Bounds(
                new Vector3(SecondIslandPosition / 2f, 0f, 0f),
                new Vector3(20f, 4f, 10f));

            _navMeshData = NavMeshBuilder.BuildNavMeshData(
                settings,
                sources,
                bounds,
                Vector3.zero,
                Quaternion.identity);

            _navMeshInstance = NavMesh.AddNavMeshData(_navMeshData);
        }

        [TearDown]
        public void TearDown()
        {
            _navMeshInstance.Remove();

            if (_navMeshData != null)
                Object.DestroyImmediate(_navMeshData);
        }

        [Test]
        public void WhenCandidateIsOnDisconnectedNavMeshIsland_ThenReturnsFalse()
        {
            // Arrange
            var validator = new NavMeshDestinationValidator(
                SampleDistance,
                NavMesh.AllAreas);

            Vector3 startPosition = Vector3.zero;

            Vector3 candidatePosition =
                new Vector3(SecondIslandPosition, 0f, 0f);

            // Act
            bool result = validator.TryGetValidDestination(
                startPosition,
                candidatePosition,
                out Vector3 validDestination);

            // Assert
            Assert.That(result, Is.False);
            Assert.That(validDestination, Is.EqualTo(Vector3.zero));
        }

        private static NavMeshBuildSource CreateIsland(Vector3 position)
        {
            return new NavMeshBuildSource
            {
                shape = NavMeshBuildSourceShape.Box,
                size = new Vector3(IslandSize, IslandHeight, IslandSize),
                transform = Matrix4x4.TRS(
                    position + Vector3.down * (IslandHeight / 2f),
                    Quaternion.identity,
                    Vector3.one),
                area = 0
            };
        }
    }
}