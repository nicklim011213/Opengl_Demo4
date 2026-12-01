using System.Runtime.InteropServices;

namespace OpenTK_Demo_1.Util.Structs
{
    [StructLayout(LayoutKind.Sequential)]
    public struct Light
    {
        public float X;
        public float Y;
        public float Z;
        public float Range;
        public float R;
        public float G;
        public float B;
        public float Intensity;
    }
}
