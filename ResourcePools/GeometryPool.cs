using OpenTK.Graphics.OpenGL4;
using OpenTK_Demo_1.Actors;
using OpenTK_Demo_1.Texture;
using OpenTK_Demo_1.Util.Structs;
using System.Runtime.InteropServices;

namespace OpenTK_Demo_1.ResourcePools
{
    public static class GeometryPool
    {
        public static int VAO = 0;
        public static int VBO = 0;
        public static int EBO = 0;
        public static int DrawCommandBufferObject = 0;

        // How many meshes need rendered
        public static int MeshCount = 0;
        // List of indexs into VBO where each mesh starts
        public static List<int> VBOMeshStartList = new List<int>();
        // List of indexs into EBO where each mesh starts
        public static List<uint> EBOMeshStartList = new List<uint>();
        // List of sizes of each mesh in EBO
        public static List<uint> EBOMeshSizeList = new List<uint>();
        // List of draw commands to send to the GPU
        public static List<DrawCommand> DrawCommandList = new List<DrawCommand>();

        // Mesh Data Pool
        public static List<float> Verts = [];
        public static List<int> Triangles = [];

        // Upload Flag
        public static bool Dirty = false; 

        public static void AddActor(Actor actor)
        {
            foreach(var MeshData in actor.MeshData)
            {
                uint EBOMeshIndexStart = (uint)Triangles.Count;
                int VBOMeshVertexOffset = Verts.Count / 12;

                // Add Vertex and Index Data
                Verts.AddRange(MeshData.VertexData);
                Triangles.AddRange(MeshData.Indices);

                // Add Texture
                TexturePool.Textures.Add(TextureCache.TextureLookup[MeshData.TextureCacheKey]);

                // Add Draw Command
                DrawCommandList.Add(new DrawCommand
                {
                    EBOMeshIndexCount = (uint)MeshData.Indices.Count,
                    MeshInstanceCount = 1,
                    EBOMeshIndexStart = EBOMeshIndexStart,
                    VBOMeshVertexOffset = VBOMeshVertexOffset,
                    BaseInstance = (uint)DrawCommandList.Count
                });

                // Convience Factors
                MeshCount++;
                EBOMeshStartList.Add(EBOMeshIndexStart);
                EBOMeshSizeList.Add((uint)MeshData.Indices.Count);
                VBOMeshStartList.Add(VBOMeshVertexOffset);
            }

            // Reset Uplaod Flag
            Dirty = true;
        }

        public static void Setup()
        {
            GL.CreateBuffers(1, out VBO);
            GL.CreateBuffers(1, out EBO);
            GL.CreateBuffers(1, out DrawCommandBufferObject);
            GL.CreateBuffers(1, out TexturePool.TextureHandleSSBO);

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

        public static void Upload()
        {
            if (Dirty)
            {
                Dirty = false;

                // Geometry Handling
                GL.NamedBufferData(DrawCommandBufferObject, DrawCommandList.Count * Marshal.SizeOf<DrawCommand>(), ref CollectionsMarshal.AsSpan(DrawCommandList)[0], BufferUsageHint.DynamicDraw);
                GL.NamedBufferData(VBO, Verts.Count * sizeof(float), ref CollectionsMarshal.AsSpan(Verts)[0], BufferUsageHint.StaticDraw);
                GL.NamedBufferData(EBO, Triangles.Count * sizeof(int), ref CollectionsMarshal.AsSpan(Triangles)[0], BufferUsageHint.StaticDraw);

                // Texture Handling
                GL.NamedBufferStorage(TexturePool.TextureHandleSSBO, TexturePool.Textures.Count * Marshal.SizeOf<Textures>(), ref CollectionsMarshal.AsSpan(TexturePool.Textures)[0], BufferStorageFlags.DynamicStorageBit);
                GL.BindBufferBase(BufferRangeTarget.ShaderStorageBuffer, 1, TexturePool.TextureHandleSSBO);
            }
        }

        public static void Clear()
        {
            GL.DeleteBuffer(VAO);
            GL.DeleteBuffer(VBO);
            GL.DeleteBuffer(EBO);
            GL.DeleteBuffer(DrawCommandBufferObject);

            MeshCount = 0;
            VBOMeshStartList.Clear();
            EBOMeshSizeList.Clear();
            EBOMeshStartList.Clear();
            Triangles.Clear();
            Verts.Clear();
            DrawCommandList.Clear();
        }
    }
}
