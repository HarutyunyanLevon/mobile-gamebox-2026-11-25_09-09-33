using UnityEngine;

namespace Gamebox.HiddenObject
{
    // Lets the camera card clamp to the built level without knowing how the level was built.
    public interface ISceneBounds
    {
        // World-space rectangle covered by the level background; zero until a build has placed it.
        Rect WorldBounds { get; }
    }
}
