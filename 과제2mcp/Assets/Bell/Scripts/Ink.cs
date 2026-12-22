using System;
using System.Collections.Generic;
using UnityEngine;
using Object = UnityEngine.Object;

namespace FallenBell
{
    // A reusable set of renderers. The simulation never depends on the order or number of draws.
    internal sealed class Ink : IDisposable
    {
        public static readonly Color Soul = new(0.17f, 0.91f, 1f);
        public static readonly Color Ember = new(1, 0.38f, 0.13f);
        public static readonly Color Gold = new(1, 0.82f, 0.43f);

        public readonly Sprite Mist;
        public readonly Sprite Spark;
        public readonly Sprite Halo;
        public readonly Sprite Solid;
        public readonly Sprite Cut;
        private readonly Transform root;
        private readonly List<SpriteRenderer> pool = new(350);
        private readonly List<Object> owned = new();
        private int used;
        private int lastCount;

        public Ink(Transform root)
        {
            this.root = root;
            Mist = Brush(128, (x, y) =>
            {
                float d = Mathf.Max(0, 1 - Mathf.Sqrt(x * x + y * y));
                return d * d * (3 - 2 * d);
            });
            Spark = Brush(64, (x, y) =>
            {
                float d = Mathf.Abs(x) + Mathf.Abs(y);
                return Mathf.Clamp01((1 - d) * 5);
            });
            Halo = Brush(192, (x, y) =>
            {
                float r = Mathf.Sqrt(x * x + y * y);
                return Mathf.Clamp01(1 - Mathf.Abs(r - 0.94f) * 48);
            });
            Cut = Brush(256, (x, y) =>
            {
                float r = Mathf.Sqrt(x * x + y * y);
                float taper = Mathf.Clamp01((x - 0.25f) * 1.65f);
                return Mathf.Clamp01(1 - Mathf.Abs(r - 0.9f) * 12 / Mathf.Max(0.01f, taper)) * taper;
            });
            Solid = Brush(4, (x, y) => 1);
        }

        private Sprite Brush(int size, Func<float, float, float> shape)
        {
            var texture = new Texture2D(size, size, TextureFormat.RGBA32, false)
            {
                wrapMode = TextureWrapMode.Clamp,
                name = "Bell brush"
            };
            var pixels = new Color32[size * size];
            for (int y = 0; y < size; y++)
            {
                for (int x = 0; x < size; x++)
                {
                    float a = shape((2f * x + 1) / size - 1, (2f * y + 1) / size - 1);
                    pixels[y * size + x] = new Color32(255, 255, 255, (byte)(a * 255));
                }
            }
            texture.SetPixels32(pixels);
            texture.Apply(false, true);
            owned.Add(texture);
            return Slice(texture, 0, 0, size, size, 0.5f, 0.5f, size);
        }

        public Sprite Slice(Texture2D texture, int x, int top, int width, int height, float pivotX, float pivotY, float ppu)
        {
            var rect = new Rect(x, texture.height - top - height, width, height);
            var sprite = Sprite.Create(texture, rect, new Vector2(pivotX, pivotY), ppu, 0, SpriteMeshType.FullRect);
            owned.Add(sprite);
            return sprite;
        }

        public static Texture2D Load(string key)
        {
            return Resources.Load<Texture2D>("Bell/World/" + key);
        }

        public Sprite Plate(string key, float pivotY = 0.5f)
        {
            Texture2D t = Load(key);
            return Slice(t, 0, 0, t.width, t.height, 0.5f, pivotY, t.height);
        }

        public void Stamp(Sprite sprite, Vector2 pos, float scale, int order, Color color, bool flip = false, float angle = 0)
        {
            Draw(sprite, pos, scale, scale, order, color, flip, angle);
        }

        public void Draw(Sprite sprite, Vector2 pos, float sx, float sy, int order, Color color,
            bool flip = false, float angle = 0)
        {
            if (color.a <= 0 || sx <= 0 || sy <= 0)
            {
                return;
            }
            if (used == pool.Count)
            {
                var item = new GameObject("Paint");
                item.transform.SetParent(root, false);
                pool.Add(item.AddComponent<SpriteRenderer>());
            }
            var renderer = pool[used++];
            if (!renderer.enabled)
            {
                renderer.enabled = true;
            }
            renderer.sprite = sprite;
            renderer.flipX = flip;
            renderer.color = color;
            renderer.sortingOrder = order;
            Transform t = renderer.transform;
            t.SetPositionAndRotation(pos, Quaternion.Euler(0, 0, angle));
            t.localScale = new Vector3(sx, sy, 1);
        }

        public void EndFrame()
        {
            for (int i = used; i < lastCount; i++)
            {
                pool[i].enabled = false;
            }
            lastCount = used;
            used = 0;
        }

        public static Color Fade(Color color, float alpha)
        {
            color.a = Mathf.Clamp01(alpha);
            return color;
        }

        public void Glow(Vector2 center, float diameter, Color color, float intensity, int layer = 50)
        {
            Stamp(Mist, center, diameter, layer, Fade(color, intensity));
        }

        public void Segment(Vector2 a, Vector2 b, float thickness, Color color, int order)
        {
            Vector2 diff = b - a;
            Draw(Solid, (a + b) * 0.5f, diff.magnitude, thickness, order, color, false,
                Mathf.Atan2(diff.y, diff.x) * Mathf.Rad2Deg);
        }

        public void Dispose()
        {
            foreach (var item in owned)
            {
                Object.Destroy(item);
            }
            owned.Clear();
        }
    }
}
