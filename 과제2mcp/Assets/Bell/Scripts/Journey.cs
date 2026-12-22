using System;
using System.Collections.Generic;
using UnityEngine;

namespace FallenBell
{
    public enum Attack
    {
        Bolt,
        Roots,
        Wave,
        Fissure,
        Stone
    }

    public sealed class Threat
    {
        public readonly Attack Kind;
        public Vector2 Position;
        public readonly Vector2 Velocity;
        public readonly int Damage;
        public int Ticks;
        public int Warning;

        public Threat(Attack kind, Vector2 pos, Vector2 velocity, int damage, int ticks, int warning = 0)
        {
            Kind = kind;
            Position = pos;
            Velocity = velocity;
            Damage = damage;
            Ticks = ticks;
            Warning = warning;
        }

        public bool Step(Journey game)
        {
            if (Warning > 0)
            {
                if (--Warning == 0)
                {
                    game.Signal("rock", Position - Vector2.up * 7);
                }
                return false;
            }
            Position += Velocity * Journey.Dt;
            Vector2 diff = game.Hero.Center - Position;
            var halfWidth = Kind == Attack.Bolt ? 0.37f : Kind == Attack.Stone ? 0.64f : 0.49f;
            if (Mathf.Abs(diff.x) < halfWidth && Mathf.Abs(diff.y) < (Kind == Attack.Bolt ? 0.62f : 0.86f))
            {
                game.Hero.Hit(game, Damage, Position.x);
                return true;
            }
            return --Ticks <= 0 || Position.y < -2;
        }
    }

    public sealed class Journey
    {
        public const int Hz = 60;
        public const float Dt = 1f / Hz;
        public const float ArenaWidth = 16;
        private static readonly string[] Memories =
        {
            "“어머니가 밤새 저 등불을 달아 두셨어요.”",
            "“아이야, 다리의 불빛만 따라오렴.”",
            "“종을 치지 말라는 전갈이 왔습니다. 공주님이 돌아가신 날이었죠.”",
            "“줄을 끊어도 물속에서 종이 울렸어요.”",
            "“폐하께선 아직도 아이의 저녁을 차리라 하신다.”",
            "“아버지, 이제 저도 집에 가고 싶어요.”"
        };

        public readonly Course Map;
        public readonly Knight Hero;
        public readonly List<Threat> Projectiles = new();
        public event Action<string, Vector2, int> OnSignal;
        public int Tick { get; private set; }
        public int Checkpoint { get; private set; }
        public bool InArena { get; private set; }
        public bool Finished { get; private set; }
        public int Defeated { get; private set; }
        public float MinX { get; private set; }
        public float MaxX { get; private set; }
        public string Message { get; private set; }
        public int MessageTicks { get; private set; }
        public float Tide => -1.42f + 0.42f * Mathf.Sin(Tick * 0.026f);
        public bool AtExit => Map.Boss.Dead && exitTimer == 0 && Hero.Position.x >= Map.Exit - 1.85f
            && Hero.Ground != null && Hero.Position.y >= Map.BelfryHeight - 0.01f;
        public int NextHint { get; private set; }

        private readonly int[] falling;
        private bool crossedMist;
        private int mistTicks;
        private int exitTimer;

        public Journey(int index, int checkpoint = 0)
        {
            Map = new Course(index);
            Checkpoint = Mathf.Clamp(checkpoint, 0, 2);
            falling = new int[Map.Faults.Count];
            float x = Map.Bells[Checkpoint];
            Hero = new Knight(x, Map.Ground.Find(item => item.Safe && item.Contains(x)));
            MinX = Checkpoint == 0 ? -2 : x - 4.45f;
            UpdateWalls();
            while (NextHint < Map.Hints.Count && Map.Hints[NextHint].x < x - 1)
            {
                NextHint++;
            }
        }

        public Journey Retry()
        {
            return new Journey(Map.Index, Checkpoint);
        }

        public void Step(PlayerInput input)
        {
            if (Finished || Hero.Life.Dead)
            {
                return;
            }
            Tick++;
            if (MessageTicks > 0)
            {
                MessageTicks--;
            }
            foreach (var ledge in Map.Ground)
            {
                ledge.Step(Tick, ledge == Hero.Ground);
                if (ledge.Cracks == 1)
                {
                    Signal("crumble", new Vector2(ledge.Center, ledge.Y));
                }
            }
            Hero.Step(this, input);
            if (Hero.Life.Dead)
            {
                return;
            }
            HandleTravel(input.Interact);
            foreach (var enemy in Map.Enemies)
            {
                if (enemy.Home.Right > MinX && enemy.Home.Left < MaxX + 0.5f)
                {
                    enemy.Step(this);
                }
            }
            UpdateHazards();
        }

        public void Signal(string name, Vector2 position, int direction = 0)
        {
            OnSignal?.Invoke(name, position, direction);
        }

        public void Note(string message, int ticks = 160)
        {
            Message = message;
            MessageTicks = ticks;
        }

        public void Slain(Enemy enemy)
        {
            Defeated++;
            if (enemy.Boss)
            {
                InArena = false;
                Projectiles.Clear();
                Signal("bossdeath", enemy.Heart);
                Note(Course.BossNames[Map.Index] + "의 영혼이 검에 깃들었습니다", 170);
                exitTimer = 80;
            }
            else
            {
                Hero.Life.Absorb(15);
                Signal("kill", enemy.Heart);
                Signal("soul", enemy.Heart);
                if (enemy.Warden)
                {
                    Signal("seal", new Vector2(enemy.Barrier, enemy.Home.Y + 1));
                    Note("봉인이 풀렸습니다", 100);
                }
            }
            UpdateWalls();
        }

        public void Shockwave(Enemy enemy)
        {
            var kind = Map.Index == 0 ? Attack.Roots : Map.Index == 1 ? Attack.Wave : Attack.Fissure;
            float speed = Map.Index == 0 ? 6.8f : 8.2f;
            float offset = kind == Attack.Wave ? 0.54f : 0.29f;
            foreach (int side in BothSides)
            {
                var origin = enemy.Position + new Vector2(side * 0.8f, offset);
                Projectiles.Add(new Threat(kind, origin, new Vector2(side * speed, 0), 22, 135));
            }
            Signal("wave", enemy.Position);
        }

        public void FallingStone(float x, float y, int warning)
        {
            Projectiles.Add(new Threat(Attack.Stone, new Vector2(x, y + 7), Vector2.down * 14, 18, 32, warning));
        }

        public bool IsSafe(Vector2 pos)
        {
            if (pos.x < MinX || pos.x > MaxX)
            {
                return false;
            }
            foreach (var thorns in Map.Thorns)
            {
                if (Mathf.Abs(thorns.x - pos.x) < 1.45f)
                {
                    return false;
                }
            }
            return true;
        }

        private static readonly int[] BothSides = { -1, 1 };

        private void UpdateWalls()
        {
            MaxX = Map.Boss.Dead ? Map.Exit + 2 : Map.Arena + ArenaWidth - 0.4f;
            foreach (var foe in Map.Enemies)
            {
                if (!foe.Dead && foe.Warden && foe.Barrier > MinX)
                {
                    MaxX = Mathf.Min(MaxX, foe.Barrier - 0.3f);
                }
            }
        }

        private void HandleTravel(bool interact)
        {
            float x = Hero.Position.x;
            if (NextHint < Map.Hints.Count && x >= Map.Hints[NextHint].x)
            {
                Note(Map.Hints[NextHint++].text, 220);
            }
            if (Hero.Life.Souls < Life.LeapCost && Hero.Ground != null && Hero.Ground.Safe
                && Hero.Ground.Right - x < 3.8f && !InArena && !Map.Boss.Dead)
            {
                Note("영혼 10이 찰 때까지 기다리거나 점프 정점에서 대시하세요", 95);
            }

            for (int i = Map.Wisps.Count - 1; i >= 0; i--)
            {
                Vector2 wisp = Map.Wisps[i];
                if ((Hero.Center - wisp).sqrMagnitude < 1.15f)
                {
                    int before = Hero.Life.Souls;
                    Hero.Life.Absorb(20);
                    Map.Wisps.RemoveAt(i);
                    Signal("soul", wisp);
                    int gain = Hero.Life.Souls - before;
                    string echo = Memories[Map.Index * 2 + (wisp.x > Map.Bells[1] ? 1 : 0)];
                    Note(gain == 0 ? echo : $"{echo}     +{gain} SP", 236);
                }
            }

            if (Checkpoint < 2 && x > Map.Bells[Checkpoint + 1] - 0.8f)
            {
                Checkpoint++;
                float bell = Map.Bells[Checkpoint];
                MinX = bell - 4.45f;
                Hero.Life.Rest();
                Projectiles.Clear();
                Signal("bell", new Vector2(bell, 1.4f));
                Note(Checkpoint == 1 ? "작은 종이 울립니다     ·     체력 회복" : "마지막 쉼터     ·     불빛 너머에 수호자가 있습니다", 148);
            }
            else if (Checkpoint > 0 && !InArena && interact && Mathf.Abs(x - Map.Bells[Checkpoint]) < 1.5f)
            {
                Hero.Life.Rest();
                Signal("bell", new Vector2(Map.Bells[Checkpoint], 1.4f));
                Note("종소리에 몸을 맡깁니다", 90);
            }

            if (!crossedMist && x >= Map.Arena + 1.2f)
            {
                crossedMist = true;
                InArena = true;
                MinX = Map.Arena + 0.3f;
                MessageTicks = 0;
                Projectiles.Clear();
                Signal("arena", Map.Boss.Position);
            }
            if (exitTimer > 0)
            {
                exitTimer--;
            }
            if (AtExit && interact)
            {
                Signal(Map.Index == 2 ? "finalbell" : "bell", new Vector2(Map.Exit, Map.BelfryHeight + 2.4f));
                Finished = true;
            }

            if (mistTicks > 0)
            {
                mistTicks--;
            }
            if (x >= MaxX - 0.1f && MaxX < Map.Arena && mistTicks == 0)
            {
                Note("봉인의 주인을 먼저 쓰러뜨리세요", 92);
                mistTicks = 180;
            }
        }

        private void UpdateHazards()
        {
            Vector2 pos = Hero.Position;
            foreach (var thorn in Map.Thorns)
            {
                if (Mathf.Abs(pos.x - thorn.x) < 1.02f && Mathf.Abs(pos.y - thorn.y) < 0.56f)
                {
                    Hero.Hit(this, 14, thorn.x);
                }
            }
            for (int i = 0; i < falling.Length; i++)
            {
                if (falling[i] > 0)
                {
                    falling[i]--;
                }
                else if (Mathf.Abs(pos.x - Map.Faults[i].x) < 2.7f)
                {
                    falling[i] = 141;
                    FallingStone(Map.Faults[i].x, Map.Faults[i].y, 38);
                }
            }
            for (int i = Projectiles.Count - 1; i >= 0; i--)
            {
                if (Projectiles[i].Step(this))
                {
                    Projectiles.RemoveAt(i);
                }
            }
        }
    }
}
