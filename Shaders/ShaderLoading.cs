using OpenTK.Graphics.OpenGL4;

namespace OpenTK_Demo_1.Shaders
{
    public static class ShaderLoading
    {
        public static int Vshader;
        public static int Fshader;
        public static int ShaderProgram;

        public static void AddShaders(string VertexShaderPath, string FragmentShaderPath)
        {
            Vshader = GL.CreateShader(ShaderType.VertexShader);
            Fshader = GL.CreateShader(ShaderType.FragmentShader);
            ShaderProgram = GL.CreateProgram();

            GL.ShaderSource(Vshader, File.ReadAllText(VertexShaderPath));
            GL.CompileShader(Vshader);

            Console.Write(GL.GetShaderInfoLog(Vshader));

            GL.ShaderSource(Fshader, File.ReadAllText(FragmentShaderPath));
            GL.CompileShader(Fshader);

            Console.Write(GL.GetShaderInfoLog(Fshader));

            GL.AttachShader(ShaderProgram, Vshader);
            GL.AttachShader(ShaderProgram, Fshader);
            GL.LinkProgram(ShaderProgram);

            GL.DetachShader(ShaderProgram, Vshader);
            GL.DetachShader(ShaderProgram, Fshader);
            GL.DeleteShader(Vshader);
            GL.DeleteShader(Fshader);
        }
    }
}
