using UnityEngine;

namespace Prysmatch.Core
{
    /// Enforces the intended landscape presentation on Android and other mobile builds.
    public sealed class LandscapeDisplay : MonoBehaviour
    {
        private void Awake()
        {
            Screen.autorotateToPortrait = false;
            Screen.autorotateToPortraitUpsideDown = false;
            Screen.autorotateToLandscapeLeft = true;
            Screen.autorotateToLandscapeRight = true;
            Screen.orientation = ScreenOrientation.LandscapeLeft;
        }
    }
}