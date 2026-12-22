using UnityEngine;

namespace FallenBell
{
    public enum Intent
    {
        Approach,
        Prepare,
        Strike,
        Recover,
        Fallen
    }

    public sealed class Enemy
    {
        public readonly int Type;
        public readonly Ledge Home;
        public readonly bool Boss;
        public readonly bool Warden;
        public readonly int MaxHealth;
        public readonly float Height;
        public readonly float Radius;

        public int Health { get; private set; }
        public Vector2 Position { get; private set; }
        public int Facing { get; private set; } = -1;
        public Intent Action { get; private set; }
        public int Age { get; private set; }
        public int Duration { get; private set; }
        public int Wound { get; private set; }
        public bool Moving { get; private set; }
        public bool Sweep { get; private set; }
        public Vector2 Target { get; private set; }
        public float Progress => Mathf.Clamp01((float)Age / Mathf.Max(1, Duration));
        public bool Dead => Health <= 0;
        public bool Archer => !Boss && Type == 1;
        public bool Enraged => Boss && Health <= MaxHealth / 2;
        public float Barrier => Home.Right - 1;
        public Vector2 Heart => Position + Vector2.up * (Height * 0.47f);
        public Vector2 Muzzle => Position + new Vector2(0.52f * Facing, 0.73f) * Height;
        public bool Guarding => !Boss && Type == 2 && Action == Intent.Approach;

        private int lastSwing = -1;
        private int pattern;
        private bool connected;

        public Enemy(int type, Ledge ground, float x, bool boss = false, bool warden = false)
        {
            Type = type;
            Home = ground;
            Boss = boss;
            Warden = warden;
            Position = new Vector2(x, ground.Y);
            Height = Boss ? (type == 0 ? 3.75f : 3.48f) : (warden ? 2.04f : 1.56f + 0.08f * type);
            Radius = Height * (boss ? 0.22f : 0.19f);
            MaxHealth = boss ? 910 + type * 230 : warden ? 158 + type * 19 : 62 + type * 11;
            Health = MaxHealth;
        }

        public void Step(Journey game)
        {
            if (Dead)
            {
                Age++;
                return;
            }
            if (Boss && !game.InArena)
            {
                return;
            }
            var player = game.Hero;
            float dx = player.Position.x - Position.x;
            if (!Boss && Mathf.Abs(dx) > 14)
            {
                Start(Intent.Approach, 0);
                Moving = false;
                return;
            }
            Age++;
            if (Wound > 0)
            {
                Wound--;
            }

            if (player.Striking && player.StrikeId != lastSwing && player.InRange(this))
            {
                TakeHit(game, player, dx);
                if (Dead)
                {
                    return;
                }
            }
            Moving = false;
            switch (Action)
            {
                case Intent.Approach:
                    Approach(game, dx);
                    break;
                case Intent.Prepare:
                    if (Archer && Age < Duration - 19)
                    {
                        Target = player.Center;
                    }
                    if (Age >= Duration)
                    {
                        Launch(game);
                    }
                    break;
                case Intent.Strike:
                    Strike(game);
                    if (Age >= Duration)
                    {
                        Start(Intent.Recover, Boss ? (Enraged ? 62 : 78) : Archer ? 79 : 56);
                    }
                    break;
                case Intent.Recover:
                    if (Age >= Duration)
                    {
                        Start(Intent.Approach, 0);
                    }
                    break;
            }
        }

        private void TakeHit(Journey game, Knight player, float dx)
        {
            lastSwing = player.StrikeId;
            bool blocked = Guarding && dx * Facing > 0;
            int damage = player.SecondHit ? 28 : 20;
            if (blocked)
            {
                damage = 5;
            }
            else if (Boss && Action != Intent.Recover)
            {
                damage = damage * 2 / 3;
            }
            Health = Mathf.Max(0, Health - damage);
            Wound = 9;
            Vector2 contact = Heart + Vector2.right * Mathf.Clamp(dx * 0.45f, -Radius, Radius);
            game.Signal(blocked ? "block" : "hit", contact, player.Facing);
            if (Boss)
            {
                player.Life.Absorb(3);
            }
            else if (!blocked && Action != Intent.Strike)
            {
                Move(player.Facing * 0.13f);
            }
            if (Dead)
            {
                Start(Intent.Fallen, Boss ? 105 : 33);
                game.Slain(this);
            }
        }

        private void Approach(Journey game, float dx)
        {
            if (Mathf.Abs(dx) > 0.05f)
            {
                Facing = dx < 0 ? -1 : 1;
            }
            float distance = Mathf.Abs(dx);
            float reach = Boss ? 3.15f : Archer ? 8.4f : Height * 0.82f;
            if (distance <= reach || (Boss && Age > 95))
            {
                Target = game.Hero.Center;
                Sweep = Boss && Type != 0 && (pattern % 2 == 1 || distance > 5);
                if (Type == 2 && Enraged && Boss && pattern % 3 == 2)
                {
                    game.FallingStone(Target.x, Home.Y, 60);
                }
                int windup = Boss ? (Enraged ? 44 : 55) : Archer ? 67 : Type == 0 ? 40 : 47;
                Start(Intent.Prepare, windup);
                game.Signal("warn", Heart, Facing);
            }
            else if (distance < 7.6f || Boss || Warden)
            {
                float speed = Boss ? 2.45f : Type == 0 ? 1.75f : 1.4f;
                if (Wound == 0 || Boss)
                {
                    Move(speed * Facing * Journey.Dt);
                }
            }
        }

        private void Launch(Journey game)
        {
            Start(Intent.Strike, Boss ? (Sweep ? 25 : 43) : 15);
            connected = false;
            pattern++;
            if (Archer)
            {
                var velocity = (Target - Muzzle).normalized * 8.4f;
                game.Projectiles.Add(new Threat(Attack.Bolt, Muzzle, velocity, 16, 97));
                game.Signal("shot", Muzzle, Facing);
            }
            else if (Boss && !Sweep)
            {
                game.Signal("slam", Position + Vector2.right * Facing * 1.5f, Facing);
                game.Shockwave(this);
            }
            else
            {
                game.Signal("cut", Heart, Facing);
            }
        }

        private void Strike(Journey game)
        {
            if (Archer)
            {
                return;
            }
            if (Sweep && Age < 21)
            {
                Move(Facing * Journey.Dt * (Enraged ? 14 : 11));
            }
            if (Boss && !Sweep && Enraged && Age == 40 && Type != 1)
            {
                game.Shockwave(this);
            }
            if (connected || Age > (Sweep ? 20 : 10))
            {
                return;
            }

            var player = game.Hero;
            float along = (player.Position.x - Position.x) * Facing;
            float dy = player.Position.y - Position.y;
            float range = Boss ? (Sweep ? 3.15f : 2.15f) : Height * 0.89f;
            float top = Sweep ? 1.78f : Boss && Type != 0 ? 1.35f : 1.08f;
            if (along >= -Radius && along < range && dy < top && dy > -1.15f)
            {
                player.Hit(game, Boss ? 29 : Type == 0 ? 14 : 19, Position.x);
                connected = true;
            }
        }

        private void Start(Intent next, int duration)
        {
            Action = next;
            Duration = duration;
            Age = 0;
        }

        private void Move(float amount)
        {
            float min = Home.Left + (Boss ? 1.45f : 0.56f);
            float max = Boss ? Home.Left + 14.6f : Home.Right - (Warden ? 1.7f : 0.56f);
            float x = Mathf.Clamp(Position.x + amount, min, max);
            Moving = Mathf.Abs(x - Position.x) > 0.001f;
            Position = new Vector2(x, Position.y);
        }
    }
}
