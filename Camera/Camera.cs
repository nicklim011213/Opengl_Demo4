using OpenTK.Mathematics;

namespace OpenTK_Demo_1.Camera
{
    public static class Camera
    {
        public static Vector3 Pos = new Vector3(0.0f, 0.0f, 3.0f);
        public static Vector3 Up = new Vector3(0.0f, 1.0f, 0.0f);
        public static Vector3 Target = new Vector3(0.0f, 0.0f, -1.0f);

        public static Vector3 RealitiveForward = Vector3.Normalize(Pos - Target);
        public static Vector3 RealitiveRight = Vector3.Normalize(Vector3.Cross(Up, RealitiveForward));
        public static Vector3 RealitiveUp = Vector3.Cross(RealitiveForward, RealitiveRight);

        public static Matrix4 View = Matrix4.LookAt(Pos, RealitiveForward, RealitiveUp);


    }
}
