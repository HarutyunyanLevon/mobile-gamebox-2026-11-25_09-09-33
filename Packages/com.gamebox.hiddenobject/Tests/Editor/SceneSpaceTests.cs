using NUnit.Framework;
using UnityEngine;

namespace Gamebox.HiddenObject.Tests
{
    public sealed class SceneSpaceTests
    {
        private const float Tolerance = 0.0001f;
        private const float SceneWidth = 1080f;
        private const float SceneHeight = 1920f;
        private const float WorldLeft = -2.8125f;
        private const float WorldBottom = -5f;
        private const float WorldWidth = 5.625f;
        private const float WorldHeight = 10f;
        private const float SampleX = 270f;
        private const float SampleY = 1440f;
        private const float ResizeFactor = 2f;

        private static readonly Rect SceneBounds = new Rect(0f, 0f, SceneWidth, SceneHeight);
        private static readonly Rect WorldBounds = new Rect(WorldLeft, WorldBottom, WorldWidth, WorldHeight);

        [Test]
        public void ToWorld_MapsSceneCornersToBackgroundCorners()
        {
            AssertNear(WorldBounds.min, SceneSpace.ToWorld(SceneBounds.min, SceneBounds, WorldBounds));
            AssertNear(WorldBounds.max, SceneSpace.ToWorld(SceneBounds.max, SceneBounds, WorldBounds));
        }

        [Test]
        public void ToWorld_MapsSceneCentreToBackgroundCentre()
        {
            AssertNear(WorldBounds.center, SceneSpace.ToWorld(SceneBounds.center, SceneBounds, WorldBounds));
        }

        // A wider or taller background (another screen fit) scales the item with it, so it keeps its spot on the art.
        [Test]
        public void ToWorld_KeepsRelativeSpotWhenBackgroundIsResized()
        {
            var scenePosition = new Vector2(SampleX, SampleY);
            var doubled = new Rect(WorldBounds.position * ResizeFactor, WorldBounds.size * ResizeFactor);

            Vector2 normal = Rect.PointToNormalized(WorldBounds, SceneSpace.ToWorld(scenePosition, SceneBounds, WorldBounds));
            Vector2 scaled = Rect.PointToNormalized(doubled, SceneSpace.ToWorld(scenePosition, SceneBounds, doubled));

            AssertNear(normal, scaled);
        }

        private static void AssertNear(Vector2 expected, Vector2 actual)
        {
            Assert.AreEqual(expected.x, actual.x, Tolerance);
            Assert.AreEqual(expected.y, actual.y, Tolerance);
        }
    }
}
