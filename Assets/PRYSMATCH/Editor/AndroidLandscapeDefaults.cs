#if UNITY_EDITOR
using UnityEditor;

namespace Prysmatch.Editor
{
    /// Applies landscape orientation as a project setting when the Unity project loads.
    [InitializeOnLoad]
    internal static class AndroidLandscapeDefaults
    {
        static AndroidLandscapeDefaults()
        {
            PlayerSettings.defaultInterfaceOrientation = UIOrientation.LandscapeLeft;
            PlayerSettings.allowedAutorotateToPortrait = false;
            PlayerSettings.allowedAutorotateToPortraitUpsideDown = false;
            PlayerSettings.allowedAutorotateToLandscapeLeft = true;
            PlayerSettings.allowedAutorotateToLandscapeRight = true;
        }
    }
}
#endif