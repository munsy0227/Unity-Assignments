using UnityEngine;

namespace RebornBoss
{
    public sealed class Player
    {
        public const float Radius = 4f;
        public const float RenderScale = 51f / 35f;
        public const float RenderWidth = 32f * RenderScale;
        public const float RenderHeight = 48f * RenderScale;
        public const float ShotOffset = RenderHeight * 0.5f + 8f;
        public const int MaxHealth = 5;
        public const int MaxBombs = 5;
        public const int MaxPower = 4;
        public const int PowerPerLevel = 10;
        public const int MaxPowerPoints = MaxPower * PowerPerLevel;

        private float animationSeconds;
        private Vector2 velocity;

        public float X { get; private set; } = 240f;
        public float Y { get; private set; } = 520f;
        public int Health { get; private set; } = 3;
        public int Bombs { get; private set; } = 3;
        public int PowerPoints { get; private set; }
        public int Power => PowerPoints / PowerPerLevel;
        public float InvulnerabilitySeconds { get; private set; }
        public bool CheatInvulnerable { get; private set; }
        public bool Slow { get; private set; }
        public bool Visible => Health > 0 && (int)(InvulnerabilitySeconds * 12f) % 2 == 0;
        public int Row { get; private set; }
        public int Column => (int)(animationSeconds / (Row == 0 ? 0.12f : Row == 3 ? 0.09f : 0.10f)) % 4;

        internal void Update(float seconds, float x, float y, bool slow, bool shooting)
        {
            InvulnerabilitySeconds = Mathf.Max(0f, InvulnerabilitySeconds - seconds);
            Slow = slow;
            if (x != 0f || y != 0f)
            {
                float speed = slow ? 100f : 240f;
                velocity = Vector2.ClampMagnitude(velocity, speed);
                Vector2 direction = new Vector2(x, y);
                Vector2 target = direction * speed / direction.magnitude;
                // Integrate acceleration analytically so diagonals and frame rates agree.
                float decay = Mathf.Exp(-seconds / 0.045f);
                Vector2 distance = target * seconds + (velocity - target) * (0.045f * (1f - decay));
                velocity = target + (velocity - target) * decay;
                X += distance.x;
                Y += distance.y;
            }
            else
            {
                velocity = Vector2.zero;
            }

            const float halfWidth = RenderWidth * 0.5f;
            const float halfHeight = RenderHeight * 0.5f;
            X = Mathf.Clamp(X, halfWidth, 480f - halfWidth);
            Y = Mathf.Clamp(Y, halfHeight, 600f - halfHeight);
            if ((X == halfWidth && velocity.x < 0f) || (X == 480f - halfWidth && velocity.x > 0f))
            {
                velocity.x = 0f;
            }
            if ((Y == halfHeight && velocity.y < 0f) || (Y == 600f - halfHeight && velocity.y > 0f))
            {
                velocity.y = 0f;
            }

            int row = velocity.x < -1f ? 1 : velocity.x > 1f ? 2 : shooting ? 3 : 0;
            animationSeconds = row == Row ? animationSeconds + seconds : seconds;
            Row = row;
        }

        internal bool Damage()
        {
            if (CheatInvulnerable || InvulnerabilitySeconds > 0f || Health == 0)
            {
                return false;
            }
            Health--;
            InvulnerabilitySeconds = 1.5f;
            return true;
        }

        internal void ApplyFullCheat()
        {
            PowerPoints = MaxPowerPoints;
            CheatInvulnerable = true;
        }

        internal bool UseBomb()
        {
            if (Bombs == 0 || Health == 0)
            {
                return false;
            }
            Bombs--;
            InvulnerabilitySeconds = Mathf.Max(InvulnerabilitySeconds, 1f);
            return true;
        }

        internal bool Heal()
        {
            if (Health == 0 || Health >= MaxHealth)
            {
                return false;
            }
            Health++;
            return true;
        }

        internal bool AddBomb()
        {
            if (Health == 0 || Bombs >= MaxBombs)
            {
                return false;
            }
            Bombs++;
            return true;
        }

        internal bool AddPower()
        {
            if (Health == 0 || PowerPoints >= MaxPowerPoints)
            {
                return false;
            }
            PowerPoints++;
            return true;
        }
    }
}
