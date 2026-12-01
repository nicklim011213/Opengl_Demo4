using OpenTK.Graphics.OpenGL4;
using OpenTK_Demo_1.Model;
using OpenTK_Demo_1.Shaders;
using OpenTK_Demo_1.Texture;
using OpenTK_Demo_1.Lighting;

namespace OpenTK_Demo_1.Rendering
{
    using PrimitiveType = OpenTK.Graphics.OpenGL4.PrimitiveType;
    using OpenTK.Mathematics;

    public static class RenderState
    {
        public static void Draw()
        {
            // Use Shader
            GL.UseProgram(ShaderLoading.ShaderProgram);

            // Draw Command Upload
            if (!GeometryStorage.Uploaded)
            {
                GeometryStorage.PreDrawUpload();
            }

            // Camera Data
            Matrix4 model = Matrix4.Identity;
            Matrix4 view = Matrix4.LookAt(new Vector3(0f, 2f, 4f), new Vector3(0f, 2f, 0f), Vector3.UnitY);
            Matrix4 projection = Matrix4.CreatePerspectiveFieldOfView(MathHelper.PiOver4, (float)800 / 600, 0.1f, 1000f);

            GL.UniformMatrix4(GL.GetUniformLocation(ShaderLoading.ShaderProgram, "uModel"), false, ref model);
            GL.UniformMatrix4(GL.GetUniformLocation(ShaderLoading.ShaderProgram, "uView"), false, ref view);
            GL.UniformMatrix4(GL.GetUniformLocation(ShaderLoading.ShaderProgram, "uProjection"), false, ref projection);
            
            // Bindings
            GL.BindBufferBase(BufferRangeTarget.ShaderStorageBuffer, 1, Buffers.TextureHandleSSBO);
            GL.BindVertexArray(GeometryStorage.VAO);
            GL.BindBuffer(BufferTarget.DrawIndirectBuffer, GeometryStorage.IndirectDrawCommandBuffer);

            // Lighting Buffer
            GL.BindBufferBase(BufferRangeTarget.ShaderStorageBuffer, 2, LightingManager.LightingHandleSSBO);

            // Draw Command
            GL.MultiDrawElementsIndirect(PrimitiveType.Triangles, DrawElementsType.UnsignedInt, IntPtr.Zero, GeometryStorage.IndirectDrawCommandCount, 0);
        }
    }
}
