using UnityEngine;

namespace Gamebox.HiddenObject
{
    // Level positions are authored relative to the background, so screen size and aspect ratio never move an item.
    // DESIGN-Q: item positions use scene space (sceneBounds units), not screen pixels.
    public static class SceneSpace
    {
        public static Vector2 ToWorld(Vector2 scenePosition, Rect sceneBounds, Rect worldBounds) =>
            Rect.NormalizedToPoint(worldBounds, Rect.PointToNormalized(sceneBounds, scenePosition));
    }
}
