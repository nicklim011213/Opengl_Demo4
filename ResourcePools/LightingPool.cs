using OpenTK_Demo_1.Util.Structs;
using OpenTK.Graphics.OpenGL;
using System.Runtime.InteropServices;

namespace OpenTK_Demo_1.BackStage
{
    public class LightingPool : IDisposable
    {
        private List<Light> Lights = new List<Light>();
        private int LightSSBO = 0;
        private bool Dirty = false;

        public LightingPool()
        {
            GL.CreateBuffers(1, out LightSSBO);
        }

        public void Add(Light Light)
        {
            Lights.Add(Light);
            Dirty = true;
        }

        public int BufferID()
        {
            if (Dirty)
            {
                GL.NamedBufferData(LightSSBO, Marshal.SizeOf<Light>() * Lights.Count(), ref CollectionsMarshal.AsSpan(Lights)[0], BufferUsageHint.DynamicDraw);
                Dirty = false;
            }
            return LightSSBO;
        }

        public void Dispose()
        {
            GL.DeleteBuffer(LightSSBO);
        }
    }
}
