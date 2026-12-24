using System.Collections.Generic;
using NUnit.Framework;
using UnityEngine;

namespace Dreams.Platform.NpcAssetManagement.Tests
{
    public sealed class NpcAssetProviderTests
    {
        private const string PrefabPath = "Npc/Tests/NpcAssetProviderTestPrefab";

        private readonly List<GameObject> _createdObjects = new();

        private NpcAssetProvider _npcAssetProvider;

        [SetUp]
        public void SetUp()
        {
            _npcAssetProvider = new NpcAssetProvider();
        }

        [TearDown]
        public void TearDown()
        {
            foreach (GameObject gameObject in _createdObjects)
                Object.DestroyImmediate(gameObject);

            _createdObjects.Clear();
        }

        [Test]
        public void WhenInstantiateIsCalled_ThenPrefabInstanceIsCreatedAtPosition()
        {
            // Arrange
            Vector3 expectedPosition = new(3f, 0f, 5f);

            GameObject prefab =
                Resources.Load<GameObject>(PrefabPath);

            Assert.That(prefab, Is.Not.Null,
                $"Prefab was not found at Resources/{PrefabPath}");

            // Act
            GameObject instance =
                _npcAssetProvider.Instantiate(PrefabPath, expectedPosition);

            _createdObjects.Add(instance);

            // Assert
            Assert.That(instance, Is.Not.Null);
            Assert.That(instance, Is.Not.SameAs(prefab));
            Assert.That(instance.transform.position, Is.EqualTo(expectedPosition));

            Assert.That(
                Quaternion.Angle(instance.transform.rotation, Quaternion.identity),
                Is.LessThan(0.001f));
        }
    }
}
