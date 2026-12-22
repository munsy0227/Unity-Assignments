using UnityEngine;
using static FallenBell.Ink;

namespace FallenBell
{
    internal sealed class Kingdom
    {
        private readonly Ink ink;
        private readonly int index;
        private readonly Sprite horizon;
        private readonly Sprite sanctuary;
        private readonly Sprite court;
        private readonly Sprite causeway;
        private readonly Sprite crypt;
        private readonly Sprite slab;
        private readonly Sprite coffin;
        private readonly Sprite thorns;
        private readonly Sprite railing;
        private readonly Sprite shrine;
        private readonly Sprite angel;
        private readonly Sprite lamp;
        private readonly Sprite standard;
        private readonly Sprite tree;
        private readonly Sprite window;
        private readonly Sprite column;
        private readonly Sprite belfry;
        private readonly Color scenery;
        private readonly Color haze;
        private readonly Color weather;

        public Kingdom(Ink painter, int stage)
        {
            ink = painter;
            index = stage;
            horizon = ink.Plate(Course.Scenes[stage]);
            sanctuary = ink.Plate(stage == 0 ? "Procession" : stage == 1 ? "Chancel" : "Ashes");
            court = ink.Plate(stage == 0 ? "GroveCourt" : stage == 1 ? "TideCourt" : "Throne");
            belfry = ink.Plate("Belfry", 0);
            var green = Load("Causeway");
            var blue = Load("Crypt");
            causeway = ink.Slice(green, 24, 80, 1812, 703, 0.5f, 0.944f, 1812);
            crypt = ink.Slice(blue, 21, 173, 1818, 618, 0.5f, 0.979f, 1818);
            var pieces = Load("Relics");
            slab = ink.Slice(pieces, 12, 0, 2148, 186, 0.5f, 0.866f, 2148);
            coffin = ink.Slice(pieces, 18, 190, 2136, 182, 0.5f, 0.91f, 2136);
            thorns = ink.Slice(pieces, 15, 380, 2140, 154, 0.5f, 0, 2140);
            railing = ink.Slice(pieces, 6, 542, 2160, 181, 0.5f, 0, 2160);
            var relics = Load("Shrines");
            shrine = ink.Slice(relics, 84, 0, 482, 724, 0.5f, 0, 724);
            angel = ink.Slice(relics, 646, 0, 450, 724, 0.5f, 0, 724);
            lamp = ink.Slice(relics, 1230, 0, 283, 724, 0.5f, 0, 724);
            standard = ink.Slice(relics, 1652, 0, 391, 724, 0.5f, 0, 724);
            var arches = Load("Grove");
            tree = ink.Slice(arches, 0, 0, 1175, 724, 0.5f, 0, 724);
            window = ink.Slice(arches, 1192, 0, 572, 724, 0.5f, 0, 724);
            column = ink.Slice(arches, 1820, 0, 352, 724, 0.4f, 0, 724);
            scenery = index == 0 ? new Color(0.78f, 0.88f, 0.88f) :
                index == 1 ? new Color(0.68f, 0.75f, 0.95f) : new Color(1, 0.71f, 0.66f);
            haze = index == 0 ? new Color(0.57f, 0.78f, 0.75f) :
                index == 1 ? new Color(0.43f, 0.66f, 0.93f) : new Color(0.91f, 0.48f, 0.38f);
            weather = index == 0 ? Gold : index == 1 ? new Color(0.81f, 0.92f, 1) : Ember;
        }

        public void Paint(Journey run, Vector2 camera, float halfWidth, float halfHeight, float ringing)
        {
            float time = run.Tick * Journey.Dt + ringing;
            var map = run.Map;
            float margin = halfWidth + 2;
            Sky(camera, halfWidth, halfHeight, map, time);

            foreach (var p in map.Ground)
            {
                if (p.Right < camera.x - margin || p.Left > camera.x + margin)
                {
                    continue;
                }
                if (p.Safe)
                {
                    Bridge(p, p == map.Boss.Home, time);
                }
                else
                {
                    Floating(p, time);
                }
            }

            foreach (Vector2 pos in map.Thorns)
            {
                if (Mathf.Abs(pos.x - camera.x) < margin)
                {
                    ink.Draw(thorns, pos, 2.18f, 8, 6, Color.white);
                    ink.Draw(ink.Mist, pos, 2.6f, 0.56f, 7, Fade(Ember, 0.38f));
                }
            }
            foreach (Vector2 pos in map.Wisps)
            {
                if (Mathf.Abs(pos.x - camera.x) < margin)
                {
                    Wisp(pos + Vector2.up * (0.14f * Mathf.Sin(3 * time)), time);
                }
            }
            for (int i = 1; i <= 2; i++)
            {
                var center = new Vector2(map.Bells[i], 0);
                if (Mathf.Abs(center.x - camera.x) < margin)
                {
                    ink.Stamp(shrine, center, 3.25f, -4, Color.white);
                    var at = center + Vector2.up * 1.57f;
                    ink.Glow(at, 3, i <= run.Checkpoint ? Soul : Gold, 0.45f, -3);
                    if (i <= run.Checkpoint)
                    {
                        Wisp(at, time);
                    }
                }
            }

            if (Mathf.Abs(map.Exit - camera.x) < margin + 4)
            {
                float size = index == 2 ? 6.3f : 4.7f;
                ink.Stamp(belfry, new Vector2(map.Exit, map.BelfryHeight), size, -7, Color.white);
                if (map.Boss.Dead)
                {
                    ink.Glow(new Vector2(map.Exit, map.BelfryHeight + size * 0.42f), 5, Gold, 0.36f, -6);
                }
                if (ringing > 0 && index == 2)
                {
                    ReleaseSouls(run.Hero.Center, new Vector2(map.Exit, map.BelfryHeight + 2.6f), ringing);
                }
            }

            foreach (var enemy in map.Enemies)
            {
                if (enemy.Warden && !enemy.Dead && enemy.Barrier > run.MinX && Mathf.Abs(enemy.Barrier - camera.x) < margin)
                {
                    Seal(enemy.Barrier, time, Ember);
                }
            }
            if (run.InArena)
            {
                Seal(map.Arena, time, Gold);
                Seal(map.Arena + Journey.ArenaWidth, time, Gold);
            }
            if (index == 1)
            {
                Water(camera.x, halfWidth, run.Tide, time);
            }
            Motes(camera, halfWidth, halfHeight, time);
        }

        private void ReleaseSouls(Vector2 origin, Vector2 bell, float time)
        {
            for (int i = 0; i < 39; i++)
            {
                float age = time - i * 0.053f;
                if (age <= 0)
                {
                    continue;
                }
                float ascent = Mathf.Clamp01(age * 1.6f);
                var p = Vector2.Lerp(origin, bell, ascent);
                float spread = Mathf.Max(0, age - 0.625f);
                float drift = Mathf.Sin(i * 16.14f);
                p.x += drift * (0.52f * Mathf.Sin(ascent * Mathf.PI) + spread * 2.35f);
                p.y += spread * (1.15f + i % 5 * 0.31f) + 0.24f * Mathf.Sin(spread * 4.7f + i) * spread;
                float brightness = Mathf.Clamp01(age * 4) * Mathf.Clamp01(4.4f - age);
                Color color = Color.Lerp(Soul, Gold, spread * 0.48f);
                ink.Glow(p, 0.96f, color, brightness * 0.71f, 60);
                ink.Draw(ink.Spark, p, 0.1f, 0.22f, 61, Fade(Color.white, brightness), false, -drift * 27);
            }
        }

        private void Sky(Vector2 camera, float width, float height, Course map, float time)
        {
            float x = camera.x;
            float size = Mathf.Max(height * 2 + 0.9f, width * 0.96f + 0.5f);
            float pan = Mathf.Min(3.3f, size * 1.14f - width - 0.15f);
            float distance = x / map.Arena;
            // Keep the painted sky inside the overscan, including the climb and impact shake.
            float slack = Mathf.Max(0, size * 0.5f - height - 0.23f);
            float verticalPan = Mathf.Clamp(0.16f * (2 - camera.y), -slack, slack);
            var sky = new Vector2(x - Mathf.Sin(x * 0.043f - 0.64f) * pan, camera.y + verticalPan);
            float journey = Mathf.SmoothStep(0, 1, Mathf.InverseLerp(map.InnerGate - 10, map.InnerGate + 18, x));
            float change = Mathf.SmoothStep(0, 1, Mathf.InverseLerp(map.OuterGate + 12, map.OuterGate + 52, x));
            if (journey < 1)
            {
                ink.Stamp(horizon, sky, size, -101, Color.white);
            }
            if (journey > 0 && change < 1)
            {
                float v = Mathf.InverseLerp(map.InnerGate - 10, map.OuterGate + 52, x);
                ink.Stamp(sanctuary, new Vector2(x + pan * (1 - 2 * v), sky.y), size, -100, Fade(Color.white, journey));
            }
            float slide = Mathf.Sin(x * 0.046f) * pan * Mathf.Clamp01((1 - distance) * 10);
            float shift = index == 1 ? Mathf.Max(-slack, verticalPan - 0.22f) : verticalPan;
            ink.Stamp(court, new Vector2(x + slide, camera.y + shift), size, -99, Fade(Color.white, change));
            // A separate, slower layer passes behind the bridge.
            int span = Mathf.FloorToInt(x * 0.48f / 14f);
            for (int i = span - 1; i <= span + 1; i++)
            {
                float px = 14 * i - 3.5f + x * 0.52f;
                if (Mathf.Abs(px - x) > width + 8 || x > map.Arena - 8)
                {
                    continue;
                }
                int kind = Mathf.Abs(i * 7 + index) % 5;
                var prop = kind switch
                {
                    0 when index == 0 => tree,
                    1 => angel,
                    2 when index != 2 => window,
                    3 when index == 0 => tree,
                    _ => column
                };
                float h = kind == 1 ? 6.8f : 9.2f + Mathf.Sin(i * 272.5f) * 1.1f;
                float fade = Mathf.Clamp01((map.Arena - 8 - x) * 0.12f);
                ink.Stamp(prop, new Vector2(px, -2.9f), h, -82, Fade(scenery, 0.73f * fade), i % 2 == 1);
            }
            ink.Draw(ink.Mist, new Vector2(x, 0.2f), width * 3, 7, -75, Fade(haze, 0.32f));
            for (int i = 0; i < 6; i++)
            {
                float dx = Mathf.Repeat(i * 7.15f + time * 0.32f - x * 0.3f, 38) - 19;
                ink.Draw(ink.Mist, new Vector2(x + dx, 0.7f + 1.9f * Mathf.Sin(i * 13)), 12, 1.6f,
                    -66, Fade(haze, 0.17f));
            }
        }

        private void Bridge(Ledge p, bool arena, float time)
        {
            int count = Mathf.Max(1, Mathf.RoundToInt(p.Width / 8.5f));
            float w = p.Width / count;
            for (int i = 0; i < count; i++)
            {
                var pos = new Vector2(p.Left + w * (i + 0.5f), p.Y);
                bool green = index == 0 && !arena;
                ink.Draw(green ? causeway : crypt, pos, w + 0.045f, green ? 11.6f : 13, 0, Color.white, i % 2 != 0);
                if (p.Width > 7.5f && ((int)p.Left + i) % 3 != 0)
                {
                    ink.Draw(railing, pos - Vector2.up * 0.09f, w, 9.6f, -14, scenery, i % 2 == 0);
                }
            }

            if (p.Width < 7.5f || arena)
            {
                return;
            }
            int style = Mathf.Abs(Mathf.FloorToInt(p.Left * 3.14f)) % 6;
            Vector2 site = new(p.Left + 0.85f, p.Y);
            if (style == 0 || p.Left < 0)
            {
                ink.Stamp(angel, site, 3.5f, -16, scenery);
            }
            if (index == 2 || style == 3)
            {
                ink.Stamp(standard, site + Vector2.right * 0.69f, 3.3f, -18, scenery);
            }
            if (style != 1)
            {
                var basePos = new Vector2(p.Right - 0.68f, p.Y);
                ink.Stamp(lamp, basePos, 2.2f, -8, Color.white);
                var flame = basePos + new Vector2(-0.02f, 1.66f);
                ink.Glow(flame, 1.45f, Gold, 0.47f + Mathf.Sin(time * 16) * 0.07f, -6);
                ink.Glow(flame, 0.36f, Color.white, 0.58f, -5);
            }
        }

        private void Floating(Ledge p, float time)
        {
            if (p.Gone)
            {
                if (p.Cracks > 130)
                {
                    ink.Draw(ink.Mist, new Vector2(p.Center, p.Base), p.Width, 0.23f, 1, Fade(Gold, 0.5f));
                }
                return;
            }
            float shake = p.Cracks > 0 ? 0.042f * Mathf.Sin(time * 92) : 0;
            var tint = p.Kind == Surface.Crumbling ? Color.Lerp(new Color(1, 0.86f, 0.69f), Ember, p.Cracks / 48f) : Color.white;
            var pos = new Vector2(p.Center, p.Y + shake);
            bool gilded = p.Kind == Surface.Floating || index > 0 && p.Kind == Surface.Perch;
            ink.Draw(gilded ? coffin : slab, pos, p.Width, gilded ? 6 : 6.5f, 3, tint);
            if (p.Kind == Surface.Crumbling)
            {
                for (int i = 1; i <= 3; i++)
                {
                    float fraction = Mathf.Repeat(i * 0.389f + time * 1.25f, 1);
                    ink.Draw(ink.Solid, pos + new Vector2(Mathf.Sin(i * 10) * p.Width * 0.34f, -0.24f - fraction * fraction),
                        0.065f, 0.071f, 4, Fade(tint, 1 - fraction), false, time * 140);
                }
            }
        }

        private void Wisp(Vector2 pos, float time)
        {
            ink.Glow(pos, 1.45f, Soul, 0.66f);
            ink.Draw(ink.Spark, pos, 0.15f, 0.34f, 52, Color.white, false, 13 * Mathf.Sin(time * 2));
            ink.Stamp(ink.Halo, pos, 0.48f + 0.07f * Mathf.Sin(time * 4), 51, Fade(Soul, 0.61f));
        }

        private void Seal(float x, float time, Color color)
        {
            var pos = new Vector2(x, 2.85f);
            ink.Draw(ink.Mist, pos, 0.98f, 9, 4, Fade(color, 0.62f));
            ink.Draw(ink.Solid, pos, 0.023f, 5.7f, 5, Fade(color, 0.85f));
            for (int i = 0; i < 8; i++)
            {
                float dy = Mathf.Repeat(time + i * 0.8f, 6);
                ink.Draw(ink.Spark, new Vector2(x, dy), 0.13f, 0.29f, 6, Fade(Gold, 1 - dy / 6));
            }
        }

        private void Water(float x, float width, float y, float t)
        {
            ink.Draw(ink.Solid, new Vector2(x, y - 3), width * 2.1f, 6, 63, new Color(0.04f, 0.22f, 0.38f, 0.72f));
            for (int i = 0; i < 28; i++)
            {
                float ox = Mathf.Repeat(i * 2.72f + t * 0.46f - x, 2 * width + 2) - width - 1;
                float dy = 0.045f * Mathf.Sin(i * 8 + t * 2.6f);
                ink.Draw(ink.Mist, new Vector2(x + ox, y + dy), 2.75f, 0.14f, 64, Fade(haze, 0.66f));
                ink.Draw(ink.Mist, new Vector2(x + ox, y - 0.18f - i % 6 * 0.17f), 1.6f, 0.035f, 65, Fade(Soul, 0.44f));
            }
        }

        private void Motes(Vector2 camera, float w, float h, float t)
        {
            for (int i = 0; i < 42; i++)
            {
                float px = Mathf.Repeat(i * 1.513f - t * 0.47f - camera.x * 0.8f, w * 2) - w;
                float py = Mathf.Repeat(i * 3.75f + t * (index == 0 ? -0.38f : 0.57f), h * 2) - h;
                var pt = camera + new Vector2(px + 0.3f * Mathf.Sin(i + t), py);
                float strength = 0.5f + 0.35f * Mathf.Sin(2 * t + i);
                ink.Draw(ink.Spark, pt, 0.022f + i % 4 * 0.01f, 0.068f, 71, Fade(weather, strength), false, t * 80 + i * 132);
                if (i % 4 == 1)
                {
                    ink.Glow(pt, 0.29f, weather, strength * 0.45f, 70);
                }
            }
        }
    }
}
