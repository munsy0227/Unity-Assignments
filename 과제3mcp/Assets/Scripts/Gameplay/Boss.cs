using UnityEngine;

namespace RebornBoss
{
    public sealed class Boss
    {
        public const int MaxHealth = 500;
        public const float Radius = 24f;
        private const float BaseY = 144f;
        private static readonly float[] FrameSeconds =
        {
            0.12f, 0.1f, 0.1f, 0.09f, 0.08f, 0.14f, 0.16f, 0.12f, 0.12f
        };

        private double animationSeconds;
        private float poseSeconds;
        private float defeatSeconds;
        private float hurtSeconds;
        private float castSeconds;
        private float shotTimer = 0.85f;
        private int volleyIndex;
        private bool defeating;

        public BossType Type { get; }
        public float X { get; private set; } = 240f;
        public float Y { get; private set; } = BaseY;
        public int Health { get; private set; } = MaxHealth;
        public bool PhaseTwo { get; private set; }
        public bool Visible => defeating ? defeatSeconds < 1.12f : Health > 0;
        public float DisplaySize => 64f * (78f / (Type == BossType.Lillian ? 58f : Type == BossType.Vivian ? 60f : 56f));
        public int Row { get; private set; } = 7;
        public int Column
        {
            get
            {
                int frame = (int)(poseSeconds / FrameSeconds[Row]);
                return Row <= 2 || Row == 5 ? frame % 4 : Mathf.Min(frame, 3);
            }
        }

        internal Boss(BossType type)
        {
            Type = type;
        }

        private void SetPose(int row)
        {
            if (Row != row)
            {
                Row = row;
                poseSeconds = 0f;
            }
        }

        internal int Damage(int amount)
        {
            int applied = Mathf.Clamp(amount, 0, Health);
            Health -= applied;
            if (applied > 0 && !defeating && castSeconds <= 0f && hurtSeconds <= 0f)
            {
                hurtSeconds = 0.32f;
                SetPose(4);
                poseSeconds = 0f;
            }
            return applied;
        }

        internal bool AdvancePhase(BulletManager bullets)
        {
            if (Health == 0 || PhaseTwo || Health > MaxHealth / 2)
            {
                return false;
            }
            PhaseTwo = true;
            shotTimer = 1f;
            volleyIndex = 0;
            bullets.ClearEnemy();
            return true;
        }

        internal void BeginDefeat()
        {
            if (!defeating)
            {
                defeating = true;
                SetPose(6);
            }
        }

        internal void UpdatePresentation(float seconds)
        {
            poseSeconds += seconds;
            if (defeating)
            {
                defeatSeconds += seconds;
                if (defeatSeconds >= 0.64f)
                {
                    SetPose(8);
                    poseSeconds = defeatSeconds - 0.64f;
                }
            }
            else if (Row == 7 && poseSeconds >= 0.48f)
            {
                SetPose(0);
            }
        }

        internal void Update(float seconds, BulletManager bullets, float playerX, float playerY)
        {
            if (Health == 0 || defeating)
            {
                return;
            }
            animationSeconds += seconds;
            poseSeconds += seconds;
            hurtSeconds = Mathf.Max(0f, hurtSeconds - seconds);
            castSeconds = Mathf.Max(0f, castSeconds - seconds);
            float turnTime = 2f * Mathf.PI * (float)animationSeconds;
            float movement = turnTime / 10.5f;
            X = 240f + 100f * Mathf.Sin(movement);
            Y = BaseY + 12f * Mathf.Sin(turnTime / 7.5f);
            shotTimer -= seconds;
            while (shotTimer <= 0.000001f)
            {
                shotTimer += FireVolley(bullets, playerX, playerY);
                volleyIndex = (volleyIndex + 1) % (PhaseTwo ? 12 : 8);
                // Finish a cast before accepting another cast or hit pose.
                if (castSeconds <= 0f)
                {
                    castSeconds = 0.36f;
                    hurtSeconds = 0f;
                    SetPose(3);
                    poseSeconds = 0f;
                }
            }
            SetPose(castSeconds > 0f ? 3 : hurtSeconds > 0f ? 4 : Mathf.Cos(movement) < 0f ? 1 : 2);
        }

        private float FireVolley(BulletManager bullets, float playerX, float playerY)
        {
            int attacksPerRound = PhaseTwo ? 3 : 2;
            int attack = volleyIndex % attacksPerRound;
            int round = volleyIndex / attacksPerRound;
            bool first = attack == 0;
            bool area = first == PhaseTwo;
            bool right = round % 2 != 0;
            const float clearance = Radius + 14f;
            bool canFire = new Vector2(playerX - X, playerY - Y).sqrMagnitude >= clearance * clearance;

            void Fan(float targetX, float targetY, int count, float step, float speed,
                bool needle = false, bool orb = false)
            {
                if (canFire)
                {
                    bullets.Fan(X, Y, targetX, targetY, count, step, speed, needle, orb);
                }
            }

            if (attack == 2)
            {
                if (Type == BossType.Lillian)
                {
                    Fan(X + (right ? 132f : -132f), Y + 250f, 13, 5.5f, 150f);
                    return 0.46f;
                }
                if (Type == BossType.Vivian)
                {
                    Fan(playerX + (right ? 55f : -55f), playerY, 11, 10f, 95f, orb: true);
                    return 0.53f;
                }
                Fan(X - (right ? 164f : 105f), Y + 260f, 7, 7f, 202f, true);
                Fan(X + (right ? 105f : 164f), Y + 260f, 7, 7f, 202f, true);
                return 0.40f;
            }

            if (Type == BossType.Lillian)
            {
                if (area)
                {
                    if (canFire)
                    {
                        AddOrbRing(bullets, round);
                    }
                    return PhaseTwo ? 0.64f : 1.02f;
                }
                Fan(playerX, playerY, PhaseTwo ? 9 : 7, 8f, PhaseTwo ? 178f : 155f);
                return PhaseTwo ? 0.84f : 0.68f;
            }

            if (Type == BossType.Vivian)
            {
                if (PhaseTwo)
                {
                    if (first)
                    {
                        Fan(playerX + 126f, playerY, 7, 8f, 158f, true);
                        Fan(playerX - 126f, playerY, 7, 8f, 158f, true);
                        return 0.74f;
                    }
                    Fan(playerX, playerY, 5, 7f, 205f);
                    return 0.52f;
                }
                if (first)
                {
                    Fan(playerX, playerY, 5, 6f, 163f, true);
                    return 0.54f;
                }
                Fan(playerX + (right ? -72f : 72f), playerY, 5, 13f, 144f);
                return 0.83f;
            }

            if (area)
            {
                if (canFire)
                {
                    AddMoonLanes(bullets, right);
                }
                return PhaseTwo ? 0.70f : 0.90f;
            }
            if (PhaseTwo)
            {
                Fan(playerX, playerY, 11, 7f, 218f, true);
                Fan(playerX + (right ? 80f : -80f), playerY, 6, 13f, 192f);
                return 0.42f;
            }
            Fan(playerX, playerY, 7, 9f, 180f, true);
            return 0.70f;
        }

        private void AddOrbRing(BulletManager bullets, int round)
        {
            int count = PhaseTwo ? 24 : 12;
            float rotation = round * (PhaseTwo ? 4f : 7f);
            float speed = PhaseTwo ? 138f : 115f;
            for (int i = 0; i < count; i++)
            {
                float angle = (rotation + 360f * i / count) * Mathf.Deg2Rad;
                bullets.Items.Add(new Bullet(X, Y, Mathf.Sin(angle) * speed, Mathf.Cos(angle) * speed, orb: true));
            }
        }

        private void AddMoonLanes(BulletManager bullets, bool right)
        {
            int lanes = PhaseTwo ? 19 : 15;
            int middle = lanes / 2;
            int gap = middle + (right ? 2 : -2);
            float spacing = PhaseTwo ? 24f : 31f;
            float speed = PhaseTwo ? 220f : 168f;
            float center = 240f + (PhaseTwo ? (right ? 48f : -48f) : 0f);
            float dy = 520f - Y;
            for (int lane = 0; lane < lanes; lane++)
            {
                if (Mathf.Abs(lane - gap) <= 1)
                {
                    continue;
                }
                float dx = center + (lane - middle) * spacing - X;
                float scale = speed / Mathf.Sqrt(dx * dx + dy * dy);
                bullets.Items.Add(new Bullet(X, Y, dx * scale, dy * scale, orb: true));
            }
        }
    }
}
