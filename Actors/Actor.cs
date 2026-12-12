using Assimp;
using OpenTK_Demo_1.Texture;
using OpenTK_Demo_1.Util.Structs;
using System.Numerics;

namespace OpenTK_Demo_1.Actors
{
    public class Actor
    {
        public Vector3 Pos;
        public Vector3 Scale;
        public Quaternion Rotation;

        public List<MeshData> MeshData = new List<MeshData>();
        private static AssimpContext Context = new AssimpContext();

        public Actor(string ModelPath)
        {
            Pos = Vector3.Zero;
            Scale = Vector3.One;
            Rotation = Quaternion.Identity;

            MeshData = LoadModel(ModelPath);
        }

        public static List<MeshData> LoadModel(string ModelPath)
        {
            Scene ModelScene = Context.ImportFile(ModelPath,
            PostProcessSteps.FlipUVs |
            PostProcessSteps.Triangulate |
            PostProcessSteps.GenerateSmoothNormals |
            PostProcessSteps.CalculateTangentSpace |
            PostProcessSteps.PreTransformVertices
            );

            List<MeshData> Return = new List<MeshData>();

            foreach (Mesh mesh in ModelScene.Meshes)
            {
                MeshData MeshInfo = new MeshData();
                MeshInfo.VertexData = new List<float>();
                MeshInfo.Indices = new List<int>();

                for (int i = 0; i < mesh.Vertices.Count; i++)
                {
                    var Verts = mesh.Vertices[i];
                    var UVs = mesh.TextureCoordinateChannels[0][i];
                    var Normals = mesh.Normals[i];
                    var Tangent = mesh.Tangents[i];

                    var C = Vector3.Cross(mesh.Normals[i], mesh.Tangents[i]);
                    var w = Vector3.Dot(C, mesh.BiTangents[i]) < 0f ? -1f : 1f;

                    MeshInfo.VertexData.AddRange(new[] { Verts.X, Verts.Y, Verts.Z, UVs.X, UVs.Y, Normals.X, Normals.Y, Normals.Z, Tangent.X, Tangent.Y, Tangent.Z, w });
                }

                var MeshMat = ModelScene.Materials[mesh.MaterialIndex];
                var CompKey = ModelPath + mesh.MaterialIndex.ToString();
                TexturePool.Textures.Add(TextureCache.MakeTexture(CompKey, MeshMat, ModelPath));
                MeshInfo.TextureCacheKey = CompKey;

                foreach (Face face in mesh.Faces)
                {
                    MeshInfo.Indices.AddRange(face.Indices);
                }

                Return.Add(MeshInfo);
            }

            return Return;
        }
    }
}
