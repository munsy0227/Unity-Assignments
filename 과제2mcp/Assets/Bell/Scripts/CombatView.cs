using System.Collections.Generic;
using UnityEngine;
using static FallenBell.Ink;

namespace FallenBell
{
    internal sealed class CombatView
    {
        private readonly Ink ink;
        private readonly List<Pulse> pulses = new(32);
        private readonly Sprite root;
        private readonly Sprite boulder;
        private readonly Sprite wave;
        private readonly Sprite arrow;
        private readonly Sprite shard;

        private readonly struct Pulse
        {
            public readonly string Name;
            public readonly Vector2 At;
            public readonly int Started;
            public readonly int Direction;

            public Pulse(string name, Vector2 at, int started, int direction)
            {
                Name = name;
                At = at;
                Started = started;
                Direction = direction;
            }
        }

        public CombatView(Ink painter)
        {
            ink = painter;
            var threats = Load("Dangers");
            root = Strip(threats, 0);
            wave = Strip(threats, 1);
            boulder = Strip(threats, 2);
            arrow = Strip(threats, 3);
            shard = Strip(threats, 4);
        }

        private Sprite Strip(Texture2D t, int row)
        {
            int w = t.width / 5;
            return ink.Slice(t, w * row, 0, w, t.height, 0.5f, 0.5f, w);
        }

        public void Reset()
        {
            pulses.Clear();
        }

        public void React(string name, Vector2 at, int tick, int direction)
        {
            if (name is not ("step" or "warn" or "arena" or "shot" or "swing" or "swing2"))
            {
                pulses.Add(new Pulse(name, at, tick, direction));
            }
        }

        public void Draw(Journey run, Vector2 camera, float width, float dying, float ringing)
        {
            foreach (var enemy in run.Map.Enemies)
            {
                if (Mathf.Abs(enemy.Position.x - camera.x) < width + 4)
                {
                    Monster(enemy, run);
                }
            }
            foreach (var threat in run.Projectiles)
            {
                Danger(threat, run.Tick);
            }
            Player(run.Hero, run.Tick + Mathf.FloorToInt(ringing * Journey.Hz), dying, ringing);
            for (int i = pulses.Count - 1; i >= 0; i--)
            {
                var pulse = pulses[i];
                float age = (run.Tick - pulse.Started) * Journey.Dt + ringing;
                if (age > 1.4f)
                {
                    pulses.RemoveAt(i);
                }
                else
                {
                    Animate(pulse, age, run.Hero.Center);
                }
            }
        }

        private void Player(Knight hero, int tick, float dying, float ringing)
        {
            Vector2 pos = hero.Position;
            if (hero.Ground != null)
            {
                Shadow(pos, 1.45f);
            }

            string name;
            int frame;
            if (ringing > 0)
            {
                name = "idle";
                frame = tick / 13 % 4;
            }
            else if (hero.Life.Dead)
            {
                name = "dead";
                frame = Mathf.Min(3, Mathf.FloorToInt(dying * 8));
            }
            else if (hero.Hurt > 0)
            {
                name = "hurt";
                frame = hero.Hurt > 6 ? 0 : 1;
            }
            else if (hero.Dash > 0)
            {
                name = "dash";
                frame = hero.Dash > 5 ? 0 : 1;
            }
            else if (hero.Swing > 0)
            {
                name = hero.SecondHit ? "slash2" : "slash1";
                frame = hero.Swing > 17 ? 0 : hero.Swing > 13 ? 1 : hero.Swing > 7 ? 2 : 3;
            }
            else if (hero.Healing > 0)
            {
                name = "heal";
                frame = (24 - hero.Healing) / 6;
            }
            else if (hero.Ground == null)
            {
                name = hero.Velocity.y > 0 ? "jump" : "fall";
                frame = Mathf.Abs(hero.Velocity.y) > 5 == (name == "jump") ? 0 : 1;
            }
            else if (hero.Running)
            {
                name = "run";
                frame = tick / 4 % 8;
            }
            else
            {
                name = "idle";
                frame = tick / 13 % 4;
            }

            Sprite sprite = KnightArt.Get(name)[frame];
            bool left = hero.Facing < 0;
            var tint = hero.Grace > 0 && hero.Grace % 9 < 3 ? new Color(1, 1, 1, 0.64f) : Color.white;
            if (hero.Dash > 0 && ringing == 0)
            {
                for (int i = 1; i < 5; i++)
                {
                    ink.Stamp(sprite, pos - Vector2.right * (hero.Facing * i * 0.32f), Knight.Height, 29 - i,
                        Fade(Soul, 0.54f - i * 0.11f), left);
                }
            }
            ink.Stamp(sprite, pos, Knight.Height, 30, tint, left);

            if (hero.Swing is > 3 and <= 17 && ringing == 0)
            {
                float phase = (17 - hero.Swing) / 14f;
                float angle = (hero.SecondHit ? -1 : 1) * (36 - 85 * phase) * hero.Facing;
                Vector2 center = pos + new Vector2(0.18f * hero.Facing, 0.86f);
                float alpha = Mathf.Sin(phase * 3.14159f);
                ink.Draw(ink.Cut, center, 3.7f, 3.15f, 31, Fade(Soul, alpha * 0.82f), left, angle);
                ink.Draw(ink.Cut, center, 3.83f, 3.16f, 32, Fade(Color.white, alpha * 0.61f), left, angle);
                ink.Glow(center + Vector2.right * 1.4f * hero.Facing, 2.3f, Soul, alpha * 0.34f);
            }
            if (!hero.Life.Dead && hero.Life.Souls > 0 && name == "idle" && ringing == 0)
            {
                var tip = pos + new Vector2(hero.Facing * 1.06f, 0.23f);
                ink.Glow(tip, 0.83f, Soul, 0.27f);
                for (int i = 0; i < 3; i++)
                {
                    float progress = Mathf.Repeat(tick / 83f + i / 3f, 1);
                    float s = Mathf.Sin(progress * Mathf.PI);
                    var point = tip + new Vector2(hero.Facing * (0.34f * s - 0.08f), progress * 0.9f);
                    ink.Glow(point, 0.28f * s, Soul, 0.9f);
                    ink.Draw(ink.Spark, point, 0.037f, 0.107f, 52, Fade(Color.white, s));
                }
            }
        }

        private void Monster(Enemy foe, Journey run)
        {
            if (foe.Dead && foe.Progress >= 1)
            {
                return;
            }
            int dir = foe.Facing;
            bool variant = foe.Sweep;
            int tick = run.Tick;
            float t = foe.Progress;
            string key = foe.Action switch
            {
                Intent.Prepare => variant ? "windup2" : "windup",
                Intent.Strike => variant ? "strike2" : "strike",
                Intent.Recover => variant ? "recover2" : "recover",
                Intent.Fallen => "hurt",
                _ => foe.Moving ? "walk" : "idle"
            };
            if (foe.Wound > 5 && !foe.Boss && foe.Action != Intent.Strike)
            {
                key = "hurt";
            }
            Sprite[] frames = EnemyArt.Get(foe.Type, foe.Boss, key);
            int frame = foe.Action == Intent.Approach ? tick / 7 % frames.Length :
                Mathf.Min(frames.Length - 1, (int)(t * frames.Length));
            float breath = foe.Action == Intent.Approach ? Mathf.Sin(tick * 0.061f + foe.Home.Left) * 0.012f : 0;
            float recoil = foe.Wound > 0 ? Mathf.Sin(foe.Wound * 0.35f) * 0.065f : 0;
            float angle = foe.Dead ? -dir * 19 * t : 0;
            float alpha = foe.Dead ? 1 - t : 1;
            Color tint = foe.Wound > 5 ? new Color(1, 0.55f, 0.48f) : foe.Enraged ? new Color(1, 0.82f, 0.81f) : Color.white;
            var at = foe.Position - Vector2.right * dir * recoil;
            Shadow(at, foe.Height * 1.07f * alpha);
            if (foe.Warden || foe.Enraged)
            {
                ink.Glow(foe.Heart, 3.4f * alpha, Ember, 0.38f, 13);
            }
            ink.Draw(frames[frame], at, foe.Height, foe.Height * (1 + breath), 15, Fade(tint, alpha), dir > 0, angle);

            if (foe.Dead)
            {
                return;
            }
            if (foe.Action == Intent.Prepare)
            {
                float power = Mathf.Min(1, t * 2);
                var tell = foe.Archer ? foe.Muzzle : at + new Vector2(0.19f * dir, 0.84f) * foe.Height;
                Color warning = Color.Lerp(Ember, Gold, t);
                ink.Glow(tell, 1 + power, Ember, power * 0.67f);
                ink.Stamp(ink.Halo, tell, 1.25f - t, 46, Fade(warning, power));
                ink.Draw(ink.Spark, tell, 0.08f + t * 0.11f, 0.45f, 47, warning);
                if (foe.Archer)
                {
                    ink.Segment(tell, foe.Target, 0.019f, Fade(warning, power * 0.73f), 33);
                }
                else if (foe.Boss)
                {
                    float length = foe.Sweep ? 6.8f : 2.6f;
                    var center = at + new Vector2(length * 0.5f * dir, 0.12f);
                    ink.Draw(ink.Mist, center, length + 1, 0.44f, 12, Fade(Ember, power));
                    ink.Segment(at, at + Vector2.right * length * dir, 0.03f, Fade(Gold, power), 34);
                }
            }
            if (!foe.Boss && (foe.Health < foe.MaxHealth || foe.Warden))
            {
                var bar = at + Vector2.up * (foe.Height + 0.26f);
                float w = foe.Warden ? 1.5f : 0.94f;
                float value = w * foe.Health / foe.MaxHealth;
                ink.Draw(ink.Solid, bar, w + 0.04f, 0.083f, 35, new Color(0.04f, 0.035f, 0.03f, 0.85f));
                ink.Draw(ink.Solid, bar + Vector2.left * ((w - value) * 0.5f), value, 0.043f, 36, foe.Warden ? Gold : Ember);
            }
        }

        private void Shadow(Vector2 at, float width)
        {
            ink.Draw(ink.Mist, at, width * 1.25f, width * 0.148f, 8, Fade(Color.black, 0.84f));
        }

        private void Danger(Threat threat, int tick)
        {
            Vector2 p = threat.Position;
            if (threat.Warning > 0)
            {
                Vector2 at = p - Vector2.up * 7;
                ink.Draw(ink.Mist, at, 2.3f, 0.31f, 36, Ember);
                ink.Stamp(ink.Halo, at + Vector2.up * 0.09f, 0.17f + threat.Warning * 0.024f, 35, Gold);
                for (int i = 0; i < 8; i++)
                {
                    var grain = at + new Vector2(Mathf.Sin(i * 14) * 0.49f, Mathf.Repeat(i * 0.76f - tick * 0.075f, 6f));
                    ink.Stamp(ink.Spark, grain, 0.08f, 34, Gold);
                }
                return;
            }

            if (threat.Kind == Attack.Bolt)
            {
                float angle = Mathf.Atan2(threat.Velocity.y, threat.Velocity.x) * Mathf.Rad2Deg;
                ink.Segment(p, p - threat.Velocity * 0.102f, 0.033f, Gold, 33);
                ink.Stamp(arrow, p, 1.04f, 34, Color.white, false, angle);
                ink.Glow(p, 0.6f, Ember, 0.74f);
            }
            else if (threat.Kind == Attack.Stone)
            {
                ink.Stamp(boulder, p, 1.04f, 49, Color.white, false, tick * 4);
            }
            else
            {
                var sprite = threat.Kind == Attack.Roots ? root : threat.Kind == Attack.Wave ? wave : shard;
                var tint = threat.Kind == Attack.Wave ? Soul : Ember;
                ink.Glow(p, 2.4f, tint, 0.6f, 17);
                ink.Stamp(sprite, p, threat.Kind == Attack.Wave ? 1.75f : 1.28f, 19, Color.white, threat.Velocity.x < 0);
            }
        }

        private void Animate(Pulse pulse, float age, Vector2 hero)
        {
            Vector2 at = pulse.At;
            string name = pulse.Name;
            bool shock = name is "bell" or "finalbell" or "bossdeath" or "seal";
            bool hit = name is "hit" or "hurt" or "block" or "kill" or "bossdeath";
            bool ground = name is "jump" or "land" or "doublejump" or "return";
            float progress = age / (shock ? 1.4f : name == "soul" ? 0.57f : hit ? 0.29f : 0.43f);
            if (progress >= 1)
            {
                return;
            }
            float fade = 1 - progress;
            var color = name switch
            {
                "hurt" or "slam" or "rock" or "kill" or "cut" => Ember,
                "block" or "bossdeath" or "bell" or "finalbell" or "land" or "jump" => Gold,
                _ => Soul
            };
            if (name == "soul")
            {
                at = Vector2.Lerp(at, hero, progress) + Vector2.up * Mathf.Sin(progress * Mathf.PI);
            }
            if (name == "heal")
            {
                at = hero;
            }
            if (shock || ground || name == "heal")
            {
                float radius = (shock ? 8 : 2.4f) * (1 - fade * fade);
                ink.Draw(ink.Halo, at, radius, radius * (ground ? 0.24f : 1), 53, Fade(color, fade * 0.79f));
            }
            if (name == "cut")
            {
                ink.Draw(ink.Cut, at, 3.2f, 2.7f, 21, Fade(Ember, fade * 0.8f), pulse.Direction < 0, 40 - progress * 153);
            }
            ink.Glow(at, (shock ? 5.1f : ground ? 0.82f : 1.84f) * fade, color, fade * (shock ? 0.51f : 0.7f));
            if (hit)
            {
                ink.Draw(ink.Spark, at, 0.14f * fade, 1.85f * fade, 60, Fade(Color.white, fade), false, 46 * pulse.Direction);
            }
            int count = shock ? 24 : hit ? 12 : 6;
            for (int i = 0; i < count; i++)
            {
                float a = i * 2.4f + pulse.Started;
                var offset = new Vector2(Mathf.Cos(a), Mathf.Sin(a));
                offset *= progress * (shock ? 5 : hit ? 1.5f : 0.78f) * (0.55f + i % 5 * 0.18f);
                if (name is "heal" or "soul" or "kill" or "doublejump")
                {
                    offset.y += 1.13f * progress;
                }
                if (ground)
                {
                    offset.y = Mathf.Abs(offset.y);
                }
                var pos = at + offset;
                ink.Draw(ink.Spark, pos, fade * 0.042f, fade * (hit ? 0.32f : 0.12f), 54,
                    i % 4 == 0 ? Color.white : color, false, (a - Mathf.PI * 0.5f) * Mathf.Rad2Deg);
            }
        }
    }
}
