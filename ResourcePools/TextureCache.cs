using OpenTK_Demo_1.Util.Structs;
using Assimp;
using OpenTK.Graphics.OpenGL4;
using StbImageSharp;
using TextureWrapMode = OpenTK.Graphics.OpenGL4.TextureWrapMode;

namespace OpenTK_Demo_1.Texture
{
    public static class TextureCache
    {
        public static Dictionary<string, Textures> TextureLookup = new Dictionary<string, Textures>();
        public static Textures MakeTexture(string CompKey, Material mat, string ModelPath)
        {
            if (TextureLookup.TryGetValue(CompKey, out var textures))
            {
                return textures;
            }
            else
            {
                var DiffuseHandle = CreateTextureFromType(TextureType.Diffuse, mat, ModelPath);
                var NormalHandle = CreateTextureFromType(TextureType.Normals, mat, ModelPath);
                var MetalicHandle = CreateTextureFromType(TextureType.Metalness, mat, ModelPath);
                var RoughnessHandle = CreateTextureFromType(TextureType.Roughness, mat, ModelPath);
                var TextureEntry = new Textures {DiffuseHandle = DiffuseHandle, NormalHandle = NormalHandle, MetallicHandle = MetalicHandle, RoughnessHandle = RoughnessHandle};
                TextureLookup.Add(CompKey, TextureEntry);
                return TextureEntry;
            }
        }

        public static long CreateTextureFromType(TextureType textureType, Material mat, string ModelPath)
        {
            // Find and Open Texture
            TextureSlot Texture;
            mat.GetMaterialTexture(textureType, 0, out Texture);

            if (Texture.FilePath is null)
            {
                return 0;
            }

            using var FileStream = File.OpenRead(ResolvePath(ModelPath, Texture.FilePath));
            ImageResult TextureResult = ImageResult.FromStream(FileStream, ColorComponents.RedGreenBlueAlpha);

            // Get MipMap Levels
            int levels = (int)Math.Floor(Math.Log2(Math.Max(TextureResult.Width, TextureResult.Height))) + 1;

            // Create Handle
            int TextureHandle = 0;
            GL.CreateTextures(TextureTarget.Texture2D, 1, out TextureHandle);

            // Build Texture
            SizedInternalFormat Format = SizedInternalFormat.Rgba8;
            PixelFormat PFormat = PixelFormat.Rgba;
            if (textureType == TextureType.Diffuse)
            {
                Format = SizedInternalFormat.Srgb8Alpha8;
                PFormat = PixelFormat.Rgba;
            }
            else if (textureType == TextureType.Normals)
            {
                Format = SizedInternalFormat.Rgba8;
                PFormat = PixelFormat.Rgba;
            }
            else if (textureType == TextureType.Roughness || textureType == TextureType.Metalness)
            {
                Format = SizedInternalFormat.Rgba8;
                PFormat = PixelFormat.Rgba;
            }

            GL.TextureStorage2D(TextureHandle, levels, Format, TextureResult.Width, TextureResult.Height);
            GL.TextureSubImage2D(TextureHandle, 0, 0, 0, TextureResult.Width, TextureResult.Height, PFormat, PixelType.UnsignedByte, TextureResult.Data);
            GL.GenerateTextureMipmap(TextureHandle);
            GL.TextureParameter(TextureHandle, TextureParameterName.TextureMinFilter, (int)TextureMinFilter.LinearMipmapLinear);
            GL.TextureParameter(TextureHandle, TextureParameterName.TextureMagFilter, (int)TextureMagFilter.Linear);
            GL.TextureParameter(TextureHandle, TextureParameterName.TextureWrapS, (int)TextureWrapMode.Repeat);
            GL.TextureParameter(TextureHandle, TextureParameterName.TextureWrapT, (int)TextureWrapMode.Repeat);

            // Make Resident
            long handle = GL.Arb.GetTextureHandle(TextureHandle);
            GL.Arb.MakeTextureHandleResident(handle);

            return handle;
        }

        public static string ResolvePath(string path, string name)
        {
            path = Path.GetDirectoryName(path)!;
            return Path.Combine(path, name);
        }
    }
}
