using UnityEngine;

namespace FallenBell
{
    public sealed class Knight
    {
        public const float Speed = 5.4f;
        public const float Height = 1.53f;
        public const int SwingTicks = 23;
        public const int DashTicks = 11;
        public const int DashDelay = 42;

        public readonly Life Life = new();
        public Vector2 Position { get; private set; }
        public Vector2 Velocity { get; private set; }
        public Ledge Ground { get; private set; }
        public int Facing { get; private set; } = 1;
        public int Swing { get; private set; }
        public int StrikeId { get; private set; }
        public int Dash { get; private set; }
        public int DashCooldown { get; private set; }
        public int Healing { get; private set; }
        public int Hurt { get; private set; }
        public int Grace { get; private set; }
        public bool SecondHit { get; private set; }
        public bool AirJump { get; private set; }
        public bool Vulnerable => !Life.Dead && Grace == 0 && Dash == 0;
        public bool Striking => Swing >= 8 && Swing <= 17;
        public bool Running => Ground != null && Mathf.Abs(Velocity.x) > 0.7f;
        public Vector2 Center => Position + Vector2.up * 0.72f;
        public int Footsteps { get; private set; }

        private int comboWindow;
        private int coyote;
        private int jumpBuffer;
        private int swingBuffer;
        private int mendDelay;
        private int stepClock;
        private int airTime;
        private int recovery;
        private Vector2 safePlace;

        public Knight(float x, Ledge ground)
        {
            Ground = ground;
            safePlace = Position = new Vector2(x, ground.Y);
            Grace = 48;
        }

        public void Step(Journey game, PlayerInput input)
        {
            Life.Tick();
            AdvanceTimers();
            if (recovery > 0)
            {
                recovery--;
                input = default;
            }
            var velocity = Velocity;
            var pos = Position;

            if (Ground != null)
            {
                pos.y = Ground.Y;
                if (Ground.Gone)
                {
                    Ground = null;
                }
                coyote = 6;
                airTime = 0;
            }

            if (input.Down && input.Jump && Ground?.Kind == Surface.Perch)
            {
                pos.y -= 0.15f;
                velocity.y = -3;
                Ground = null;
                jumpBuffer = coyote = 0;
                input.Jump = false;
            }
            if (input.Jump)
            {
                jumpBuffer = 7;
            }
            if (input.Attack)
            {
                swingBuffer = 6;
            }

            if (Hurt == 0 && Dash == 0)
            {
                if (input.Move != 0 && Swing == 0)
                {
                    Facing = input.Move;
                }

                if (input.Dash && DashCooldown == 0)
                {
                    Dash = DashTicks;
                    DashCooldown = DashDelay;
                    Healing = Swing = swingBuffer = 0;
                    game.Signal("dash", Center, Facing);
                }
                else
                {
                    if (jumpBuffer > 0)
                    {
                        bool basic = Ground != null || coyote > 0;
                        if (basic || (AirJump && Life.TryLeap()))
                        {
                            game.Signal(basic ? "jump" : "doublejump", pos);
                            AirJump = basic;
                            Ground = null;
                            jumpBuffer = coyote = 0;
                            velocity.y = basic ? 11.5f : 10.8f;
                        }
                    }
                    if (input.Heal && mendDelay == 0 && Swing == 0)
                    {
                        if (Life.TryMend())
                        {
                            Healing = 24;
                            mendDelay = 58;
                            game.Signal("heal", Center);
                        }
                        else
                        {
                            game.Note(Life.Health == Life.Capacity ? "체력이 가득 찼습니다" : "회복에 영혼 30이 필요합니다", 65);
                        }
                    }
                    if (swingBuffer > 0 && Swing == 0 && Healing == 0)
                    {
                        SecondHit = comboWindow > 0 && !SecondHit;
                        Swing = SwingTicks;
                        comboWindow = 42;
                        StrikeId++;
                        swingBuffer = 0;
                    }
                    if (Swing == 17)
                    {
                        game.Signal(SecondHit ? "swing2" : "swing", Center, Facing);
                    }
                }
                float speed = Healing > 0 ? 0.32f : Swing > 0 && Ground != null ? 0.52f : 1f;
                velocity.x = Mathf.MoveTowards(velocity.x, input.Move * Speed * speed, Ground != null ? 1.55f : 0.85f);
            }
            else if (Hurt > 0)
            {
                velocity.x = Mathf.MoveTowards(velocity.x, 0, 0.36f);
            }

            if (Dash > 0)
            {
                velocity.x = Facing * 14.8f;
                velocity.y = 0;
            }
            else
            {
                velocity.y = Mathf.Max(-17, velocity.y - 28 * Journey.Dt);
            }

            float lastY = pos.y;
            pos += velocity * Journey.Dt;
            pos.x = Mathf.Clamp(pos.x, game.MinX, game.MaxX);
            Ledge landing = null;
            if (velocity.y <= 0)
            {
                foreach (var ledge in game.Map.Ground)
                {
                    if (!ledge.Contains(pos.x, 0.17f) || lastY < ledge.LastY - 0.055f || pos.y > ledge.Y + 0.01f)
                    {
                        continue;
                    }
                    if (landing == null || ledge.Y > landing.Y)
                    {
                        landing = ledge;
                    }
                }
            }

            if (landing == null)
            {
                if (Ground != null)
                {
                    AirJump = true;
                }
                airTime++;
            }
            else
            {
                pos.y = landing.Y;
                velocity.y = 0;
                if (Ground == null && airTime > 9)
                {
                    game.Signal("land", pos);
                }
                if (landing.Safe && landing.Contains(pos.x, -Mathf.Min(1.85f, landing.Width * 0.42f)) && game.IsSafe(pos))
                {
                    safePlace = pos;
                }
                AirJump = true;
            }

            Ground = landing;
            Position = pos;
            Velocity = velocity;
            if (Running && Dash == 0 && Hurt == 0)
            {
                if (++stepClock >= 16)
                {
                    stepClock = 0;
                    Footsteps++;
                    game.Signal("step", Position);
                }
            }
            else
            {
                stepClock = 0;
            }
            if (pos.y < -2.6f)
            {
                Fall(game);
            }
        }

        public void Hit(Journey game, int damage, float sourceX)
        {
            if (!Vulnerable)
            {
                return;
            }
            Life.Damage(damage);
            game.Signal("hurt", Center);
            Hurt = 12;
            Grace = 57;
            Swing = Healing = swingBuffer = 0;
            Velocity = new Vector2(Position.x < sourceX ? -4.6f : 4.6f, 2.75f);
            Ground = null;
        }

        public bool InRange(Enemy enemy)
        {
            float ahead = (enemy.Position.x - Position.x) * Facing;
            float altitude = enemy.Position.y - Position.y;
            return ahead >= -enemy.Radius - 0.13f && ahead <= 1.85f + enemy.Radius
                && altitude <= 1.33f && altitude >= -enemy.Height + 0.14f;
        }

        private void Fall(Journey game)
        {
            if (!game.Map.Boss.Dead)
            {
                Life.Damage(17);
                game.Signal("hurt", Center);
            }
            Position = safePlace;
            Velocity = Vector2.zero;
            Grace = 80;
            recovery = 20;
            Hurt = Dash = Swing = Healing = jumpBuffer = swingBuffer = 0;
            game.Signal("return", Position);
        }

        private void AdvanceTimers()
        {
            if (Swing > 0)
            {
                Swing--;
            }
            if (Dash > 0)
            {
                Dash--;
            }
            if (DashCooldown > 0)
            {
                DashCooldown--;
            }
            if (Healing > 0)
            {
                Healing--;
            }
            if (mendDelay > 0)
            {
                mendDelay--;
            }
            if (Hurt > 0)
            {
                Hurt--;
            }
            if (Grace > 0)
            {
                Grace--;
            }
            if (comboWindow > 0)
            {
                comboWindow--;
            }
            if (jumpBuffer > 0)
            {
                jumpBuffer--;
            }
            if (swingBuffer > 0)
            {
                swingBuffer--;
            }
            if (coyote > 0)
            {
                coyote--;
            }
        }
    }
}
