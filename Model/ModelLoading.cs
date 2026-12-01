using OpenTK_Demo_1.Texture;
using Assimp;
using System.Numerics;

namespace OpenTK_Demo_1.Model
{
    public static class ModelLoading
    {
        private static AssimpContext Context;

        public static void MakeReady()
        {
            Context = new AssimpContext();
        }

        public static void LoadModel(string ModelPath)
        {
            Scene ModelScene = Context.ImportFile(ModelPath,
            PostProcessSteps.FlipUVs |
            PostProcessSteps.Triangulate |
            PostProcessSteps.GenerateSmoothNormals |
            PostProcessSteps.CalculateTangentSpace |
            PostProcessSteps.PreTransformVertices
            );

            foreach (Mesh mesh in ModelScene.Meshes)
            {
                int offset = GeometryStorage.Verts.Count / 12;
                GeometryStorage.VBOMeshVertexOffsets.Add(offset);

                for (int  i = 0; i < mesh.Vertices.Count; i++)
                {
                    var Verts = mesh.Vertices[i];
                    var UVs = mesh.TextureCoordinateChannels[0][i];
                    var Normals = mesh.Normals[i];
                    var Tangent = mesh.Tangents[i];

                    var C = Vector3.Cross(mesh.Normals[i], mesh.Tangents[i]);
                    var w = Vector3.Dot(C, mesh.BiTangents[i]) < 0f ? -1f : 1f;

                    GeometryStorage.Verts.AddRange(new[] { Verts.X, Verts.Y, Verts.Z, UVs.X, UVs.Y, Normals.X, Normals.Y, Normals.Z, Tangent.X, Tangent.Y, Tangent.Z, w });
                }

                var MeshMat = ModelScene.Materials[mesh.MaterialIndex];
                var CompKey = ModelPath + mesh.MaterialIndex.ToString();
                Buffers.Textures.Add(TextureLoading.MakeTexture(CompKey, MeshMat, ModelPath));


                int MeshTriangleIndexCount = 0;
                GeometryStorage.EBOMeshIndexStarts.Add(GeometryStorage.Triangles.Count);
                foreach (Face face in mesh.Faces)
                {
                    foreach (int index in face.Indices)
                    {
                        GeometryStorage.Triangles.Add(index);
                        MeshTriangleIndexCount += 1;
                    }
                }
                GeometryStorage.EBOMeshIndexCounts.Add(MeshTriangleIndexCount);
            }
            GeometryStorage.Uploaded = false;
        }
    }
}
