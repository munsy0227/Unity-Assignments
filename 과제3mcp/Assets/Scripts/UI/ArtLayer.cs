using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace RebornBoss
{
    // One mesh per consecutive run of the same texture, including an entire bullet pattern.
    [RequireComponent(typeof(CanvasRenderer))]
    internal sealed class ArtLayer : MaskableGraphic
    {
        private struct Quad
        {
            public Vector2 Center, Right, Up;
            public Rect UV;
            public Color32 Bottom, Top;
        }

        private readonly List<Quad> quads = new(4);
        private Texture2D image;
        public override Texture mainTexture => image;

        public void Begin(Texture2D texture)
        {
            if (image != texture)
            {
                image = texture;
                SetMaterialDirty();
            }
            quads.Clear();
            SetVerticesDirty();
        }

        public void Add(Vector2 center, Vector2 right, Vector2 up, Rect uv, Color32 bottom, Color32 top)
        {
            quads.Add(new Quad
            {
                Center = center,
                Right = right,
                Up = up,
                UV = uv,
                Bottom = bottom,
                Top = top
            });
        }

        protected override void OnPopulateMesh(VertexHelper mesh)
        {
            mesh.Clear();
            foreach (var q in quads)
            {
                int start = mesh.currentVertCount;
                Vector2 left = q.Center - q.Right;
                Vector2 right = q.Center + q.Right;
                mesh.AddVert(left - q.Up, q.Bottom, q.UV.min);
                mesh.AddVert(left + q.Up, q.Top, new Vector2(q.UV.xMin, q.UV.yMax));
                mesh.AddVert(right + q.Up, q.Top, q.UV.max);
                mesh.AddVert(right - q.Up, q.Bottom, new Vector2(q.UV.xMax, q.UV.yMin));
                mesh.AddTriangle(start, start + 1, start + 2);
                mesh.AddTriangle(start + 2, start + 3, start);
            }
        }
    }
}
