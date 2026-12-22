using System;
using System.Collections.Generic;
using UnityEngine;

namespace FallenBell
{
    public static class KnightArt
    {
        private static readonly Dictionary<string, Sprite[]> Clips = new();

        public static Sprite[] Get(string key)
        {
            if (Clips.TryGetValue(key, out Sprite[] frames) && frames[0] != null)
            {
                return frames;
            }

            // Original top-left pixel coordinates: left, top, right, bottom, foot X, ground Y.
            // Keep the ground line fixed through a stride, including frames with both boots airborne.
            frames = key switch
            {
                "idle" => Slice("Idle", 392,
                    (0, 0, 768, 512, 438, 457), (768, 0, 1536, 512, 1206, 457),
                    (0, 512, 768, 1024, 438, 969), (768, 512, 1536, 1024, 1206, 969)),
                "run" => Slice("Run", 350,
                    (0, 0, 535, 362, 263, 338), (535, 0, 1086, 362, 820, 334),
                    (0, 362, 535, 724, 278, 704), (535, 362, 1086, 724, 821, 714),
                    (0, 724, 535, 1086, 282, 1049), (535, 724, 1086, 1086, 825, 1050),
                    (0, 1086, 535, 1448, 286, 1432), (535, 1086, 1086, 1448, 826, 1438)),
                "jump" => Slice("Flight", 390,
                    (0, 0, 768, 496, 360, 469), (768, 0, 1536, 456, 1134, 450)),
                "fall" => Slice("Flight", 390,
                    (0, 496, 768, 1024, 373, 986), (768, 456, 1536, 1024, 1120, 1003)),
                "dash" => Slice("Dodge", 421,
                    (0, 0, 718, 512, 336, 445), (718, 0, 1536, 512, 1096, 435)),
                "hurt" => Slice("Dodge", 421,
                    (0, 512, 768, 1024, 396, 966), (768, 512, 1536, 1024, 1124, 966)),
                "slash1" => Slice("Downcut", 372,
                    (0, 0, 768, 512, 385, 485), (768, 0, 1536, 512, 1140, 485),
                    (0, 512, 800, 1024, 309, 968), (800, 512, 1536, 1024, 1083, 968)),
                "slash2" => Slice("Upcut", 383,
                    (0, 0, 768, 512, 355, 434), (768, 0, 1536, 452, 1101, 433),
                    (0, 512, 768, 1024, 337, 974), (768, 452, 1536, 1024, 1135, 978)),
                "heal" => Slice("Prayer", 428,
                    (0, 0, 768, 512, 432, 462), (768, 0, 1536, 512, 1152, 461),
                    (0, 512, 768, 1024, 401, 962), (768, 512, 1536, 1024, 1140, 962)),
                "dead" => Slice("Defeat", 435,
                    (0, 0, 768, 576, 392, 505), (768, 0, 1536, 576, 1124, 499),
                    (0, 576, 768, 1024, 355, 931), (768, 576, 1536, 1024, 1090, 923)),
                _ => throw new ArgumentOutOfRangeException(nameof(key), key, "Unknown knight animation")
            };
            Clips[key] = frames;
            return frames;
        }

        private static Sprite[] Slice(string atlas, int standingHeight,
            params (int left, int top, int right, int bottom, int foot, int ground)[] cells)
        {
            var texture = Resources.Load<Texture2D>("Bell/Knight/" + atlas);
            if (texture == null)
            {
                throw new InvalidOperationException($"Missing knight atlas: {atlas}");
            }

            int sourceWidth = atlas == "Run" ? 1086 : 1536;
            int sourceHeight = atlas == "Run" ? 1448 : 1024;
            float scaleX = (float)texture.width / sourceWidth;
            float scaleY = (float)texture.height / sourceHeight;
            var frames = new Sprite[cells.Length];
            for (int i = 0; i < cells.Length; i++)
            {
                var cell = cells[i];
                var rect = Rect.MinMaxRect(cell.left * scaleX, (sourceHeight - cell.bottom) * scaleY,
                    cell.right * scaleX, (sourceHeight - cell.top) * scaleY);
                var pivot = new Vector2((cell.foot - cell.left) * scaleX / rect.width,
                    (cell.bottom - cell.ground) * scaleY / rect.height);
                frames[i] = Sprite.Create(texture, rect, pivot, standingHeight * scaleY, 0, SpriteMeshType.FullRect);
                frames[i].name = $"{atlas}_{cell.left}_{cell.top}";
            }

            return frames;
        }
    }
}
