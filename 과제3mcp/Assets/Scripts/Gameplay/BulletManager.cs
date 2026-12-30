using System.Collections.Generic;
using UnityEngine;

namespace RebornBoss
{
    public struct Bullet
    {
        public const float RenderScale = 1.25f;
        public float X { get; private set; }
        public float Y { get; private set; }
        public float VelocityX { get; }
        public float VelocityY { get; }
        public bool Enemy => Volley == 0;
        public bool Orb { get; }
        public bool Needle { get; }
        public int Volley { get; }
        public float Radius => 5f;
        public float HeadingRadians => VelocityX * VelocityX + VelocityY * VelocityY <= 0.000001f
            ? 0f : Mathf.Atan2(VelocityX, -VelocityY);
        internal bool Outside => X < -20f || X > 500f || Y < -20f || Y > 620f;

        internal Bullet(float x, float y, float vx, float vy, int volley = 0, bool needle = false, bool orb = false)
        {
            X = x;
            Y = y;
            VelocityX = vx;
            VelocityY = vy;
            Volley = volley;
            Needle = needle;
            Orb = orb;
        }

        internal void Move(float seconds)
        {
            X += VelocityX * seconds;
            Y += VelocityY * seconds;
        }
    }

    internal sealed class BulletManager
    {
        internal readonly List<Bullet> Items = new List<Bullet>(256);
        private float shotTimer;
        private int playerVolley;

        internal bool Update(float seconds, bool shooting, Player player)
        {
            int kept = 0;
            for (int i = 0; i < Items.Count; i++)
            {
                Bullet bullet = Items[i];
                bullet.Move(seconds);
                if (!bullet.Outside)
                {
                    Items[kept++] = bullet;
                }
            }
            Items.RemoveRange(kept, Items.Count - kept);
            shotTimer -= seconds;
            if (!shooting)
            {
                shotTimer = Mathf.Max(0f, shotTimer);
                return false;
            }

            bool fired = false;
            while (shotTimer <= 0.000001f)
            {
                playerVolley++;
                for (int i = -player.Power; i <= player.Power; i++)
                {
                    float angle = i * 4f * Mathf.Deg2Rad;
                    Items.Add(new Bullet(player.X, player.Y - Player.ShotOffset,
                        Mathf.Sin(angle) * 600f, -Mathf.Cos(angle) * 600f, playerVolley));
                }
                shotTimer += 0.12f;
                fired = true;
            }
            return fired;
        }

        internal void Fan(float x, float y, float targetX, float targetY, int count,
            float stepDegrees, float speed, bool needle = false, bool orb = false)
        {
            float dx = targetX - x;
            float dy = targetY - y;
            float direction = dx * dx + dy * dy <= 0.000001f ? Mathf.PI * 0.5f : Mathf.Atan2(dy, dx);
            float step = stepDegrees * Mathf.Deg2Rad;
            for (int i = 0; i < count; i++)
            {
                float angle = direction + (i - (count - 1) * 0.5f) * step;
                Items.Add(new Bullet(x, y, Mathf.Cos(angle) * speed, Mathf.Sin(angle) * speed,
                    needle: needle, orb: orb));
            }
        }

        internal void ClearEnemy()
        {
            Items.RemoveAll(bullet => bullet.Enemy);
        }
    }
}
