using UnityEngine;

namespace RebornBoss
{
    internal sealed partial class GameView
    {
        private static readonly Art[] Backgrounds = { Art.Forest, Art.Lake, Art.Shrine };
        private static readonly Art[] BossArt = { Art.Lillian, Art.Vivian, Art.Eleanor };
        private static readonly Art[] MobArt =
        {
            Art.PatrolFairy, Art.MistFamiliar, Art.BarrierGuardian, Art.BloomWisp, Art.ThornFairy,
            Art.LotusImp, Art.ReedArcher, Art.PaperFamiliar, Art.MoonSentinel
        };
        private static readonly string[] StageNames = { "스테이지 01", "스테이지 02", "스테이지 03" };
        private static readonly string[] Stock = { "0 / 5", "1 / 5", "2 / 5", "3 / 5", "4 / 5", "5 / 5" };
        private static readonly string[] Power = { "0 / 4", "1 / 4", "2 / 4", "3 / 4", "4 / 4" };
        private int lastSecond = -1, lastScore = -1, lastPower = -1;
        private string timeText, scoreText, powerText;

        private void DrawBattle(Battle fight, bool alternate)
        {
            if (fight.Phase == StagePhase.Ending)
            {
                Image(Art.Ending, 0, 0, 960, 600);
            }
            else
            {
                DrawField(fight);
                DrawHud(fight);
            }

            if (fight.DialogueCount > 0)
            {
                var line = Dialogue.Lines(fight.Phase, fight.Stage)[fight.DialogueIndex];
                Box(0, 0, 960, 600, 0x40000000);
                Box(0, 402, 960, 198, 0xFA080D17);
                Image(line.Portrait, 32, 346, 160, 240);
                Label(224, 417, line.Name, Accent, Heading);
                Box(224, 458, 672, 1, Border);
                Label(224, 474, line.First);
                Label(224, 506, line.Second);
                bool last = fight.Phase == StagePhase.Ending && fight.DialogueIndex + 1 == fight.DialogueCount;
                Label(224, 550, last ? "Enter  결과 보기" : "Enter  다음 대사", Ink, Caption);
                if (alternate)
                {
                    Label(460, 550, "Ctrl / ; 누르기  빠르게 넘기기", Muted, Caption);
                }
                Label(824, 550, $"{fight.DialogueIndex + 1:00} / {fight.DialogueCount:00}", Muted, Caption);
            }
        }

        private void DrawField(Battle fight)
        {
            DrawBackground(Backgrounds[fight.Stage - 1], fight.ElapsedSeconds);
            for (int i = 0; i < fight.Mobs.Count; i++)
            {
                Mob mob = fight.Mobs[i];
                Frame(MobArt[(int)mob.Type], mob.X, mob.Y, mob.RenderSize, mob.RenderSize, mob.Column, 0, 4, 1);
            }
            Boss boss = fight.Boss;
            if (boss.Visible && fight.Phase is StagePhase.BossIntro or StagePhase.Boss or StagePhase.BossDefeat or StagePhase.ClearDialogue)
            {
                Frame(BossArt[(int)boss.Type], boss.X, boss.Y, boss.DisplaySize, boss.DisplaySize, boss.Column, boss.Row, 4, 9);
            }
            DrawBullets(fight);
            for (int i = 0; i < fight.Pickups.Count; i++)
            {
                DrawPickup(fight.Pickups[i]);
            }

            Player player = fight.Player;
            if (player.Visible)
            {
                Frame(Art.Leon, player.X, player.Y, Player.RenderWidth, Player.RenderHeight, player.Column, player.Row, 4, 9);
            }
            if (player.Slow)
            {
                Image(Art.Hitbox, player.X - 6, player.Y - 6, 12, 12);
            }
            for (int i = 0; i < fight.ScorePopups.Count; i++)
            {
                var popup = fight.ScorePopups[i];
                float x = Mathf.Clamp(popup.X - 20, 8, 424);
                float y = Mathf.Clamp(popup.Y - 26 - popup.Age * 32, 8, 556);
                Box(x - 4, y - 3, 52, 26, 0xC0102C24);
                Label(x, y, "+100", 0xFF86E7AB, Caption);
            }
            for (int i = 0; i < fight.Effects.Count; i++)
            {
                var e = fight.Effects[i];
                Frame(Art.Explosion, e.X, e.Y, 64, 64, Mathf.Min(5, (int)(e.Age / 0.06f)), 0, 6, 1);
            }
            if (fight.HitEffectSeconds > 0)
            {
                int column = Mathf.Clamp((int)((0.24f - fight.HitEffectSeconds) / 0.06f), 0, 3);
                Frame(Art.PlayerHit, player.X, player.Y, 64, 64, column, 0, 4, 1);
            }
            if (fight.BombEffectSeconds > 0)
            {
                Box(0, 0, 480, 600, 0x30A99CFF);
                int column = Mathf.Clamp((int)((0.36f - fight.BombEffectSeconds) / 0.06f), 0, 5);
                Frame(Art.BombEffect, player.X, player.Y, 128, 128, column, 0, 6, 1);
            }
        }

        private void DrawBackground(Art art, float seconds)
        {
            // The next tile fades over the last 96 pixels of the previous one.
            float offset = seconds * 24 % 504;
            var batch = Batch(art);
            for (int i = -2; i <= 1; i++)
            {
                float top = offset + i * 504;
                if (top < 600 && top > -600)
                {
                    batch.Add(new Vector2(240, -top - 348), new Vector2(240, 0), new Vector2(0, 252),
                        new Rect(0, 0, 1, 0.84f), Tint(0xFFB8B8B8), Tint(0xFFB8B8B8));
                    batch.Add(new Vector2(240, -top - 48), new Vector2(240, 0), new Vector2(0, 48),
                        new Rect(0, 0.84f, 1, 0.16f), Tint(0xFFB8B8B8), Tint(0x00B8B8B8));
                }
            }
        }

        private void DrawBullets(Battle fight)
        {
            // Batch by texture, with hostile bullets on top of the player's shots.
            for (int group = 0; group < 4; group++)
            {
                Art art = group switch
                {
                    0 => Art.PlayerShot,
                    1 => Art.EnemyPetal,
                    2 => Art.EnemyOrb,
                    _ => Art.EnemyNeedle
                };
                var image = media[art];
                ArtLayer batch = null;
                for (int i = 0; i < fight.Bullets.Count; i++)
                {
                    Bullet b = fight.Bullets[i];
                    if ((!b.Enemy ? 0 : b.Orb ? 2 : b.Needle ? 3 : 1) != group)
                    {
                        continue;
                    }
                    batch ??= Batch(art);
                    float angle = b.HeadingRadians;
                    float sin = Mathf.Sin(angle), cos = Mathf.Cos(angle);
                    var right = new Vector2(cos, -sin) * (image.width * Bullet.RenderScale / 2);
                    var up = new Vector2(sin, cos) * (image.height * Bullet.RenderScale / 2);
                    batch.Add(new Vector2(b.X, -b.Y), right, up, FullUV, Color.white, Color.white);
                }
            }
        }

        private void DrawPickup(Pickup item)
        {
            if (item.Age > 10 && (int)(item.Age * 8) % 2 == 0)
            {
                return;
            }
            float x = item.X, y = item.Y;
            switch (item.Type)
            {
                case PickupType.Score:
                    Box(x - 4, y - 11, 8, 22, 0xFF102C24);
                    Box(x - 8, y - 8, 16, 16, 0xFF102C24);
                    Box(x - 11, y - 4, 22, 8, 0xFF102C24);
                    Box(x - 3, y - 9, 6, 18, 0xFF86E7AB);
                    Box(x - 6, y - 6, 12, 12, 0xFF86E7AB);
                    Box(x - 9, y - 3, 18, 6, 0xFF86E7AB);
                    Box(x - 2, y - 4, 4, 6, 0xFFE5FFF0);
                    break;
                case PickupType.Power:
                    Box(x - 11, y - 11, 22, 22, Accent);
                    Box(x - 9, y - 9, 18, 18, 0xFF302B47);
                    Label(x - 5, y - 11, "P", Ink, Caption);
                    break;
                default:
                    Image(item.Type == PickupType.Health ? Art.Life : Art.Bomb, x - 12, y - 12, 24, 24);
                    break;
            }
        }

        private void DrawHud(Battle fight)
        {
            var player = fight.Player;
            Quad(Art.Title, 480, 0, 480, 600, new Rect(0.5f, 0, 0.5f, 1), White);
            Box(480, 0, 480, 600, 0xF80E111A);
            Box(480, 0, 1, 600, Border);
            Label(520, 30, StageNames[fight.Stage - 1], Accent, Caption);
            Label(520, 58, fight.Definition.Name, Ink, Heading);
            Box(520, 110, 392, 1, Border);
            Label(520, 128, "생명");
            Label(520, 175, "폭탄");
            for (int i = 0; i < Player.MaxHealth; i++)
            {
                Image(Art.Life, 624 + i * 32, 129, 24, 24, i < player.Health ? White : 0x35FFFFFF);
            }
            for (int i = 0; i < Player.MaxBombs; i++)
            {
                Image(Art.Bomb, 624 + i * 32, 176, 24, 24, i < player.Bombs ? White : 0x35FFFFFF);
            }
            Label(816, 130, Stock[player.Health], Ink, Caption);
            Label(816, 177, Stock[player.Bombs], Ink, Caption);
            Box(520, 226, 392, 125, Background);
            Box(520, 226, 392, 1, Border);
            Box(520, 350, 392, 1, Border);
            if (fight.Phase == StagePhase.Waves || fight.Phase == StagePhase.Boss)
            {
                bool boss = fight.Phase == StagePhase.Boss;
                Label(536, 244, boss ? fight.Definition.BossName : "일반 적 구간", Ink, Heading);
                Label(536, 284, boss ? (fight.Boss.PhaseTwo ? fight.Definition.Pattern2 : fight.Definition.Pattern1)
                    : "구간 진행도", boss ? Accent : Muted, Caption);
                if (boss)
                {
                    Label(816, 284, "보스 체력", Muted, Caption);
                }
                float progress = boss ? (float)fight.Boss.Health / Boss.MaxHealth : fight.WaveSeconds / Battle.WaveDurationSeconds;
                Box(536, 321, 360, 8, Border);
                Box(536, 321, 360 * Mathf.Clamp01(progress), 8, Accent);
            }
            else if (fight.Phase == StagePhase.BossIntro)
            {
                Label(536, 244, "보스 등장", Ink, Heading);
                Label(536, 284, fight.Definition.BossName, Muted, Caption);
            }
            else
            {
                Label(536, 244, fight.Cleared ? "스테이지 클리어" : "도입 대사", Ink, Heading);
            }

            if (fight.DialogueCount > 0)
            {
                return;
            }

            Image(Art.LeonArt, 746, 352, 158, 237, 0x1CFFFFFF);
            int elapsed = (int)fight.ElapsedSeconds;
            if (elapsed != lastSecond)
            {
                lastSecond = elapsed;
                timeText = $"{elapsed / 60:00}:{elapsed % 60:00}";
            }
            if (fight.Score != lastScore)
            {
                lastScore = fight.Score;
                scoreText = lastScore.ToString("D7");
            }
            if (lastPower != player.PowerPoints)
            {
                lastPower = player.PowerPoints;
                powerText = player.Power == Player.MaxPower ? "최대" : $"P {lastPower % Player.PowerPerLevel}/{Player.PowerPerLevel}";
            }
            Label(520, 373, "점수", Muted, Caption);
            Label(520, 398, scoreText, Ink, Title);
            Label(520, 460, "전투 시간", Muted, Caption);
            Label(520, 488, timeText);
            Label(736, 460, "파워", Muted, Caption);
            Label(736, 488, Power[player.Power]);
            Label(812, 490, powerText, player.Power == Player.MaxPower ? Accent : Muted, Caption);
            for (int i = 0; i < Player.MaxPower; i++)
            {
                float fill = Mathf.Clamp01((float)player.PowerPoints / Player.PowerPerLevel - i);
                Box(736 + i * 44, 522, 36, 4, Border);
                Box(736 + i * 44, 522, 36 * fill, 4, Accent);
            }
            Label(520, 560, "Esc  일시정지", Muted, Caption);
        }
    }
}
