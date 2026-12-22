using System;
using System.Collections.Generic;
using UnityEngine;

namespace FallenBell
{
    public static class EnemyArt
    {
        private static readonly Dictionary<string, Sprite[]>[,] Clips = new Dictionary<string, Sprite[]>[3, 2];

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        private static void BeginPlayback()
        {
            Array.Clear(Clips, 0, Clips.Length);
        }

        public static Sprite[] Get(int stage, bool boss, string key)
        {
            if ((uint)stage >= Clips.GetLength(0))
            {
                throw new ArgumentOutOfRangeException(nameof(stage));
            }

            ref var clips = ref Clips[stage, boss ? 1 : 0];
            if (clips == null || clips["idle"][0] == null)
            {
                clips = boss ? Boss(stage) : Soldier(stage);
            }

            if (clips.TryGetValue(key, out var frames))
            {
                return frames;
            }

            throw new ArgumentOutOfRangeException(nameof(key), key, "Unknown enemy animation");
        }

        private static Dictionary<string, Sprite[]> Soldier(int stage)
        {
            Sprite[] poses = stage switch
            {
                0 => Sheet("Soldier", 380,
                    (0, 0, 395, 240, 392), (395, 0, 829, 620, 391), (829, 0, 1254, 1050, 393),
                    (0, 398, 447, 230, 829), (447, 398, 863, 650, 830), (863, 398, 1254, 1075, 830),
                    (0, 856, 452, 278, 1216), (452, 856, 868, 715, 1218), (868, 856, 1254, 1045, 1225)),
                1 => Sheet("BellKeeper", 403,
                    (0, 0, 388, 230, 409), (388, 0, 825, 609, 409), (825, 0, 1254, 1060, 408),
                    (0, 422, 418, 218, 818), (418, 422, 834, 648, 818), (834, 422, 1254, 1055, 818),
                    (0, 838, 445, 228, 1242), (445, 838, 819, 630, 1243), (819, 838, 1254, 1010, 1242)),
                _ => Sheet("Guard", 396,
                    (0, 0, 406, 225, 400), (406, 0, 845, 636, 398), (845, 0, 1254, 1039, 398),
                    (0, 411, 422, 225, 806), (422, 411, 874, 638, 807), (874, 411, 1254, 1070, 806),
                    (0, 836, 427, 266, 1206), (427, 836, 876, 722, 1205), (876, 836, 1254, 1090, 1207))
            };

            return new Dictionary<string, Sprite[]>
            {
                ["idle"] = new[] { poses[0] },
                ["walk"] = new[] { poses[1], poses[2], poses[3], poses[2] },
                ["windup"] = new[] { poses[4], poses[5] },
                ["strike"] = new[] { poses[6] },
                ["recover"] = new[] { poses[7] },
                ["hurt"] = new[] { poses[8] }
            };
        }

        private static Dictionary<string, Sprite[]> Boss(int stage)
        {
            Sprite[] poses;
            Sprite[] attack;
            if (stage == 0)
            {
                poses = Sheet("Guardian", 450,
                    (0, 0, 490, 267, 461), (490, 0, 1002, 749, 460), (1002, 0, 1536, 1265, 459),
                    (0, 490, 508, 248, 969), (508, 490, 985, 773, 970), (985, 490, 1536, 1270, 970));
                attack = Sheet("GuardianAttack", 436,
                    (0, 0, 507, 275, 485), (507, 0, 1015, 767, 485), (1015, 0, 1536, 1275, 485),
                    (0, 525, 507, 343, 977), (507, 525, 1024, 840, 976), (1024, 525, 1536, 1260, 976));
            }
            else if (stage == 1)
            {
                poses = Sheet("Abyss", 445,
                    (0, 0, 470, 235, 462), (470, 0, 1019, 770, 461), (1019, 0, 1536, 1259, 462),
                    (0, 503, 524, 236, 980), (524, 503, 1004, 780, 980), (1004, 503, 1536, 1253, 980));
                attack = Sheet("AbyssAttack", 432,
                    (0, 0, 521, 255, 483), (521, 0, 1030, 745, 482), (1030, 0, 1536, 1280, 482),
                    (0, 530, 468, 245, 949), (400, 530, 1104, 816, 944), (1020, 530, 1536, 1306, 950));
                Contour(attack[3],
                    (0, 530), (0, 955), (468, 955), (468, 835), (406, 757), (442, 690), (442, 530));
                Contour(attack[4],
                    (442, 530), (442, 690), (406, 757), (468, 835), (468, 950), (1022, 950), (1104, 530));
                Contour(attack[5],
                    (1104, 530), (1022, 950), (1022, 956), (1536, 956), (1536, 530));
            }
            else
            {
                poses = Sheet("King", 449,
                    (0, 0, 490, 211, 455), (490, 0, 1030, 763, 454), (1030, 0, 1536, 1265, 455),
                    (0, 498, 537, 266, 970), (537, 498, 1019, 745, 970), (1019, 498, 1536, 1269, 970));
                attack = Sheet("KingAttack", 435,
                    (0, 0, 523, 224, 468), (523, 0, 1014, 715, 467), (1014, 0, 1536, 1270, 467),
                    (0, 507, 486, 208, 954), (400, 507, 1018, 763, 953), (1018, 507, 1536, 1339, 956));
                Contour(attack[3],
                    (0, 507), (0, 960), (486, 960), (402, 775), (402, 507));
                Contour(attack[4],
                    (402, 507), (402, 775), (486, 959), (1018, 959), (1018, 507));
            }

            bool guardian = stage == 0;
            var clips = new Dictionary<string, Sprite[]>
            {
                ["idle"] = new[] { poses[0] },
                ["walk"] = new[] { poses[3], poses[4], poses[5], poses[4] },
                ["windup"] = guardian
                    ? new[] { attack[0], attack[1], attack[2] }
                    : new[] { attack[0], attack[1] },
                ["strike"] = new[] { guardian ? attack[3] : attack[2] },
                ["recover"] = guardian ? new[] { attack[4], poses[2] } : new[] { attack[5] },
                ["hurt"] = guardian ? new[] { attack[5], poses[1] } : new[] { poses[2] }
            };

            clips["windup2"] = guardian ? clips["windup"] : new[] { poses[1], attack[3] };
            clips["strike2"] = guardian ? clips["strike"] : new[] { attack[4] };
            clips["recover2"] = clips["recover"];
            return clips;
        }

        // Coordinates are measured from the top left. One unit is the standing height,
        // so kneeling and swinging change the silhouette without stretching the body.
        private static Sprite[] Sheet(string name, int standingHeight,
            params (int left, int top, int right, int footX, int footY)[] cuts)
        {
            var texture = Resources.Load<Texture2D>("Bell/Enemies/" + name);
            if (texture == null)
            {
                throw new InvalidOperationException($"Missing enemy atlas: {name}");
            }

            // Nine-frame soldier atlases are square. Boss atlases use two rows of three.
            int width = cuts.Length == 9 ? 1254 : 1536;
            int height = cuts.Length == 9 ? 1254 : 1024;
            float scaleX = (float)texture.width / width;
            float scaleY = (float)texture.height / height;
            var sprites = new Sprite[cuts.Length];
            for (int i = 0; i < cuts.Length; i++)
            {
                var cut = cuts[i];
                int bottom = cut.footY + 6;
                Debug.Assert(cut.left < cut.footX && cut.footX < cut.right && cut.right <= width &&
                             cut.top < cut.footY && bottom <= height, $"Invalid frame: {name}_{i}");
                var rect = Rect.MinMaxRect(cut.left * scaleX, (height - bottom) * scaleY,
                    cut.right * scaleX, (height - cut.top) * scaleY);
                var pivot = new Vector2((cut.footX - cut.left) * scaleX / rect.width,
                    (bottom - cut.footY) * scaleY / rect.height);
                sprites[i] = Sprite.Create(texture, rect, pivot, standingHeight * scaleY, 0, SpriteMeshType.FullRect);
                sprites[i].name = $"{name}_{i}";
            }
            return sprites;
        }

        // Spears and swords extend into the transparent space around the adjacent cape.
        // Trace the gutter on those frames only, keeping the source atlas intact.
        private static void Contour(Sprite sprite, params (int x, int y)[] points)
        {
            // Unity only accepts geometry edits during the player loop. Editor checks load rectangles.
            if (!Application.isPlaying)
            {
                return;
            }
            Rect rect = sprite.rect;
            float scaleX = sprite.texture.width / 1536f;
            float scaleY = sprite.texture.height / 1024f;
            var vertices = new Vector2[points.Length + 1];
            var indices = new ushort[points.Length * 3];
            vertices[0] = rect.size * 0.5f;
            for (int i = 0; i < points.Length; i++)
            {
                vertices[i + 1] = new Vector2(points[i].x * scaleX - rect.x, (1024 - points[i].y) * scaleY - rect.y);
                indices[3 * i] = 0;
                indices[3 * i + 1] = (ushort)(i + 1);
                indices[3 * i + 2] = (ushort)((i + 1) % points.Length + 1);
            }
            sprite.OverrideGeometry(vertices, indices);
        }
    }
}
