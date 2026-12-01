using UnityEngine;

namespace Prysmatch.Formation
{
    /// Local pitch-space positions for a 4-3-3. Positive Z is the attacking direction.
    public static class Formation433
    {
        public static readonly Vector3[] Positions =
        {
            new Vector3(0f, 0f, -25f),       // GK
            new Vector3(-10f, 0f, -16f),     // LB
            new Vector3(-3.4f, 0f, -17f),   // LCB
            new Vector3(3.4f, 0f, -17f),    // RCB
            new Vector3(10f, 0f, -16f),     // RB
            new Vector3(0f, 0f, -7f),       // DM
            new Vector3(-8f, 0f, 1f),       // LCM
            new Vector3(8f, 0f, 1f),        // RCM
            new Vector3(-13f, 0f, 12f),     // LW
            new Vector3(0f, 0f, 15f),       // ST
            new Vector3(13f, 0f, 12f)       // RW
        };
    }
}
