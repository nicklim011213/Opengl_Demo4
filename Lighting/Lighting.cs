using OpenTK_Demo_1.Util.Structs;
using System.Numerics;
using OpenTK.Graphics.OpenGL4;
using System.Runtime.InteropServices;

namespace OpenTK_Demo_1.Lighting
{
    public static class LightingManager
    {
        public static List<Light> Lights = new List<Light>();
        public static int LightingHandleSSBO = 0;

        public static void MakeReady()
        {
            GL.CreateBuffers(1, out LightingHandleSSBO);            
        }

        public static void UploadLights()
        {
            GL.NamedBufferStorage(LightingHandleSSBO, Marshal.SizeOf<Light>() * Lights.Count, ref CollectionsMarshal.AsSpan(Lights)[0], BufferStorageFlags.DynamicStorageBit);
        }

        public static void AddLight(Vector3 Pos, Vector3 Color, float Intensity, float Range)
        {
            Lights.Add(new Light
            {
                X = Pos.X,
                Y = Pos.Y,
                Z = Pos.Z,
                Range = Range,
                R = Color.X,
                G = Color.Y,
                B = Color.Z,
                Intensity = Intensity,
            });
        }
    }
}
