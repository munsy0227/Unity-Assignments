using UnityEngine;

namespace RebornBoss
{
    public sealed class Mob
    {
        private static readonly (int Cell, int Health, float Interval, int Count, float Spacing,
            float Speed, float Offset, bool Needle, bool Orb)[] Stats =
        {
            (32, 5, 1.4f, 3, 8, 90, 0, false, false),
            (32, 6, 1.6f, 1, 8, 85, 0, false, false),
            (40, 8, 2.0f, 5, 12, 80, 0, false, false),
            (32, 7, 1.25f, 5, 7, 100, 0, false, false),
            (40, 8, 1.4f, 3, 9, 105, 14, false, false),
            (32, 8, 1.3f, 5, 6, 110, 0, false, true),
            (40, 7, 1.5f, 3, 7, 115, 18, true, false),
            (32, 6, 1.2f, 5, 7, 120, 0, true, false),
            (40, 8, 1.3f, 7, 8, 125, 0, false, true)
        };

        private readonly int[] damageVolleys = new int[8];
        private int hits;
        private float spawnX;
        private double animationSeconds;
        private float shotTimer;

        public const float Radius = 14f;
        public float X { get; private set; }
        public float Y { get; private set; }
        public int Health { get; private set; }
        public MobType Type { get; private set; }
        public bool Visible => Health > 0;
        public int Row => 0;
        public int Column => (int)(animationSeconds / 0.12f) % 4;
        public int CellSize => Stats[(int)Type].Cell;
        public float RenderSize => CellSize * 1.25f;
        internal bool Outside => Y > 600f + RenderSize * 0.5f;

        internal Mob(float x, MobType type)
        {
            Reset(x, type);
        }

        internal void Reset(float x, MobType type)
        {
            Type = type;
            spawnX = X = x;
            Y = -20f;
            Health = Stats[(int)type].Health;
            shotTimer = Stats[(int)type].Interval;
            animationSeconds = 0;
            hits = 0;
        }

        internal int DamageFromShot(int volley)
        {
            if (Health == 0)
            {
                return 0;
            }
            // Pellets from the same volley can arrive in different frames.
            if (volley != 0)
            {
                int used = 0;
                for (int i = 0; i < hits; i++)
                {
                    if (damageVolleys[i] == volley && ++used == 2)
                    {
                        return 0;
                    }
                }
                damageVolleys[hits++] = volley;
            }
            Health--;
            return 1;
        }

        private void Move(float t)
        {
            const float turn = 2f * Mathf.PI;
            switch (Type)
            {
                case MobType.Familiar:
                    X = spawnX + 48f * Mathf.Sin(turn * t / 3f);
                    Y = -20f + 50f * t;
                    break;
                case MobType.Guardian:
                    Y = t < 2f ? -20f + 85f * t : 150f + 85f * Mathf.Max(0f, t - 4.5f);
                    break;
                case MobType.BloomWisp:
                    X = spawnX + 88f * Mathf.Sin(turn * t / 4f);
                    Y = -20f + 55f * t;
                    break;
                case MobType.ThornFairy:
                    X = spawnX + 24f * Mathf.Sin(turn * Mathf.Clamp(t - 1.5f, 0f, 3f) / 3f);
                    Y = t < 1.5f ? -20f + 120f * t : 160f + 95f * Mathf.Max(0f, t - 4.5f);
                    break;
                case MobType.LotusImp:
                    X = spawnX + 52f * Mathf.Sin(turn * t / 2.8f);
                    Y = -20f + 52f * t + 10f * Mathf.Sin(turn * t / 1.4f);
                    break;
                case MobType.ReedArcher:
                    X = spawnX + (spawnX < 240f ? 28f : -28f) * t;
                    Y = -20f + 58f * t;
                    break;
                case MobType.PaperFamiliar:
                    X = spawnX + 72f * (2f / Mathf.PI) * Mathf.Asin(Mathf.Sin(turn * t / 2.4f));
                    Y = -20f + 72f * t;
                    break;
                case MobType.MoonSentinel:
                    X = spawnX + 64f * Mathf.Sin(turn * Mathf.Clamp(t - 1.8f, 0f, 3.2f) / 3.2f);
                    Y = t < 1.8f ? -20f + 100f * t : 160f + 100f * Mathf.Max(0f, t - 5f);
                    break;
                default:
                    Y = -20f + 60f * t;
                    break;
            }
            X = Mathf.Clamp(X, 32f, 448f);
        }

        private bool CanFire()
        {
            switch (Type)
            {
                case MobType.Guardian:
                    return animationSeconds >= 1.99999 && animationSeconds <= 4.50001;
                case MobType.ThornFairy:
                    return animationSeconds >= 1.49999 && animationSeconds <= 4.50001;
                case MobType.MoonSentinel:
                    return animationSeconds >= 1.79999 && animationSeconds <= 5.00001;
                default:
                    return true;
            }
        }

        internal void Update(float seconds, BulletManager bullets, float playerX, float playerY)
        {
            if (Health == 0)
            {
                return;
            }
            animationSeconds += seconds;
            Move((float)animationSeconds);
            if (Outside)
            {
                return;
            }
            shotTimer -= seconds;
            var stats = Stats[(int)Type];
            while (shotTimer <= 0.000001f)
            {
                shotTimer += stats.Interval;
                float sourceY = Y + RenderSize * 0.5f;
                if (!CanFire() || Y < 0f || sourceY > 600f || playerX < 0f || playerX > 480f
                    || playerY < Y || playerY > 600f)
                {
                    continue;
                }
                int origins = stats.Offset > 0f ? 2 : 1;
                for (int i = 0; i < origins; i++)
                {
                    float sourceX = X + (i == 0 ? -stats.Offset : stats.Offset);
                    if (sourceX >= 0f && sourceX <= 480f)
                    {
                        bullets.Fan(sourceX, sourceY, playerX, playerY,
                            stats.Count, stats.Spacing, stats.Speed, stats.Needle, stats.Orb);
                    }
                }
            }
        }
    }
}
