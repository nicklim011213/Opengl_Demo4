using OpenTK.Graphics.OpenGL4;
using System.Runtime.InteropServices;

namespace OpenTK_Demo_1.Util
{
    public static class Debug
    {
        private static DebugProc _debugProcCallback = DebugCallback;   // static field keeps it alive
        private static GCHandle _debugProcCallbackHandle;

        private static void DebugCallback(
            DebugSource source,
            DebugType type,
            int id,
            DebugSeverity severity,
            int length,
            IntPtr message,
            IntPtr userParam)
        {
            // Skip pure notifications (buffer usage hints etc.) if they're too noisy
            if (severity == DebugSeverity.DebugSeverityNotification) return;

            string msg = Marshal.PtrToStringAnsi(message, length);
            Console.WriteLine($"[GL {severity}] {type} | {source} | id={id}\n    {msg}");
        }
        public static void EnableGLDebug()
        {
            _debugProcCallbackHandle = GCHandle.Alloc(_debugProcCallback);

            GL.DebugMessageCallback(_debugProcCallback, IntPtr.Zero);
            GL.Enable(EnableCap.DebugOutput);
            GL.Enable(EnableCap.DebugOutputSynchronous);   // callback fires on the offending call, so stack traces are useful
        }
    }
}
