using System.Collections.Generic;
using NUnit.Framework;
using UnityEngine;

namespace RebornBoss
{
    public sealed class BattleTests
    {
        private static void AdvanceLines(Battle battle, int count)
        {
            Assert.AreEqual(count, battle.DialogueCount);
            for (int i = 0; i < count; i++)
            {
                Assert.AreEqual(i, battle.DialogueIndex);
                Assert.IsFalse(battle.AdvanceDialogue(0.01f, false, false, false));
                Assert.IsTrue(battle.AdvanceDialogue(0.01f, true, true, false));
            }
        }

        [Test]
        public void DialogueRequiresReleaseAndFreezesCombat()
        {
            var battle = new Battle(1);
            Assert.IsFalse(battle.AdvanceDialogue(0.01f, true, true, false));
            battle.AdvanceDialogue(0.01f, false, false, false);
            Assert.IsTrue(battle.AdvanceDialogue(0.01f, true, true, false));
            Assert.IsFalse(battle.AdvanceDialogue(0.01f, true, true, false));
            Assert.AreEqual(1, battle.DialogueIndex);
            Assert.IsFalse(battle.AdvanceDialogue(0.05f, false, false, true));
            Assert.IsFalse(battle.AdvanceDialogue(0.05f, false, false, true));
            Assert.IsTrue(battle.AdvanceDialogue(0.021f, false, false, true));
            battle.AdvanceDialogue(0.01f, false, false, false);
            battle.ResetDialogueInput();
            Assert.IsFalse(battle.AdvanceDialogue(0.01f, true, true, false));
            battle.Tick(0.05f, 1, 1, true, true, true);
            Assert.AreEqual(2, battle.DialogueIndex);
            Assert.AreEqual(0f, battle.ElapsedSeconds);
            Assert.AreEqual(3, battle.Player.Bombs);
            Assert.IsEmpty(battle.Bullets);
        }

        [TestCase(1, 1.4f, MobType.Patrol)]
        [TestCase(2, 1.25f, MobType.Familiar)]
        [TestCase(3, 1.1f, MobType.Guardian)]
        public void StageRunsFromIntroductionThroughResult(int stage, float interval, MobType first)
        {
            var battle = new Battle(stage);
            Assert.AreEqual(interval, battle.Definition.SpawnInterval);
            Assert.AreEqual(stage - 1, (int)battle.Boss.Type);
            AdvanceLines(battle, 8);
            Assert.AreEqual(StagePhase.Waves, battle.Phase);
            Assert.IsTrue(battle.ApplyFullCheat());
            for (int i = 0; i < 16; i++)
            {
                battle.Tick(0.05f, 0, 0, false, false);
            }
            Assert.AreEqual(1, battle.Mobs.Count);
            Assert.AreEqual(first, battle.Mobs[0].Type);
            for (int i = 0; i < 1800 && battle.Phase == StagePhase.Waves; i++)
            {
                battle.Tick(0.05f, 0, 0, false, false);
            }
            Assert.AreEqual(StagePhase.BossIntro, battle.Phase);
            Assert.AreEqual(90f, battle.WaveSeconds, 0.02f);
            Assert.IsEmpty(battle.Mobs);
            Assert.IsEmpty(battle.Bullets);
            AdvanceLines(battle, 14);
            Assert.AreEqual(StagePhase.Boss, battle.Phase);
            Assert.AreEqual(500, battle.Boss.Health);
            battle.Boss.Damage(500);
            battle.Tick(0.01f, 0, 0, false, false);
            Assert.IsTrue(battle.Cleared);
            float elapsed = battle.ElapsedSeconds;
            for (int i = 0; i < 39; i++)
            {
                battle.Tick(0.05f, 1, -1, true, true, true);
            }
            Assert.AreEqual(StagePhase.BossDefeat, battle.Phase);
            battle.Tick(0.05f, 0, 0, false, false);
            battle.Tick(0.01f, 0, 0, false, false);
            Assert.AreEqual(StagePhase.ClearDialogue, battle.Phase);
            AdvanceLines(battle, 6);
            if (stage == 3)
            {
                Assert.AreEqual(StagePhase.Ending, battle.Phase);
                AdvanceLines(battle, 8);
            }
            Assert.AreEqual(StagePhase.Finished, battle.Phase);
            Assert.AreEqual(5000, battle.Score);
            Assert.AreEqual(elapsed, battle.ElapsedSeconds);
            Assert.AreEqual(3, battle.Player.Bombs);
        }

        [Test]
        public void CheatsDoNotRefillInventoryOrAwardDuplicatePoints()
        {
            var battle = new Battle(3);
            Assert.IsFalse(battle.DefeatBossForCheat());
            Assert.IsTrue(battle.Player.Damage());
            Assert.IsTrue(battle.Player.UseBomb());
            Assert.IsTrue(battle.ApplyFullCheat());
            Assert.AreEqual(4, battle.Player.Power);
            Assert.AreEqual(2, battle.Player.Health);
            Assert.AreEqual(2, battle.Player.Bombs);
            Assert.IsTrue(battle.Player.CheatInvulnerable);
            Assert.IsTrue(battle.SkipToBossForCheat());
            Assert.IsFalse(battle.SkipToBossForCheat());
            Assert.AreEqual(StagePhase.BossIntro, battle.Phase);
            Assert.IsTrue(battle.DefeatBossForCheat());
            Assert.IsFalse(battle.DefeatBossForCheat());
            Assert.IsFalse(battle.ApplyFullCheat());
            Assert.AreEqual(5000, battle.Score);
            var retry = new Battle(3);
            Assert.IsFalse(retry.Player.CheatInvulnerable);
            Assert.AreEqual(0, retry.Player.PowerPoints);
            Assert.AreEqual(3, retry.Player.Health);
            Assert.AreEqual(3, retry.Player.Bombs);
        }

        [TestCase(30)]
        [TestCase(60)]
        [TestCase(120)]
        [TestCase(144)]
        public void MovementShotsAndPickupsMatchAcrossFrameRates(int fps)
        {
            var battle = new Battle(1);
            AdvanceLines(battle, 8);
            battle.DropLoot(120, 100, 99);
            for (int i = 0; i < fps / 2; i++)
            {
                battle.Tick(1f / fps, 1, -1, false, true);
            }
            float distance = new Vector2(battle.Player.X - 240f, battle.Player.Y - 520f).magnitude;
            Assert.AreEqual(109.2f, distance, 0.002f);
            Assert.AreEqual(5, battle.Bullets.Count);
            Assert.AreEqual(112.5f, battle.Pickups[0].Y, 0.002f);
            battle.Tick(0.01f, 0, 0, false, false);
            float stopped = battle.Player.X;
            battle.Tick(0.05f, 0, 0, false, false);
            Assert.AreEqual(stopped, battle.Player.X);
        }

        [Test]
        public void PlayerRespectsSpeedAndFieldBoundaries()
        {
            var player = new Player();
            player.Update(0.1f, 1, 0, false, false);
            Assert.AreEqual(254.37037f, player.X, 0.001f);
            player.Update(0.05f, 1, 0, true, false);
            Assert.AreEqual(259.37037f, player.X, 0.001f);
            player.Update(10f, -1, -1, false, false);
            Assert.AreEqual(Player.RenderWidth / 2, player.X);
            Assert.AreEqual(Player.RenderHeight / 2, player.Y);
            player.Update(10f, 1, 1, false, false);
            Assert.AreEqual(480 - Player.RenderWidth / 2, player.X);
            Assert.AreEqual(600 - Player.RenderHeight / 2, player.Y);
        }

        [Test]
        public void PowerLevelsProduceSymmetricVolleysWithCappedDamage()
        {
            var player = new Player();
            for (int points = 0; points <= 40; points++)
            {
                Assert.AreEqual(points / 10, player.Power);
                var shots = new BulletManager();
                Assert.IsTrue(shots.Update(0f, true, player));
                Assert.AreEqual(1 + 2 * (points / 10), shots.Items.Count);
                var target = new Mob(240, MobType.Patrol);
                foreach (Bullet shot in shots.Items)
                {
                    Assert.AreEqual(600f, new Vector2(shot.VelocityX, shot.VelocityY).magnitude, 0.001f);
                    Assert.IsFalse(shot.Enemy);
                    Assert.AreEqual(shots.Items[0].Volley, shot.Volley);
                    target.DamageFromShot(shot.Volley);
                }
                Assert.AreEqual(points < 10 ? 4 : 3, target.Health);
                Assert.AreEqual(0f, shots.Items[player.Power].VelocityX);
                Assert.AreEqual(-shots.Items[0].VelocityX, shots.Items[shots.Items.Count - 1].VelocityX);
                Assert.AreEqual(points < 40, player.AddPower());
            }
            Assert.AreEqual(40, player.PowerPoints);
        }

        [Test]
        public void DamageAndBombsRespectInvulnerabilityAndDeath()
        {
            var battle = new Battle(1);
            AdvanceLines(battle, 8);
            var shots = (List<Bullet>)battle.Bullets;
            shots.Add(new Bullet(249.01f, 520, 0, 0));
            battle.Tick(0.01f, 0, 0, false, false);
            Assert.AreEqual(3, battle.Player.Health);
            shots.Add(new Bullet(249f, 520, 0, 0));
            shots.Add(new Bullet(240f, 520, 0, 0));
            battle.Tick(0.01f, 0, 0, false, false);
            Assert.AreEqual(2, battle.Player.Health);
            Assert.IsFalse(battle.Player.Damage());
            battle.Tick(0.01f, 0, 0, false, true, true);
            Assert.AreEqual(2, battle.Player.Bombs);
            Assert.Greater(battle.Player.InvulnerabilitySeconds, 1.45f);
            Assert.AreEqual(1, battle.Bullets.Count);
            Assert.IsFalse(battle.Bullets[0].Enemy);
            for (int hit = 0; hit < 2; hit++)
            {
                battle.Player.Update(2, 0, 0, false, false);
                shots.Add(new Bullet(240, 520, 0, 0));
                battle.Tick(0.01f, 0, 0, false, false);
            }
            Assert.AreEqual(StagePhase.Finished, battle.Phase);
            Assert.IsFalse(battle.Cleared);
            Assert.IsFalse(battle.Player.Heal());
            Assert.IsFalse(battle.Player.AddPower());
            Assert.IsFalse(battle.Player.AddBomb());
        }

        [Test]
        public void SimultaneousDeathCountsAsAClear()
        {
            var battle = new Battle(1);
            battle.SkipToBossForCheat();
            AdvanceLines(battle, 14);
            for (int i = 0; i < 2; i++)
            {
                battle.Player.Damage();
                battle.Player.Update(2f, 0, 0, false, false);
            }
            battle.Boss.Damage(499);
            var shots = (List<Bullet>)battle.Bullets;
            shots.Add(new Bullet(battle.Boss.X, battle.Boss.Y, 0, 0, 1));
            shots.Add(new Bullet(battle.Player.X, battle.Player.Y, 0, 0));
            battle.Tick(0.01f, 0, 0, false, false);
            Assert.AreEqual(0, battle.Player.Health);
            Assert.AreEqual(0, battle.Boss.Health);
            Assert.AreEqual(StagePhase.BossDefeat, battle.Phase);
            Assert.IsTrue(battle.Cleared);
            Assert.AreEqual(5000, battle.Score);
        }

        [Test]
        public void DropSequenceMatchesTheOriginalSeedAcrossTheGeneratorBoundary()
        {
            // Independent MT19937 reference rolls for the original seed 0x52424F53.
            var random = new DropRandom();
            foreach (int expected in new[] { 70, 94, 71, 17, 93, 96, 31, 60 })
            {
                Assert.AreEqual(expected, random.NextRoll());
            }
            for (int i = 8; i < 623; i++)
            {
                Assert.That(random.NextRoll(), Is.InRange(0, 99));
            }
            foreach (int expected in new[] { 86, 72, 55, 94, 84 })
            {
                Assert.AreEqual(expected, random.NextRoll());
            }
        }

        [Test]
        public void EveryInventoryAndRollMatchesTheOriginalDropRates()
        {
            int[] healthRates = { 33, 25, 17, 8, 0 };
            int[] bombRates = { 33, 26, 20, 13, 7, 0 };
            for (int health = 1; health <= 5; health++)
            {
                for (int bombs = 0; bombs <= 5; bombs++)
                {
                    var battle = new Battle(1);
                    var player = battle.Player;
                    for (int i = 3; i > health; i--)
                    {
                        player.Damage();
                        player.Update(2, 0, 0, false, false);
                    }
                    for (int i = 3; i < health; i++)
                    {
                        player.Heal();
                    }
                    for (int i = 3; i > bombs; i--)
                    {
                        player.UseBomb();
                    }
                    for (int i = 3; i < bombs; i++)
                    {
                        player.AddBomb();
                    }
                    Assert.AreEqual(health, player.Health);
                    Assert.AreEqual(bombs, player.Bombs);
                    int heals = 0;
                    int refills = 0;
                    for (int roll = 0; roll < 100; roll++)
                    {
                        int start = battle.Pickups.Count;
                        battle.DropLoot(roll * 10 - 200, roll * 10 - 200, roll);
                        int added = battle.Pickups.Count - start;
                        Assert.That(added, Is.InRange(2, 3));
                        Assert.AreEqual(PickupType.Score, battle.Pickups[start].Type);
                        Assert.AreEqual(PickupType.Power, battle.Pickups[start + 1].Type);
                        if (added == 3)
                        {
                            if (battle.Pickups[start + 2].Type == PickupType.Health)
                            {
                                heals++;
                            }
                            else
                            {
                                Assert.AreEqual(PickupType.Bomb, battle.Pickups[start + 2].Type);
                                refills++;
                            }
                        }
                    }
                    Assert.AreEqual(healthRates[health - 1], heals);
                    Assert.AreEqual(bombRates[bombs], refills);
                    foreach (var item in battle.Pickups)
                    {
                        Assert.That(item.X, Is.InRange(14f, 466f));
                        Assert.That(item.Y, Is.InRange(14f, 586f));
                    }
                }
            }
        }

        [Test]
        public void CollectedItemsOnlyApplyOnce()
        {
            var battle = new Battle(1);
            AdvanceLines(battle, 8);
            battle.DropLoot(240, 520, 0);
            battle.Tick(0.01f, 0, 0, false, false);
            Assert.IsEmpty(battle.Pickups);
            Assert.AreEqual(1, battle.ScorePopups.Count);
            battle.Tick(0.01f, 0, 0, false, false);
            Assert.AreEqual(100, battle.Score);
            Assert.AreEqual(1, battle.Player.PowerPoints);
            Assert.AreEqual(4, battle.Player.Health);
        }

        [TestCase(MobType.Patrol, 5, 1.4f, 0, 3, 90)]
        [TestCase(MobType.Familiar, 6, 1.6f, 0, 1, 85)]
        [TestCase(MobType.Guardian, 8, 2f, 0, 5, 80)]
        [TestCase(MobType.BloomWisp, 7, 1.25f, 0, 5, 100)]
        [TestCase(MobType.ThornFairy, 8, 1.4f, 14, 6, 105)]
        [TestCase(MobType.LotusImp, 8, 1.3f, 0, 5, 110)]
        [TestCase(MobType.ReedArcher, 7, 1.5f, 18, 6, 115)]
        [TestCase(MobType.PaperFamiliar, 6, 1.2f, 0, 5, 120)]
        [TestCase(MobType.MoonSentinel, 8, 1.3f, 0, 7, 125)]
        public void EnemyFiresAtPointBlankAndLimitsEachVolley(MobType type, int health,
            float interval, int offset, int count, int speed)
        {
            var shots = new BulletManager();
            var preview = new Mob(240, type);
            preview.Update(2 * interval, shots, 240, -1000);
            var mob = new Mob(240, type);
            Assert.AreEqual(health, mob.Health);
            mob.Update(interval, shots, 240, -1000);
            Assert.IsEmpty(shots.Items);
            mob.Update(interval, shots, preview.X - offset, preview.Y + preview.RenderSize / 2);
            Assert.AreEqual(count, shots.Items.Count);
            foreach (Bullet shot in shots.Items)
            {
                Assert.IsTrue(shot.Enemy);
                Assert.AreEqual(offset, Mathf.Abs(shot.X - mob.X), 0.001f);
                Assert.AreEqual(speed, new Vector2(shot.VelocityX, shot.VelocityY).magnitude, 0.001f);
            }
            var center = shots.Items[offset == 0 ? count / 2 : 1];
            Assert.AreEqual(0f, center.VelocityX, 0.001f);
            Assert.AreEqual(speed, center.VelocityY, 0.001f);
            for (int volley = 1; volley <= 2; volley++)
            {
                for (int pellet = 0; pellet < 9; pellet++)
                {
                    mob.DamageFromShot(volley);
                }
            }
            Assert.AreEqual(health - 4, mob.Health);
            Assert.AreEqual(0, mob.DamageFromShot(1));
        }

        [TestCase(BossType.Lillian)]
        [TestCase(BossType.Vivian)]
        [TestCase(BossType.Eleanor)]
        public void BossPhaseChangeClearsOnlyHostileShotsAndPreservesOriginalPatterns(BossType type)
        {
            var boss = new Boss(type);
            var shots = new BulletManager();
            void Volley(float seconds, int count, float speed, bool needle = false, bool orb = false)
            {
                int first = shots.Items.Count;
                boss.Update(seconds, shots, 240, 520);
                Assert.AreEqual(count, shots.Items.Count - first);
                for (int i = 0; i < count; i++)
                {
                    var shot = shots.Items[first + i];
                    Assert.IsTrue(shot.Enemy);
                    Assert.AreEqual(boss.X, shot.X);
                    Assert.AreEqual(boss.Y, shot.Y);
                    bool sideFan = count == 17 && i >= 11;
                    Assert.AreEqual(needle && !sideFan, shot.Needle);
                    Assert.AreEqual(orb, shot.Orb);
                    float magnitude = new Vector2(shot.VelocityX, shot.VelocityY).magnitude;
                    Assert.AreEqual(sideFan ? 192f : speed, magnitude, 0.001f);
                }
            }

            boss.Update(0.84f, shots, 240, 520);
            Assert.IsEmpty(shots.Items);
            switch (type)
            {
                case BossType.Lillian:
                    Volley(0.01f, 7, 155);
                    Volley(0.68f, 12, 115, orb: true);
                    break;
                case BossType.Vivian:
                    Volley(0.01f, 5, 163, needle: true);
                    Volley(0.54f, 5, 144);
                    break;
                case BossType.Eleanor:
                    Volley(0.01f, 7, 180, needle: true);
                    Volley(0.70f, 12, 168, orb: true);
                    break;
            }
            shots.Items.Add(new Bullet(240, 520, 0, -600, 1));
            boss.Damage(249);
            Assert.IsFalse(boss.AdvancePhase(shots));
            boss.Damage(1);
            Assert.IsTrue(boss.AdvancePhase(shots));
            Assert.IsTrue(boss.PhaseTwo);
            Assert.AreEqual(1, shots.Items.Count);
            Assert.IsFalse(shots.Items[0].Enemy);
            switch (type)
            {
                case BossType.Lillian:
                    Volley(1f, 24, 138, orb: true);
                    Volley(0.64f, 9, 178);
                    Volley(0.84f, 13, 150);
                    break;
                case BossType.Vivian:
                    Volley(1f, 14, 158, needle: true);
                    Volley(0.74f, 5, 205);
                    Volley(0.52f, 11, 95, orb: true);
                    break;
                case BossType.Eleanor:
                    Volley(1f, 16, 220, orb: true);
                    Volley(0.70f, 17, 218, needle: true);
                    Volley(0.42f, 14, 202, needle: true);
                    break;
            }
            int before = shots.Items.Count;
            Assert.IsFalse(boss.AdvancePhase(shots));
            Assert.AreEqual(before, shots.Items.Count);

            var close = new Boss(type);
            close.Damage(250);
            close.AdvancePhase(shots);
            shots.Items.Clear();
            var preview = new Boss(type);
            preview.Update(1f, new BulletManager(), 240, 520);
            close.Update(1f, shots, preview.X, preview.Y);
            Assert.IsEmpty(shots.Items);
        }

        [Test]
        public void BulletHeadingAndCullMarginRespectAllDirections()
        {
            Assert.AreEqual(0f, new Bullet(0, 0, 0, 0).HeadingRadians);
            foreach (int x in new[] { -1, 0, 1 })
            {
                foreach (int y in new[] { -1, 0, 1 })
                {
                    if (x == 0 && y == 0)
                    {
                        continue;
                    }
                    var bullet = new Bullet(240 + 260 * x, 300 + 320 * y, x, y);
                    var direction = new Vector2(x, y).normalized;
                    Assert.AreEqual(direction.x, Mathf.Sin(bullet.HeadingRadians), 0.001f);
                    Assert.AreEqual(direction.y, -Mathf.Cos(bullet.HeadingRadians), 0.001f);
                    Assert.IsFalse(bullet.Outside);
                    bullet.Move(1f);
                    Assert.IsTrue(bullet.Outside);
                }
            }
        }
    }
}
