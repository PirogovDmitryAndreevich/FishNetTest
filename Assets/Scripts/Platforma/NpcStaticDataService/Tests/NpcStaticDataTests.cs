using NUnit.Framework;
using UnityEngine;

namespace Dreams.Platform.NpcStaticDataService.Tests
{
    public sealed class NpcStaticDataTests
    {
        private NpcStaticData _npcStaticData;

        [SetUp]
        public void SetUp()
        {
            _npcStaticData = new NpcStaticData();
        }

        [Test]
        public void WhenServiceIsCreated_ThenConfigIsNotLoaded()
        {
            // Act
            NpcGameConfig config = _npcStaticData.GetNpcGameConfig();

            // Assert
            Assert.That(config, Is.Null);
        }

        [Test]
        public void WhenLoadIsCalled_ThenConfigIsLoadedFromResources()
        {
            // Arrange
            NpcGameConfig expectedConfig =
                Resources.Load<NpcGameConfig>(ConfigPaths.NpcGameConfigPath);

            Assert.That(expectedConfig, Is.Not.Null,
                $"NpcGameConfig was not found at Resources/{ConfigPaths.NpcGameConfigPath}");

            // Act
            _npcStaticData.Load();

            NpcGameConfig actualConfig =
                _npcStaticData.GetNpcGameConfig();

            // Assert
            Assert.That(actualConfig, Is.SameAs(expectedConfig));
        }
    }
}
