using OpenTK.Mathematics;
using OpenTK.Windowing.GraphicsLibraryFramework;

namespace OpenTK_Demo_1.Camera
{
    public class ViewCamera
    {
        public float Speed = 1.5f;
        public float Yaw = -(MathF.PI / 2);
        public float Pitch = 0;
        public float FOV = (MathF.PI / 2);
        public float AspectRatio = 1920f / 1080f;

        public Vector3 Pos = Vector3.UnitY; //(0, 1, 0)
        public Vector3 Forward = -Vector3.UnitZ;
        public Vector3 Up = Vector3.UnitY;
        public Vector3 Right = Vector3.UnitX;

        private Matrix4 View = Matrix4.Identity;
        private Matrix4 Proj = Matrix4.Identity;

        private Vector2 LastPos = new Vector2(1920 / 2, 1080 / 2);

        public ref Matrix4 GetViewMatrix()
        {
            View = Matrix4.LookAt(Pos, Pos + Forward, Up);
            return ref View;
        }

        public ref Matrix4 GetProjectionMatrix()
        {
            Proj = Matrix4.CreatePerspectiveFieldOfView(FOV, AspectRatio, 0.01f, 1000.0f);
            return ref Proj;
        }

        public void CheckInputs(MouseState MouseInput, KeyboardState input, double DTime)
        {
            if (input.IsKeyDown(Keys.W))
            {
                Pos += Forward * Speed * (float)DTime;
            }
            if (input.IsKeyDown(Keys.S))
            {
                Pos -= Forward * Speed * (float)DTime;
            }
            if (input.IsKeyDown(Keys.D))
            {
                Pos += Right * Speed * (float)DTime;
            }
            if (input.IsKeyDown(Keys.A))
            {
                Pos -= Right * Speed * (float)DTime;
            }
            if (input.IsKeyDown(Keys.Space))
            {
                Pos += Up * Speed * (float)DTime;
            }
            if (input.IsKeyDown(Keys.LeftControl))
            {
                Pos -= Up * Speed * (float)DTime;
            }

            var DeltaX = MouseInput.X - LastPos.X;
            var DeltaY = MouseInput.Y - LastPos.Y;
            LastPos = new Vector2(MouseInput.X, MouseInput.Y);

            Yaw += DeltaX * 0.02f;
            Pitch -= DeltaY * 0.02f;

            float maxPitch = MathHelper.DegreesToRadians(89f);
            Pitch = Math.Clamp(Pitch, -maxPitch, maxPitch);

            Forward.X = MathF.Cos(Pitch) * MathF.Cos(Yaw);
            Forward.Y = MathF.Sin(Pitch);
            Forward.Z = MathF.Cos(Pitch) * MathF.Sin(Yaw);

            Forward = Vector3.Normalize(Forward);
            Right = Vector3.Normalize(Vector3.Cross(Forward, Vector3.UnitY));
            Up = Vector3.Normalize(Vector3.Cross(Right, Forward));
        }
    }
}
