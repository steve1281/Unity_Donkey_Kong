using UnityEngine;

namespace DonkeyKong
{
    public class Layers : MonoBehaviour
    {
        // Built in layers
        public const int Default = 0;
        public const int TransparentFX = 1;
        public const int IgnoreRaycast = 2;
        public const int Water = 4;
        public const int UI = 5;

        // Custom Layers
        public static readonly int Ground = LayerMask.NameToLayer("Ground");
        public static readonly int Ladder = LayerMask.NameToLayer("Ladder");
    }
}
