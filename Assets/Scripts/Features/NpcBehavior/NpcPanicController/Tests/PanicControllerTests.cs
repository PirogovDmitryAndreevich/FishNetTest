using NUnit.Framework;

namespace Dreams.Features.NpcPanicController.Tests
{
    public sealed class PanicControllerTests
    {
        private const float StartPanicLevel = 50f;
        private const float MinPanicLevel = 0f;
        private const float MaxPanicLevel = 100f;
        private const float PanicIncreaseRate = 10f;
        private const float PanicDecreaseRate = 20f;
        private const float PanicRecoveryLevel = 30f;

        private PanicController _panicController;

        [SetUp]
        public void SetUp()
        {
            _panicController = CreatePanicController();
        }

        [Test]
        public void WhenIncreasePanicIsCalled_ThenPanicLevelIncreasesWithDeltaTime()
        {
            // Arrange
            const float deltaTime = 2f;

            // Act
            _panicController.IncreasePanic(deltaTime);

            // Assert
            Assert.That(_panicController.PanicLevel, Is.EqualTo(70f));
        }

        [Test]
        public void WhenDecreasePanicIsCalled_ThenPanicLevelDecreasesWithDeltaTime()
        {
            // Arrange
            const float deltaTime = 1f;

            // Act
            _panicController.DecreasePanic(deltaTime);

            // Assert
            Assert.That(_panicController.PanicLevel, Is.EqualTo(30f));
        }

        [Test]
        public void WhenPanicLevelReachesMaximum_ThenDoesNotExceedMaximum()
        {
            // Arrange
            const float deltaTime = 10f;

            // Act
            _panicController.IncreasePanic(deltaTime);

            // Assert
            Assert.That(_panicController.PanicLevel, Is.EqualTo(MaxPanicLevel));
        }

        [Test]
        public void WhenPanicLevelReachesMinimum_ThenDoesNotDropBelowMinimum()
        {
            // Arrange
            const float deltaTime = 10f;

            // Act
            _panicController.DecreasePanic(deltaTime);

            // Assert
            Assert.That(_panicController.PanicLevel, Is.EqualTo(MinPanicLevel));
        }

        [Test]
        public void WhenPanicLevelReachesMaximum_ThenIsPanickedBecomesTrue()
        {
            // Arrange
            const float deltaTime = 5f;

            // Act
            _panicController.IncreasePanic(deltaTime);

            // Assert
            Assert.That(_panicController.IsPanicked, Is.True);
        }

        [Test]
        public void WhenPanicLevelReachesRecoveryLevel_ThenIsPanickedBecomesFalse()
        {
            // Arrange
            const float deltaTime = 3.5f;

            _panicController = CreatePanicController(MaxPanicLevel);

            _panicController.DecreasePanic(deltaTime);

            // Assert
            Assert.That(
                _panicController.PanicLevel,
                Is.EqualTo(PanicRecoveryLevel));

            Assert.That(_panicController.IsPanicked, Is.False);
        }

        [Test]
        public void WhenPanicControllerStartsAtMaximum_ThenIsPanickedIsTrue()
        {
            // Arrange
            _panicController = CreatePanicController(MaxPanicLevel);

            // Act
            bool isPanicked = _panicController.IsPanicked;

            // Assert
            Assert.That(isPanicked, Is.True);
        }

        private PanicController CreatePanicController(
            float startPanicLevel = StartPanicLevel)
        {
            return new PanicController(
                startPanicLevel,
                MinPanicLevel,
                MaxPanicLevel,
                PanicIncreaseRate,
                PanicDecreaseRate,
                PanicRecoveryLevel);
        }
    }
}
