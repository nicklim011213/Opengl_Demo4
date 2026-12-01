using System.Runtime.InteropServices;

namespace OpenTK_Demo_1.Util.Structs
{
    [StructLayout(LayoutKind.Sequential, Pack = 0)]
    public struct DrawCommand
    {
        public uint EBOMeshIndexCount;     // How many EBO's elements to traverse
        public uint MeshInstanceCount;     // How many copies of the mesh to draw
        public uint EBOMeshIndexStart;     // Where to start in the EBO
        public int  VBOMeshVertexOffset;   // Constant added to the VBO lookup index
        public uint BaseInstance;          // offset for instanced attribs / gl_BaseInstance
    }
}
