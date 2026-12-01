using OpenTK_Demo_1.Util.Structs;
using OpenTK.Graphics.OpenGL4;
using System.Runtime.InteropServices;
using OpenTK_Demo_1.Texture;

namespace OpenTK_Demo_1.Model
{
    public static class GeometryStorage
    {
        // Model Data
        public static List<float> Verts = [];
        public static List<int> Triangles = [];

        // Draw Command Data Lists
        public static List<int> VBOMeshVertexOffsets = new List<int>(); // Where each Mesh starts in the VBO
        public static List<int> EBOMeshIndexCounts = new List<int>(); // How many EBO elements there are in each Mesh
        public static List<int> EBOMeshIndexStarts = new List<int>(); // Where each mesh starts in the shared triangle index list

        // OpenGL Buffers
        public static int VAO;
        public static int VBO;
        public static int EBO;
        public static int IndirectDrawCommandBuffer;
        public static int IndirectDrawCommandCount;

        // GPU UPLOAD DATA FLAG
        public static bool Uploaded = false;

        public static void MakeReady()
        {
            GL.CreateBuffers(1, out VBO);
            GL.CreateBuffers(1, out EBO);
            GL.CreateBuffers(1, out IndirectDrawCommandBuffer);
            GL.CreateBuffers(1, out Buffers.TextureHandleSSBO);

            GL.CreateVertexArrays(1, out VAO);

            const int stride = 12 * sizeof(float);

            GL.VertexArrayVertexBuffer(VAO, 0, VBO, IntPtr.Zero, stride);
            GL.VertexArrayElementBuffer(VAO, EBO);

            // pos
            GL.EnableVertexArrayAttrib(VAO, 0);
            GL.VertexArrayAttribFormat(VAO, 0, 3, VertexAttribType.Float, false, 0 * sizeof(float));
            GL.VertexArrayAttribBinding(VAO, 0, 0);

            // uv
            GL.EnableVertexArrayAttrib(VAO, 1);
            GL.VertexArrayAttribFormat(VAO, 1, 2, VertexAttribType.Float, false, 3 * sizeof(float));
            GL.VertexArrayAttribBinding(VAO, 1, 0);

            // normal
            GL.EnableVertexArrayAttrib(VAO, 2);
            GL.VertexArrayAttribFormat(VAO, 2, 3, VertexAttribType.Float, false, 5 * sizeof(float));
            GL.VertexArrayAttribBinding(VAO, 2, 0);

            // tangent (xyz + handedness w)
            GL.EnableVertexArrayAttrib(VAO, 3);
            GL.VertexArrayAttribFormat(VAO, 3, 4, VertexAttribType.Float, false, 8 * sizeof(float));
            GL.VertexArrayAttribBinding(VAO, 3, 0);
        }

        public static void PreDrawUpload()
        {
            IndirectDrawCommandCount = VBOMeshVertexOffsets.Count;

            var DrawCommandList = new DrawCommand[VBOMeshVertexOffsets.Count];
            for (int i = 0; i < DrawCommandList.Length; i++)
            {
                DrawCommandList[i] = new DrawCommand()
                {
                    EBOMeshIndexCount = (uint)EBOMeshIndexCounts[i],
                    MeshInstanceCount = 1,
                    EBOMeshIndexStart = (uint)EBOMeshIndexStarts[i],
                    VBOMeshVertexOffset = VBOMeshVertexOffsets[i],
                    BaseInstance = (uint)i
                };
            }

            // Geometry Handling
            GL.NamedBufferData(IndirectDrawCommandBuffer, DrawCommandList.Length * Marshal.SizeOf<DrawCommand>(), DrawCommandList, BufferUsageHint.StaticDraw);
            GL.NamedBufferData(VBO, Verts.Count * sizeof(float), ref CollectionsMarshal.AsSpan(Verts)[0], BufferUsageHint.StaticDraw);
            GL.NamedBufferData(EBO, Triangles.Count * sizeof(int), ref CollectionsMarshal.AsSpan(Triangles)[0], BufferUsageHint.StaticDraw);

            // Texture Handling
            GL.BindBufferBase(BufferRangeTarget.ShaderStorageBuffer, 1, Buffers.TextureHandleSSBO);
            GL.NamedBufferStorage(Buffers.TextureHandleSSBO, Buffers.Textures.Count * Marshal.SizeOf<Textures>(), ref CollectionsMarshal.AsSpan(Buffers.Textures)[0], BufferStorageFlags.DynamicStorageBit); 

            Uploaded = true;
        }
    }
}
