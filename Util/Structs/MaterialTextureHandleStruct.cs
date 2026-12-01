using System.Runtime.InteropServices;

namespace OpenTK_Demo_1.Util.Structs
{
    [StructLayout(LayoutKind.Sequential)]
    public struct Textures
    {
        public long DiffuseHandle;
        public long NormalHandle;
        public long MetallicHandle;
        public long RoughnessHandle;
    }
}
