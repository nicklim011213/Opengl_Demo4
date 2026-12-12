using OpenTK_Demo_1.Shaders;
using OpenTK_Demo_1.Camera;
using Microsoft.Extensions.Configuration;
using OpenTK.Graphics.OpenGL;
using OpenTK.Mathematics;
using OpenTK.Windowing.Common;
using OpenTK.Windowing.Desktop;
using OpenTK_Demo_1.Util;
using OpenTK.Windowing.GraphicsLibraryFramework;
using OpenTK_Demo_1.Stage;
using OpenTK_Demo_1.Actors;
using OpenTK_Demo_1.Util.Structs;
using Vector3 = System.Numerics.Vector3;
using OpenTK_Demo_1.ResourcePools;

namespace AppEntry
{
    public class App : GameWindow
    {
        public Stage SetStage;
        public static int Main()
        {
            App Application = new();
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
                NumberOfSamples = 4,
            };
        }

        protected override void OnLoad()
        {
            base.OnLoad();

            GeometryPool.Setup();
            GeometryPool.AddActor(new Actor("C:\\Users\\nlimb\\Desktop\\Projects\\Graphics\\OpenTK_Demo_1\\bin\\Debug\\net8.0\\Actors\\Sample_Models\\Models\\Sponza\\glTF\\Sponza.gltf"));

            SetStage = new Stage();
            SetStage.StageCameras.Add(new ViewCamera());
            SetStage.ActiveCamera = 0;
            SetStage.LightingManager.Add(new Light(new Vector3(0, 2, 0), new Vector3(1, 1, 1), 5, 5));

            Debug.EnableGLDebug();
            ShaderLoading.AddShaders(Path.Combine("Shaders", "VertexShader.glsl"), Path.Combine("Shaders", "FragmentShader.glsl"));

            Console.WriteLine(GL.GetString(StringName.Vendor));
            Console.WriteLine(GL.GetString(StringName.Renderer));
            Console.WriteLine(GL.GetString(StringName.Version));

            GL.Enable(EnableCap.Multisample);
            GL.Enable(EnableCap.DepthTest);
            GL.DepthFunc(DepthFunction.Less);
            GL.Enable(EnableCap.FramebufferSrgb);

            GL.ClearColor(0.2f, 0.3f, 0.3f, 1.0f);
        }

        protected override void OnRenderFrame(FrameEventArgs e)
        {
            base.OnRenderFrame(e);

            GL.Clear(ClearBufferMask.ColorBufferBit | ClearBufferMask.DepthBufferBit);
            SetStage.Render();

            SwapBuffers();
        }

        protected override void OnFramebufferResize(FramebufferResizeEventArgs e)
        {
            base.OnFramebufferResize(e);
            GL.Viewport(0,0, e.Width, e.Height);
        }

        protected override void OnUpdateFrame(FrameEventArgs args)
        {
            base.OnUpdateFrame(args);
            if (!IsFocused)
            {
                return;
            }
            KeyboardState input = KeyboardState;
            MouseState mouse = MouseState;  
            double DTime = args.Time;
            SetStage.StageCameras[SetStage.ActiveCamera].CheckInputs(mouse, input, DTime);
        }
    }
}
