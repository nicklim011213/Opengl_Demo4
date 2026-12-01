using OpenTK_Demo_1.Model;
using OpenTK_Demo_1.Rendering;
using OpenTK_Demo_1.Shaders;
using Microsoft.Extensions.Configuration;
using OpenTK.Graphics.OpenGL;
using OpenTK.Mathematics;
using OpenTK.Windowing.Common;
using OpenTK.Windowing.Desktop;
using OpenTK_Demo_1.Util;
using OpenTK_Demo_1.Lighting;

namespace AppEntry
{
    public class App : GameWindow
    {
        public static int Main()
        {
            App Application = new();

            Debug.EnableGLDebug();

            ModelLoading.MakeReady();
            GeometryStorage.MakeReady();

            ModelLoading.LoadModel("C:\\Users\\nlimb\\Desktop\\Projects\\Graphics\\OpenTK_Demo_1\\Model\\Sample_Models\\Models\\Sponza\\glTF\\Sponza.gltf");
            ShaderLoading.AddShaders(Path.Combine("Shaders", "VertexShader.glsl"), Path.Combine("Shaders", "FragmentShader.glsl"));

            LightingManager.MakeReady();
            LightingManager.AddLight(new System.Numerics.Vector3(0, 4, 0), new System.Numerics.Vector3(1, 1, 1), 10, 1);
            LightingManager.UploadLights();

            Console.WriteLine(GL.GetString(StringName.Vendor));
            Console.WriteLine(GL.GetString(StringName.Renderer));
            Console.WriteLine(GL.GetString(StringName.Version));

            GL.Enable(EnableCap.DepthTest);
            GL.DepthFunc(DepthFunction.Less);
            GL.Enable(EnableCap.FramebufferSrgb);

            Application.Run();

            return 0;
        }

        private App() : base(GameWindowSettings.Default, GetSettings()) { }

        private static NativeWindowSettings GetSettings()
        {
            var Config = new ConfigurationBuilder()
                .SetBasePath(Directory.GetCurrentDirectory())
                .AddJsonFile("Config.json", optional: false)
                .Build();

            return new NativeWindowSettings
            {
                ClientSize = new Vector2i(Int32.Parse(Config["Width_px"]), Int32.Parse(Config["Height_px"])),
                Title = Config["Title"],
                APIVersion = new Version(4, 6),
                Flags = ContextFlags.Debug,
            };
        }

        protected override void OnLoad()
        {
            base.OnLoad();

            GL.ClearColor(0.2f, 0.3f, 0.3f, 1.0f);
        }

        protected override void OnRenderFrame(FrameEventArgs e)
        {
            base.OnRenderFrame(e);

            GL.Clear(ClearBufferMask.ColorBufferBit | ClearBufferMask.DepthBufferBit);

            RenderState.Draw();

            SwapBuffers();
        }

        protected override void OnFramebufferResize(FramebufferResizeEventArgs e)
        {
            base.OnFramebufferResize(e);
            GL.Viewport(0,0, e.Width, e.Height);
        }
    }
}
