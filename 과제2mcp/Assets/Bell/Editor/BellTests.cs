using System;
using System.Collections.Generic;
using UnityEditor;
using UnityEngine;

namespace FallenBell.Editor
{
    public static class BellTests
    {
        [MenuItem("Bell of the Fallen/Check game rules and assets")]
        public static void Run()
        {
            CheckLife();
            CheckInputs();
            CheckArt();
            for (int i = 0; i < Course.Scenes.Length; i++)
            {
                CheckRetries(i);
                CheckCourse(i);
            }
            Debug.Log("Bell | PASS resources, input, 12 checkpoint cases, 9 boss retries, 3 chapter routes.");
        }

        private static void Require(bool condition, string message)
        {
            if (!condition)
            {
                throw new InvalidOperationException("Bell | " + message);
            }
        }

        private static void CheckLife()
        {
            Life life = new();
            Require(life.TryLeap() && life.TryLeap() && life.Souls == 0, "two SP withdrawals");
            for (int i = 1; i <= 600; i++)
            {
                life.Tick();
                Require(life.Souls == Math.Min(20, i / 12), "passive soul regeneration");
            }
            for (int i = 0; i < 4; i++)
            {
                life.Absorb(3);
            }
            Require(!life.TryMend() && life.Souls == 32, "full health must not spend souls");
            life.Damage(35);
            Require(life.TryMend() && life.Souls == 2 && life.Health == 90, "four hits and heal");
            Require(!life.TryMend() && life.Souls == 2 && !life.TryLeap(), "insufficient souls");
            var random = new System.Random(87019);
            for (int i = 0; i < 20000; i++)
            {
                int hp = life.Health;
                int sp = life.Souls;
                int amount = random.Next(-10, 140);
                switch (random.Next(7))
                {
                    case 0:
                        life.Absorb(amount);
                        Require(life.Souls == (hp > 0 ? Math.Min(100, sp + Math.Max(0, amount)) : sp), "absorption");
                        break;
                    case 1:
                        life.Damage(amount);
                        Require(life.Health == Math.Max(0, hp - Math.Max(0, amount)), "damage floor");
                        break;
                    case 2:
                        bool jump = hp > 0 && sp >= 10;
                        Require(life.TryLeap() == jump && life.Souls == sp - (jump ? 10 : 0), "leap cost");
                        break;
                    case 3:
                        bool heal = hp > 0 && hp < 100 && sp >= 30;
                        Require(life.TryMend() == heal && life.Souls == sp - (heal ? 30 : 0)
                            && life.Health == Math.Min(100, hp + (heal ? 25 : 0)), "healing cost");
                        break;
                    case 4:
                        for (int n = 0; n < 240; n++)
                        {
                            life.Tick();
                        }
                        Require(life.Souls == (hp == 0 ? sp : Math.Max(20, sp)), "regeneration ceiling");
                        break;
                    case 5:
                        life.Revive();
                        Require(life.Health == 100 && life.Souls == 20, "revival");
                        break;
                    case 6:
                        if (hp > 0)
                        {
                            life.Rest();
                            Require(life.Health == 100 && life.Souls == Math.Max(20, sp), "rest at bell");
                        }
                        break;
                }
                Require(life.Souls >= 0 && life.Souls <= 100 && life.Health >= 0 && life.Health <= 100, "range");
            }
        }

        private static void CheckInputs()
        {
            Journey run = new(0);
            var hero = run.Hero;
            run.Step(new PlayerInput { Jump = true, Attack = true });
            Require(hero.Swing > 0 && hero.Velocity.y > 0 && hero.Life.Souls == 20, "jump and slash");
            for (int i = 0; i < 18; i++)
            {
                run.Step(default);
            }
            run.Step(new PlayerInput { Jump = true });
            Require(!hero.AirJump && hero.Life.Souls == 10, "one air jump");
            hero.Life.Absorb(50);
            run.Step(new PlayerInput { Jump = true });
            Require(!hero.AirJump && hero.Life.Souls == 60, "no third jump after absorption");
            run.Step(new PlayerInput { Dash = true });
            Require(hero.Dash > 0 && !hero.Vulnerable, "dash invulnerability");
            for (int i = 0; i < 120; i++)
            {
                run.Step(default);
            }
            Require(hero.Ground != null && hero.DashCooldown == 0, "landing");
        }

        private static void CheckRetries(int stage)
        {
            for (int point = 1; point <= 2; point++)
            {
                foreach (int amount in new[] { 5, 80 })
                {
                    Journey run = new(stage, point);
                    Life life = run.Hero.Life;
                    if (amount == 5)
                    {
                        life.TryLeap();
                        life.TryLeap();
                        for (int i = 0; i < 60; i++)
                        {
                            life.Tick();
                        }
                    }
                    else
                    {
                        life.Absorb(60);
                    }
                    Require(life.Souls == amount, "pre-death counter");
                    run.FallingStone(run.Hero.Position.x, 0, 1);
                    life.Damage(200);
                    Require(life.Dead && run.Projectiles.Count > 0, "retry precondition");
                    CheckSpawn(run.Retry(), stage, point);
                }
            }
            Journey boss = new(stage, 2);
            for (int attempt = 0; attempt < 3; attempt++)
            {
                for (int i = 0; i < 1200 && !boss.InArena; i++)
                {
                    boss.Step(new PlayerInput { Move = 1 });
                }
                Require(boss.InArena, "enter boss arena on foot");
                for (int i = 0; i < 6000 && !boss.Hero.Life.Dead; i++)
                {
                    boss.Step(default);
                }
                Require(boss.Hero.Life.Dead, "boss should punish idle player");
                boss = boss.Retry();
                CheckSpawn(boss, stage, 2);
            }
        }

        private static void CheckSpawn(Journey run, int stage, int point)
        {
            Require(run.Map.Index == stage && run.Checkpoint == point && run.Hero.Position.x == run.Map.Bells[point],
                "checkpoint location");
            Require(run.Hero.Life.Health == 100 && run.Hero.Life.Souls == 20, "checkpoint HP and SP");
            Require(run.Map.Boss.Health == run.Map.Boss.MaxHealth && !run.InArena && run.Tick == 0
                && run.Projectiles.Count == 0 && run.Hero.Ground.Safe, "fresh stage");
            for (int i = 0; i < 210; i++)
            {
                run.Step(default);
            }
            Require(run.Hero.Life.Health == 100 && run.Hero.Life.Souls == 20, "unsafe checkpoint");
        }

        private static void CheckCourse(int stage)
        {
            Journey run = new(stage);
            Rehearsal bot = new();
            var hits = new HashSet<int>();
            int finalBells = 0;
            int combat = 0;
            int heals = 0;
            run.OnSignal += (cue, at, direction) =>
            {
                if (cue == "finalbell")
                {
                    finalBells++;
                }
                if (cue == "heal")
                {
                    heals++;
                }
            };
            for (int i = 0; i < 60 * 600 && !run.Finished && !run.Hero.Life.Dead; i++)
            {
                int health = run.Map.Boss.Health;
                int souls = run.Hero.Life.Souls;
                // Walk all the way to the right wall before interacting. This also tests overshoot.
                var input = run.Map.Boss.Dead && run.Hero.Position.x >= run.Map.Exit - 1
                    ? new PlayerInput { Move = 1, Interact = run.Hero.Position.x >= run.MaxX - 0.1f }
                    : bot.Read(run);
                run.Step(input);
                if (health > run.Map.Boss.Health)
                {
                    Require(hits.Add(run.Hero.StrikeId), "duplicate hit from the same swing");
                    if (souls >= 20 && !input.Jump && !input.Heal)
                    {
                        Require(run.Hero.Life.Souls == Math.Min(100, souls + 3), "boss soul reward");
                    }
                }
                if (run.InArena || run.Hero.Swing > 0 || run.Hero.Hurt > 0 || run.Hero.Healing > 0)
                {
                    combat++;
                }
            }
            Require(run.Finished && run.Checkpoint == 2 && run.Map.Boss.Dead && hits.Count > 4,
                $"cannot clear {stage + 1}, at {run.Hero.Position}, HP {run.Hero.Life.Health}, tick {run.Tick}");
            int end = run.Tick;
            run.Step(new PlayerInput { Interact = true });
            Require(run.Tick == end && finalBells == (stage == 2 ? 1 : 0), "ending should fire exactly once");
            Debug.Log($"Bell | Stage {stage + 1}, movement {(end - combat) / 60}s, combat {combat / 60}s, "
                + $"foes {run.Defeated}/{run.Map.Enemies.Count}, boss hits {hits.Count}, heals {heals}.");
        }

        private static void CheckArt()
        {
            string[] knight = { "idle", "run", "jump", "fall", "dash", "hurt", "slash1", "slash2", "heal", "dead" };
            foreach (string key in knight)
            {
                Require(KnightArt.Get(key).Length > 0, "missing knight " + key);
            }
            for (int stage = 0; stage < 3; stage++)
            {
                foreach (string key in new[] { "idle", "walk", "windup", "strike", "recover", "hurt" })
                {
                    Require(EnemyArt.Get(stage, true, key).Length > 0 && EnemyArt.Get(stage, false, key).Length > 0,
                        "missing enemy " + key);
                }
            }
            foreach (string font in new[] { "BellSans", "BellSerif" })
            {
                var face = Resources.Load<Font>("Bell/Ui/" + font);
                Require(face != null && face.HasCharacter('망') && face.HasCharacter('종'), "missing Korean font");
            }
            Require(Resources.LoadAll<AudioClip>("Bell/Audio").Length == 29, "missing audio");
        }
    }
}
