using UnityEngine;

namespace Golf
{
    internal sealed class CourseView
    {
        private readonly Transform root, ball, shadow;
        private readonly Transform[] dots = new Transform[6];
        private readonly Material surface;
        private readonly Camera camera;
        private Mesh flagMesh;
        private readonly Renderer ballRenderer;
        private StartBuild? shownBuild;
        private static readonly int Tint = Shader.PropertyToID("_Color");
        private static readonly int BallStripes = Shader.PropertyToID("_BallStripes");
        private const float Border = .22f;
        private float yaw = 25;

        public CourseView(Transform root, Shader shader)
        {
            this.root = root;
            surface = new Material(shader);
            camera = new GameObject("Bahnblick", typeof(Camera)).GetComponent<Camera>();
            camera.transform.SetParent(root, false);
            camera.tag = "MainCamera";
            camera.orthographic = true;
            camera.clearFlags = CameraClearFlags.SolidColor;
            camera.backgroundColor = new Color32(23, 49, 48, 255);
            camera.nearClipPlane = 0.1f;
            camera.farClipPlane = 80;
            BuildCourse();

            shadow = Disc("Ballschatten", 0, .015f, 0, .33f, 0x42785F);
            float diameter = 2 * (float)Round.BallRadius;
            ball = Shape("Ball", PrimitiveType.Sphere, Vector3.zero, Vector3.one * diameter, 0xFFFFED);
            ballRenderer = ball.GetComponent<Renderer>();
            for (int i = 0; i < dots.Length; i++)
                dots[i] = Disc("Ziellinie", 0, .025f, 0, .075f - .005f * i, 0xFFF3A6);
        }

        private void BuildCourse()
        {
            float w = (float)Round.HalfWidth * 2, l = (float)Round.HalfLength * 2;
            Box("Sockel", 0, -.31f, 0, w + 2 * Border + .08f, .55f, l + 2 * Border + .08f, 0x284F46);
            Box("Grün", 0, -.06f, 0, w, .12f, l, 0x69AB85);
            for (int i = 0; i < 8; i += 2)
                Box("Mähstreifen", 0, .001f, -l / 2 + (i + .5f) * l / 8, w, .002f, l / 8, 0x74B68C);

            for (int sign = -1; sign <= 1; sign += 2)
            {
                Box("Längsbande", sign * (w + Border) / 2, .095f, 0, Border, .26f, l + 2 * Border, 0xCC9D68);
                Box("Stirnbande", 0, .095f, sign * (l + Border) / 2, w, .26f, Border, 0xD6AB78);
            }

            float tx = (float)Round.TeeX, tz = (float)Round.TeeZ;
            Box("Abschlag", tx, .005f, tz, .95f, .006f, .65f, 0x528D72);
            for (int sign = -1; sign <= 1; sign += 2)
                Disc("Abschlagmarke", tx + sign * .55f, .035f, tz, .13f, 0xF3E6B4);

            float cx = (float)Round.CupX, cz = (float)Round.CupZ;
            float d = 2 * (float)Round.CupRadius;
            Disc("Lochrand", cx, .008f, cz, d + .08f, 0xCBDFBA);
            Disc("Loch", cx, .012f, cz, d, 0x183D38);
            float poleZ = cz + (float)Round.CupRadius;
            Box("Fahnenstange", cx, .68f, poleZ, .04f, 1.35f, .04f, 0xFFF2D2);
            var flag = new GameObject("Wimpel", typeof(MeshFilter), typeof(MeshRenderer));
            flag.transform.SetParent(root, false);
            flag.transform.localPosition = new Vector3(cx, 1.31f, poleZ);
            var mesh = new Mesh { name = "Dreieckswimpel" };
            mesh.vertices = new[] { Vector3.zero, new Vector3(0, -.34f, 0), new Vector3(.58f, -.13f, .06f) };
            mesh.triangles = new[] { 0, 1, 2, 2, 1, 0 };
            mesh.normals = new[] { Vector3.back, Vector3.back, Vector3.back };
            flag.GetComponent<MeshFilter>().sharedMesh = mesh;
            Paint(flag.GetComponent<Renderer>(), 0xFF785A);
            flagMesh = mesh;
        }

        public void Dispose()
        {
            Object.Destroy(surface);
            Object.Destroy(flagMesh);
        }

        private void Box(string name, float x, float y, float z, float w, float h, float l, int color)
        {
            Shape(name, PrimitiveType.Cube, new Vector3(x, y, z), new Vector3(w, h, l), color);
        }

        private Transform Disc(string name, float x, float y, float z, float diameter, int color)
        {
            return Shape(name, PrimitiveType.Cylinder, new Vector3(x, y, z), new Vector3(diameter, .001f, diameter), color);
        }

        private Transform Shape(string name, PrimitiveType type, Vector3 pos, Vector3 size, int color)
        {
            var go = GameObject.CreatePrimitive(type);
            go.name = name;
            go.transform.SetParent(root, false);
            go.transform.localPosition = pos;
            go.transform.localScale = size;
            Object.Destroy(go.GetComponent<Collider>());
            Paint(go.GetComponent<Renderer>(), color);
            return go.transform;
        }

        private void Paint(Renderer renderer, int rgb, bool striped = false)
        {
            renderer.sharedMaterial = surface;
            var block = new MaterialPropertyBlock();
            block.SetColor(Tint, new Color32((byte)(rgb >> 16), (byte)(rgb >> 8), (byte)rgb, 255));
            block.SetFloat(BallStripes, striped ? 1 : 0);
            renderer.SetPropertyBlock(block);
        }

        public void Orbit(float degrees) => yaw = Mathf.Repeat(yaw + degrees, 360);

        public void ResetOrbit() => yaw = 25;

        public void Draw(Round r, Rect viewport)
        {
            var rotation = Quaternion.Euler(55, yaw, 0);
            camera.transform.SetPositionAndRotation(rotation * (Vector3.back * 25), rotation);
            // Project the entire wooden frame onto camera right/up, including the flag height.
            Vector3 right = camera.transform.right, up = camera.transform.up;
            float w = (float)Round.HalfWidth + Border, l = (float)Round.HalfLength + Border;
            float halfX = Mathf.Abs(right.x) * w + Mathf.Abs(right.z) * l;
            float halfY = Mathf.Abs(up.x) * w + Mathf.Abs(up.z) * l + .80f;
            float fit = 1.10f * Mathf.Max(halfY, halfX * viewport.height / viewport.width);
            float unitsPerPixel = 2 * fit / viewport.height;
            camera.orthographicSize = unitsPerPixel * Screen.height / 2;
            Vector2 offset = viewport.center - new Vector2(Screen.width, Screen.height) * .5f;
            camera.transform.position -= (right * offset.x + up * offset.y) * unitsPerPixel;

            if (shownBuild != r.Build)
            {
                Paint(ballRenderer, 0xFFFFED, r.Build == StartBuild.BounceBall);
                shownBuild = r.Build;
            }
            bool holed = r.State == Phase.Holed;
            ball.gameObject.SetActive(!holed);
            shadow.gameObject.SetActive(!holed);
            var pos = new Vector3((float)r.X, (float)Round.BallRadius + .012f, (float)r.Z);
            ball.position = pos;
            shadow.position = new Vector3(pos.x + .035f, .015f, pos.z + .025f);
            float a = (float)r.Angle * Mathf.Deg2Rad;
            var direction = new Vector3(Mathf.Sin(a), 0, Mathf.Cos(a));
            for (int i = 0; i < dots.Length; i++)
            {
                var p = new Vector3(pos.x, .025f, pos.z) + direction * (.26f + i * .19f);
                dots[i].position = p;
                dots[i].gameObject.SetActive(r.State == Phase.Aiming &&
                    Mathf.Abs(p.x) < Round.HalfWidth && Mathf.Abs(p.z) < Round.HalfLength);
            }
        }
    }
}
