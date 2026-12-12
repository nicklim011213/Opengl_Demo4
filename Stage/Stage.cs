using OpenTK.Graphics.OpenGL4;
using OpenTK.Mathematics;
using OpenTK_Demo_1.Actors;
using OpenTK_Demo_1.BackStage;
using OpenTK_Demo_1.Camera;
using OpenTK_Demo_1.ResourcePools;
using OpenTK_Demo_1.Shaders;
using OpenTK_Demo_1.Texture;

namespace OpenTK_Demo_1.Stage
{
    public class Stage
    {
        public List<ViewCamera> StageCameras { get; set; } = [];
        public List<Actor> StageActors { get; set; } = [];
        public LightingPool LightingManager = new LightingPool();
        public int ActiveCamera { get; set; } = 0;

        public void Render()
        {
            GL.UseProgram(ShaderLoading.ShaderProgram);

            // Model Data
            Matrix4 model = Matrix4.Identity;
            GL.UniformMatrix4(GL.GetUniformLocation(ShaderLoading.ShaderProgram, "uModel"), false, ref model);

            // Camera Matrix Data
            UpdateCameraMatricies();

            if (GeometryPool.Dirty)
            {
                GeometryPool.Upload();
            }

            // Texture Buffer
            GL.BindBufferBase(BufferRangeTarget.ShaderStorageBuffer, 1, TexturePool.TextureHandleSSBO);

            // Draw Vertex Geometry Buffer Upload
            GL.BindVertexArray(GeometryPool.VAO);
            GL.BindBuffer(BufferTarget.DrawIndirectBuffer, GeometryPool.DrawCommandBufferObject);

            // Lighting Buffer
            GL.BindBufferBase(BufferRangeTarget.ShaderStorageBuffer, 2, LightingManager.BufferID());

            // Draw Command
            GL.MultiDrawElementsIndirect(PrimitiveType.Triangles, DrawElementsType.UnsignedInt, IntPtr.Zero, GeometryPool.MeshCount, 0);
        }

        private void UpdateCameraMatricies()
        {
            GL.UniformMatrix4(GL.GetUniformLocation(ShaderLoading.ShaderProgram, "uView"), false, ref StageCameras[ActiveCamera].GetViewMatrix());
            GL.UniformMatrix4(GL.GetUniformLocation(ShaderLoading.ShaderProgram, "uProjection"), false, ref StageCameras[ActiveCamera].GetProjectionMatrix());
        }
    }
}
