using System.Collections.Generic;
using NUnit.Framework;
using UnityEngine;

namespace Dreams.Features.NpcFieldOfViewSensor.Tests
{
    public sealed class FieldOfViewTests
    {
        private const int TargetLayer = 8;
        private const int ObstacleLayer = 9;
        private const float EyesHeight = 1.5f;

        private const float ViewRadius = 5f;
        private const float ViewAngle = 90f;

        private readonly List<GameObject> _createdObjects = new();

        [TearDown]
        public void TearDown()
        {
            foreach (GameObject gameObject in _createdObjects)
                Object.DestroyImmediate(gameObject);

            _createdObjects.Clear();
        }

        [TestCase(0f, 3f, true)]
        [TestCase(0f, 6f, false)]
        [TestCase(4f, 3f, false)]
        public void WhenTargetPositionChanges_ThenDetectionMatchesView(
            float x, float z, bool expected)
        {
            // Arrange
            GameObject owner = CreateOwner();
            CreateTarget(new Vector3(x, 0f, z));

            FieldOfView fieldOfView = CreateFieldOfView(owner);

            // Act
            bool isDetected = fieldOfView.TrySeeTargets();

            // Assert
            Assert.That(isDetected, Is.EqualTo(expected));
            Assert.That(fieldOfView.VisibleTargets.Count, Is.EqualTo(expected ? 1 : 0));
        }

        [Test]
        public void WhenObstacleIsBetweenOwnerAndTarget_ThenTargetIsNotDetected()
        {
            // Arrange
            GameObject owner = CreateOwner();
            CreateTarget(new Vector3(0f, 0f, 4f));
            CreateObstacle(new Vector3(0f, EyesHeight, 2f));

            FieldOfView fieldOfView = CreateFieldOfView(
                owner,
                1 << ObstacleLayer);

            // Act
            bool isDetected = fieldOfView.TrySeeTargets();

            // Assert
            Assert.That(isDetected, Is.False);
            Assert.That(fieldOfView.VisibleTargets, Is.Empty);
        }

        [Test]
        public void CoverAboveGroundBlocksSightFromEyeHeight()
        {
            var owner = CreateOwner();
            CreateTarget(new Vector3(0f, 0f, 4f)).GetComponent<SphereCollider>().center = Vector3.up;
            var obstacle = CreateObstacle(new Vector3(0f, 1.15f, 2f));
            obstacle.GetComponent<BoxCollider>().size = new Vector3(2f, 2f, 0.1f);
            Physics.SyncTransforms();

            var fieldOfView = new FieldOfView(owner.transform, ViewRadius, ViewAngle,
                1 << TargetLayer, 1 << ObstacleLayer, viewHeight: 1.25f);

            Assert.That(fieldOfView.TrySeeTargets(), Is.False);
            obstacle.SetActive(false);
            Physics.SyncTransforms();
            Assert.That(fieldOfView.TrySeeTargets(), Is.True);
        }

        [Test]
        public void WhenTargetBecomesInvisible_ThenPreviousTargetIsRemoved()
        {
            // Arrange
            GameObject owner = CreateOwner();
            GameObject target = CreateObstacle(new Vector3(0f, 0.75f, 2f));

            FieldOfView fieldOfView = CreateFieldOfView(owner);

            fieldOfView.TrySeeTargets();

            // Act
            target.transform.position = new Vector3(0f, 0f, ViewRadius + 1f);
            Physics.SyncTransforms();

            bool isDetected = fieldOfView.TrySeeTargets();

            // Assert
            Assert.That(isDetected, Is.False);
            Assert.That(fieldOfView.VisibleTargets, Is.Empty);
        }

        [Test]
        public void WhenVisibleTargetsAreCleared_ThenListIsEmpty()
        {
            // Arrange
            GameObject owner = CreateOwner();
            CreateTarget(new Vector3(0f, 0f, 3f));

            FieldOfView fieldOfView = CreateFieldOfView(owner);

            fieldOfView.TrySeeTargets();

            // Act
            fieldOfView.ClearVisibleTargets();

            // Assert
            Assert.That(fieldOfView.VisibleTargets, Is.Empty);
        }

        [TestCase(1.5f, true)]
        [TestCase(0f, true)]
        public void WhenTargetIsAtDifferentHeight_ThenDetectionMatchesView(
            float targetHeight, bool expected)
        {
            // Arrange
            GameObject owner = CreateOwner();
            CreateTarget(new Vector3(0f, targetHeight, 3f));

            FieldOfView fieldOfView = CreateFieldOfView(owner);

            // Act
            bool isDetected = fieldOfView.TrySeeTargets();

            // Assert
            Assert.That(isDetected, Is.EqualTo(expected));
        }

        [Test]
        public void WhenTargetIsWithinRadiusButOutsideViewAngle_ThenTargetIsNotDetected()
        {
            // Arrange
            GameObject owner = CreateOwner();
            CreateTarget(new Vector3(0f, -2f, 3f));

            FieldOfView fieldOfView = CreateFieldOfView(owner);

            // Act
            bool isDetected = fieldOfView.TrySeeTargets();

            // Assert
            Assert.That(isDetected, Is.False);
            Assert.That(fieldOfView.VisibleTargets, Is.Empty);
        }

        private GameObject CreateOwner()
        {
            GameObject owner = CreateGameObject("Npc");
            owner.transform.forward = Vector3.forward;

            return owner;
        }

        private GameObject CreateTarget(Vector3 position)
        {
            GameObject target = CreateGameObject("Target");

            target.layer = TargetLayer;
            target.transform.position = position;
            target.AddComponent<SphereCollider>();

            Physics.SyncTransforms();

            return target;
        }

        private GameObject CreateObstacle(Vector3 position)
        {
            GameObject obstacle = CreateGameObject("Obstacle");

            obstacle.layer = ObstacleLayer;
            obstacle.transform.position = position;

            BoxCollider collider = obstacle.AddComponent<BoxCollider>();
            collider.size = new Vector3(1f, 2f, 1f);

            Physics.SyncTransforms();

            return obstacle;
        }

        private FieldOfView CreateFieldOfView(
            GameObject owner, int obstacleMask = 0)
        {
            return new FieldOfView(
                owner.transform,
                ViewRadius,
                ViewAngle,
                1 << TargetLayer,
                obstacleMask,
                EyesHeight);
        }

        private GameObject CreateGameObject(string objectName)
        {
            GameObject gameObject = new(objectName);
            _createdObjects.Add(gameObject);

            return gameObject;
        }
    }
}