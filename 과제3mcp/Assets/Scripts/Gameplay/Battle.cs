using System;
using System.Collections.Generic;
using UnityEngine;

namespace RebornBoss
{
    public enum StagePhase
    {
        Intro, Waves, BossIntro, Boss, BossDefeat, ClearDialogue, Ending, Finished
    }

    [Flags]
    public enum BattleEvent
    {
        None = 0, Shot = 1, Hit = 2, EnemyDown = 4, Bomb = 8, ItemCollected = 16
    }

    public struct Effect
    {
        public float X { get; }
        public float Y { get; }
        public float Age { get; internal set; }

        internal Effect(float x, float y)
        {
            X = x;
            Y = y;
            Age = 0f;
        }
    }

    public sealed class Battle
    {
        public const float WaveDurationSeconds = 90f;
        private readonly BulletManager bullets = new BulletManager();
        private readonly List<Mob> mobs = new List<Mob>(16);
        private readonly Stack<Mob> retired = new Stack<Mob>(16);
        private readonly List<Pickup> pickups = new List<Pickup>(32);
        private readonly List<Effect> effects = new List<Effect>(8);
        private readonly List<Effect> scorePopups = new List<Effect>(8);
        private readonly DropRandom dropRandom = new DropRandom();
        private readonly Predicate<Bullet> playerHitTest;
        private readonly Predicate<Bullet> enemyHitTest;
        private float spawnTimer = 0.75f;
        private int spawnCount;
        private float fastDialogueSeconds;
        private float clearSeconds;
        private bool dialogueReady;

        public int Stage { get; }
        public StageDefinition Definition { get; }
        public StagePhase Phase { get; private set; } = StagePhase.Intro;
        public Player Player { get; } = new Player();
        public Boss Boss { get; }
        public IReadOnlyList<Mob> Mobs => mobs;
        public IReadOnlyList<Bullet> Bullets => bullets.Items;
        public IReadOnlyList<Pickup> Pickups => pickups;
        public IReadOnlyList<Effect> Effects => effects;
        public IReadOnlyList<Effect> ScorePopups => scorePopups;
        public BattleEvent Events { get; private set; }
        public int Score { get; private set; }
        public float ElapsedSeconds { get; private set; }
        public float WaveSeconds { get; private set; }
        public float HitEffectSeconds { get; private set; }
        public float BombEffectSeconds { get; private set; }
        public bool Cleared { get; private set; }
        public int DialogueIndex { get; private set; }
        public int DialogueCount => Phase switch
        {
            StagePhase.Intro => 8,
            StagePhase.BossIntro => 14,
            StagePhase.ClearDialogue => 6,
            StagePhase.Ending => 8,
            _ => 0
        };

        private bool Fighting => Phase == StagePhase.Waves || Phase == StagePhase.Boss;

        public Battle(int stage)
        {
            Stage = stage;
            Definition = StageDefinition.Get(stage);
            Boss = new Boss(Definition.Boss);
            playerHitTest = HitByPlayerShot;
            enemyHitTest = HitByEnemyShot;
        }

        public bool ApplyFullCheat()
        {
            if (Cleared || Phase == StagePhase.Finished || Player.Health == 0)
            {
                return false;
            }
            Player.ApplyFullCheat();
            return true;
        }

        public bool SkipToBossForCheat()
        {
            if (Phase != StagePhase.Intro && Phase != StagePhase.Waves)
            {
                return false;
            }
            StartBossIntro();
            return true;
        }

        public bool DefeatBossForCheat()
        {
            if ((Phase != StagePhase.BossIntro && Phase != StagePhase.Boss) || Boss.Health == 0)
            {
                return false;
            }
            Boss.Damage(Boss.Health);
            BeginBossDefeat();
            return true;
        }

        private void StartBossIntro()
        {
            mobs.Clear();
            bullets.ClearEnemy();
            Phase = StagePhase.BossIntro;
            DialogueIndex = 0;
            ResetDialogueInput();
        }

        private void BeginBossDefeat()
        {
            Score += 5000;
            effects.Add(new Effect(Boss.X, Boss.Y));
            bullets.Items.Clear();
            mobs.Clear();
            Boss.BeginDefeat();
            Cleared = true;
            Phase = StagePhase.BossDefeat;
            HitEffectSeconds = BombEffectSeconds = 0f;
        }

        public void ResetDialogueInput()
        {
            dialogueReady = false;
            fastDialogueSeconds = 0f;
        }

        public bool AdvanceDialogue(float seconds, bool held, bool pressed, bool fast)
        {
            Events = BattleEvent.None;
            if (DialogueCount == 0)
            {
                return false;
            }
            if (Phase == StagePhase.BossIntro)
            {
                Boss.UpdatePresentation(seconds);
            }
            if (!held)
            {
                dialogueReady = true;
            }
            fastDialogueSeconds = fast ? fastDialogueSeconds + seconds : 0f;
            if (!(dialogueReady && pressed) && fastDialogueSeconds < 0.12f)
            {
                return false;
            }
            ResetDialogueInput();
            if (++DialogueIndex >= DialogueCount)
            {
                Phase = Phase switch
                {
                    StagePhase.Intro => StagePhase.Waves,
                    StagePhase.BossIntro => StagePhase.Boss,
                    StagePhase.ClearDialogue when Stage == 3 => StagePhase.Ending,
                    _ => StagePhase.Finished
                };
                DialogueIndex = 0;
            }
            return true;
        }

        public bool Tick(float seconds, float x, float y, bool slow, bool shooting, bool bombPressed = false)
        {
            Events = BattleEvent.None;
            if (Phase == StagePhase.BossDefeat)
            {
                Boss.UpdatePresentation(seconds);
                AgeEffects(effects, seconds, 0.36f);
                clearSeconds += seconds;
                if (clearSeconds >= 2f)
                {
                    Phase = StagePhase.ClearDialogue;
                    DialogueIndex = 0;
                    ResetDialogueInput();
                }
            }
            if (!Fighting)
            {
                return false;
            }
            if (bombPressed && Player.UseBomb())
            {
                bullets.ClearEnemy();
                BombEffectSeconds = 0.36f;
                Events |= BattleEvent.Bomb;
            }

            // Keep fast player shots from crossing a small target between frames.
            while (seconds > 0.000001f && Fighting)
            {
                float step = Mathf.Min(seconds, 1f / 120f);
                Step(step, x, y, slow, shooting);
                seconds -= step;
            }
            return (Events & BattleEvent.Shot) != 0;
        }

        private void Step(float seconds, float x, float y, bool slow, bool shooting)
        {
            ElapsedSeconds += seconds;
            HitEffectSeconds = Mathf.Max(0f, HitEffectSeconds - seconds);
            BombEffectSeconds = Mathf.Max(0f, BombEffectSeconds - seconds);
            AgeEffects(effects, seconds, 0.36f);
            AgeEffects(scorePopups, seconds, 0.65f);
            Player.Update(seconds, x, y, slow, shooting);
            if (bullets.Update(seconds, shooting, Player))
            {
                Events |= BattleEvent.Shot;
            }
            if (Phase == StagePhase.Waves)
            {
                WaveSeconds += seconds;
                spawnTimer -= seconds;
                while (spawnTimer <= 0f)
                {
                    var spawn = Definition.SpawnAt(spawnCount++);
                    if (retired.Count > 0)
                    {
                        Mob mob = retired.Pop();
                        mob.Reset(spawn.X, spawn.Type);
                        mobs.Add(mob);
                    }
                    else
                    {
                        mobs.Add(new Mob(spawn.X, spawn.Type));
                    }
                    spawnTimer += Definition.SpawnInterval;
                }
                foreach (Mob mob in mobs)
                {
                    mob.Update(seconds, bullets, Player.X, Player.Y);
                }
            }
            else
            {
                Boss.Update(seconds, bullets, Player.X, Player.Y);
            }

            Collide();
            if (Fighting)
            {
                UpdatePickups(seconds);
            }
            if (Phase == StagePhase.Waves && WaveSeconds >= WaveDurationSeconds)
            {
                StartBossIntro();
            }
        }

        private static void AgeEffects(List<Effect> list, float seconds, float lifetime)
        {
            int kept = 0;
            for (int i = 0; i < list.Count; i++)
            {
                Effect effect = list[i];
                effect.Age += seconds;
                if (effect.Age < lifetime)
                {
                    list[kept++] = effect;
                }
            }
            list.RemoveRange(kept, list.Count - kept);
        }

        internal static bool Touching(float x1, float y1, float r1, float x2, float y2, float r2)
        {
            float dx = x1 - x2;
            float dy = y1 - y2;
            float radius = r1 + r2;
            return dx * dx + dy * dy <= radius * radius;
        }

        private bool HitByPlayerShot(Bullet bullet)
        {
            if (bullet.Enemy)
            {
                return false;
            }
            foreach (Mob mob in mobs)
            {
                if (mob.Health == 0 || !Touching(bullet.X, bullet.Y, bullet.Radius, mob.X, mob.Y, Mob.Radius))
                {
                    continue;
                }
                if (mob.DamageFromShot(bullet.Volley) > 0 && mob.Health == 0)
                {
                    DropLoot(mob.X, mob.Y, dropRandom.NextRoll());
                    effects.Add(new Effect(mob.X, mob.Y));
                    Events |= BattleEvent.EnemyDown;
                }
                return true;
            }
            if (Phase == StagePhase.Boss && Boss.Health > 0
                && Touching(bullet.X, bullet.Y, bullet.Radius, Boss.X, Boss.Y, Boss.Radius))
            {
                Boss.Damage(1);
                return true;
            }
            return false;
        }

        private bool HitByEnemyShot(Bullet bullet)
        {
            if (!bullet.Enemy || !Touching(bullet.X, bullet.Y, bullet.Radius, Player.X, Player.Y, Player.Radius))
            {
                return false;
            }
            HitPlayer();
            return true;
        }

        private void HitPlayer()
        {
            if (Player.Damage())
            {
                HitEffectSeconds = 0.24f;
                Events |= BattleEvent.Hit;
            }
        }

        private void Collide()
        {
            bullets.Items.RemoveAll(playerHitTest);
            bullets.Items.RemoveAll(enemyHitTest);
            for (int i = mobs.Count - 1; i >= 0; i--)
            {
                Mob mob = mobs[i];
                if (mob.Health > 0 && Touching(mob.X, mob.Y, Mob.Radius, Player.X, Player.Y, Player.Radius))
                {
                    HitPlayer();
                }
                if (mob.Health == 0 || mob.Outside)
                {
                    retired.Push(mob);
                    mobs.RemoveAt(i);
                }
            }

            if (Phase == StagePhase.Boss && Boss.Health > 0
                && Touching(Boss.X, Boss.Y, Boss.Radius, Player.X, Player.Y, Player.Radius))
            {
                HitPlayer();
            }
            // A simultaneous final hit still clears the stage.
            if (Phase == StagePhase.Boss && Boss.Health == 0)
            {
                BeginBossDefeat();
            }
            else if (Player.Health == 0)
            {
                Phase = StagePhase.Finished;
            }
            else if (Phase == StagePhase.Boss)
            {
                Boss.AdvancePhase(bullets);
            }
        }

        internal void DropLoot(float x, float y, int roll)
        {
            x = Mathf.Clamp(x, 32f, 448f);
            y = Mathf.Clamp(y, 24f, 564f);
            pickups.Add(new Pickup(x - 14f, y, PickupType.Score));
            pickups.Add(new Pickup(x + 14f, y, PickupType.Power));
            if (Player.Health == 0)
            {
                return;
            }
            int healthChance = DropChance(Player.Health, Player.MaxHealth, 1);
            int bombChance = DropChance(Player.Bombs, Player.MaxBombs, 0);
            if (roll < healthChance)
            {
                pickups.Add(new Pickup(x, y + 16f, PickupType.Health));
            }
            else if (roll < healthChance + bombChance)
            {
                pickups.Add(new Pickup(x, y + 16f, PickupType.Bomb));
            }
        }

        private static int DropChance(int current, int maximum, int minimum)
        {
            int range = maximum - minimum;
            return (33 * (maximum - current) + range / 2) / range;
        }

        private void UpdatePickups(float seconds)
        {
            int kept = 0;
            for (int i = 0; i < pickups.Count; i++)
            {
                Pickup item = pickups[i];
                item.Update(seconds, Player);
                if (item.Age < 12f && Touching(item.X, item.Y, 18f, Player.X, Player.Y, Player.Radius))
                {
                    switch (item.Type)
                    {
                        case PickupType.Score:
                            Score += 100;
                            scorePopups.Add(new Effect(item.X, item.Y));
                            break;
                        case PickupType.Power:
                            Player.AddPower();
                            break;
                        case PickupType.Health:
                            Player.Heal();
                            break;
                        case PickupType.Bomb:
                            Player.AddBomb();
                            break;
                    }
                    Events |= BattleEvent.ItemCollected;
                }
                else if (item.Age < 12f && item.Y <= 628f)
                {
                    pickups[kept++] = item;
                }
            }
            pickups.RemoveRange(kept, pickups.Count - kept);
        }
    }
}
