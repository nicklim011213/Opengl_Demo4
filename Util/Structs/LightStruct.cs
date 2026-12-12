using System.Numerics;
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

        public Light(Vector3 Pos, Vector3 Color, float Brightness, float FallOffDistance)
        {
            X = Pos.X;
            Y = Pos.Y;
            Z = Pos.Z;
            Range = FallOffDistance;
            R = Color.X;
            G = Color.Y;
            B = Color.Z;
            Intensity = Brightness;
        }
    }
}
