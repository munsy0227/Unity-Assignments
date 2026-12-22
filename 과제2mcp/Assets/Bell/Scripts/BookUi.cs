using System;
using UnityEngine;
using static FallenBell.Ink;

namespace FallenBell
{
    internal sealed class BookUi : IDisposable
    {
        private static readonly Color Ivory = new(1, 0.966f, 0.879f);
        private static readonly Color Brass = new(0.95f, 0.78f, 0.47f);
        private static readonly Color Dark = new(0.019f, 0.038f, 0.065f);
        private static readonly Color Rose = new(0.88f, 0.2f, 0.224f);
        private static readonly string[] Chapters = { "I", "II", "III" };
        private static readonly string[] Lines =
        {
            "왕이 장송의 종을 봉한 뒤로 죽은 이들은 숲을 떠나지 못했다.\n마지막 장송기사는 망자들의 이름을 검에 새기고 길을 나섰다.",
            "물에 잠긴 성당에서 옛 종지기들이 아직도 줄을 당긴다.\n물결에 실려 오는 노랫소리가 왕성으로 가는 길을 일러 준다.",
            "왕은 먼저 떠난 딸의 목소리를 붙잡으려 온 나라의 종을 멈췄다.\n이제 종탑과 기사 사이에는 늙은 왕이 홀로 서 있다."
        };
        private static readonly string[] HelpKeys =
        {
            "A  D   /   ←  →", "SPACE", "SPACE  ×  2", "SHIFT", "J", "K", "E", "S  +  SPACE", "ESC   /   F11"
        };
        private static readonly string[] HelpText =
        {
            "좌우로 이동", "점프", "공중에서 한 번 더 점프   ·   영혼 10",
            "짧은 대시로 공격 회피", "검으로 공격   ·   길게 눌러 연속 베기", "체력 25 회복   ·   영혼 30",
            "종 울리기", "높은 샛길에서 내려오기", "일시 정지   /   전체 화면 전환"
        };

        private readonly Texture2D crest = Load("Sigil");
        private readonly Font serif = Resources.Load<Font>("Bell/Ui/BellSerif");
        private readonly Font sans = Resources.Load<Font>("Bell/Ui/BellSans");
        private readonly GUIStyle type = new() { wordWrap = false, clipping = TextClipping.Overflow };
        private readonly GUIContent label = new();
        private readonly Texture2D shade;
        private float scale;
        private float left;
        private float top;
        private float opacity;
        private float clock;

        public BookUi()
        {
            type.normal.textColor = Color.white;
            shade = new Texture2D(128, 1, TextureFormat.RGBA32, false) { wrapMode = TextureWrapMode.Clamp };
            for (int i = 0; i < 128; i++)
            {
                shade.SetPixel(i, 0, Fade(Color.white, 1 - Mathf.SmoothStep(0, 1, i / 127f)));
            }
            shade.Apply(false, true);
        }

        public void Dispose()
        {
            UnityEngine.Object.Destroy(shade);
        }

        private Rect R(float x, float y, float w, float h)
        {
            return new Rect(left + x * scale, top + y * scale, w * scale, h * scale);
        }

        private void Tint(Color color)
        {
            color.a *= opacity;
            GUI.color = color;
        }

        private void Box(float x, float y, float w, float h, Color color)
        {
            if (w > 0 && h > 0)
            {
                Tint(color);
                GUI.DrawTexture(R(x, y, w, h), Texture2D.whiteTexture);
            }
        }

        private void Wash(Color color)
        {
            Tint(color);
            GUI.DrawTexture(new Rect(0, 0, Screen.width, Screen.height), Texture2D.whiteTexture);
        }

        private void Ribbon(float center, float y, float width, float h, Color color)
        {
            Tint(color);
            Rect rect = R(center - width * 0.5f, y, width, h);
            GUI.DrawTextureWithTexCoords(new Rect(rect.x, rect.y, rect.width * 0.5f, rect.height), shade, new Rect(1, 0, -1, 1));
            GUI.DrawTexture(new Rect(rect.center.x, rect.y, rect.width * 0.5f, rect.height), shade);
        }

        private void Diamond(float x, float y, float d, Color color)
        {
            Matrix4x4 before = GUI.matrix;
            GUIUtility.RotateAroundPivot(45, R(x, y, 0, 0).position);
            Box(x - d / 2, y - d / 2, d, d, color);
            GUI.matrix = before;
        }

        private void Text(string value, float x, float y, int size, Color color,
            TextAnchor align = TextAnchor.MiddleCenter, bool heading = false)
        {
            type.font = heading ? serif : sans;
            type.alignment = align;
            type.fontSize = Mathf.Max(10, Mathf.RoundToInt(size * scale));
            label.text = value;
            Rect rect = R(x, y - size * 1.5f, 0, size * 3);
            rect.y += Mathf.Max(1, size * scale * 0.057f);
            Tint(new Color(0.01f, 0.02f, 0.03f, color.a * 0.92f));
            type.Draw(rect, label, false, false, false, false);
            rect.y -= Mathf.Max(1, size * scale * 0.057f);
            Tint(color);
            type.Draw(rect, label, false, false, false, false);
        }

        private void Ornament(float center, float y, float width)
        {
            Color gold = Fade(Brass, 0.69f);
            Ribbon(center, y, width, 1.7f, gold);
            Diamond(center, y, 10, Brass);
            Diamond(center, y, 6, Dark);
            Diamond(center - 21, y, 4, Brass);
            Diamond(center + 21, y, 4, Brass);
        }

        public void Draw(BellGame game)
        {
            scale = Mathf.Min(Screen.width / 1920f, Screen.height / 1080f);
            left = (Screen.width - 1920 * scale) / 2;
            top = (Screen.height - 1080 * scale) / 2;
            opacity = 1;
            clock = Time.unscaledTime;
            Color original = GUI.color;
            switch (game.Mode)
            {
                case ScreenMode.Title:
                    Title(game);
                    break;
                case ScreenMode.Intro:
                    Chapter(game.Run.Map.Index);
                    break;
                case ScreenMode.Playing:
                    Status(game.Run);
                    break;
                case ScreenMode.Paused:
                    Menu(game, "잠시 멈춤", "P A U S E");
                    break;
                case ScreenMode.Help:
                    Help();
                    break;
                case ScreenMode.Confirm:
                    Menu(game, "새 여정을 시작할까요?", "지금까지의 진행 기록은 사라집니다");
                    break;
                case ScreenMode.Dying:
                    Wash(Fade(Dark, Mathf.Clamp01(game.Elapsed) * 0.76f));
                    Text("종소리를 따라 돌아갑니다", 960, 540, 40, Fade(Ivory, game.Elapsed * 2), heading: true);
                    break;
                case ScreenMode.Crossing:
                    Wash(Fade(Ivory, Mathf.SmoothStep(0, 1, (game.Elapsed - game.CrossingDuration + 1.68f) / 1.64f)));
                    break;
                case ScreenMode.Ending:
                    Ending(game.Elapsed);
                    break;
            }
            if (game.FadeIn > 0)
            {
                Wash(Fade(Dark, game.FadeIn * 1.4f));
            }
            GUI.color = original;
        }

        private void Title(BellGame game)
        {
            Tint(Fade(Dark, 0.54f));
            GUI.DrawTexture(new Rect(0, 0, Screen.width * 0.69f, Screen.height), shade);
            const float center = 485;
            Ornament(center, 216, 485);
            Text("망자의 종", center, 338, 123, Ivory, heading: true);
            Text("B E L L    O F    T H E    F A L L E N", center, 449, 28, Brass, heading: true);
            Ornament(center, 516, 606);
            Options(game, center, 616, 74);
            Footer(game);
        }

        private void Options(BellGame game, float cx, float y, float space)
        {
            var choices = game.Options;
            for (int i = 0; i < choices.Length; i++, y += space)
            {
                bool selected = game.Selected == i;
                if (selected)
                {
                    Ribbon(cx, y - 28, 538, 59, new Color(0.5f, 0.36f, 0.18f, 0.36f));
                    Ribbon(cx, y - 29, 512, 1.5f, Fade(Brass, 0.74f));
                    Ribbon(cx, y + 30, 512, 1.5f, Fade(Brass, 0.74f));
                    float offset = 169 + Mathf.Sin(clock * 2.8f) * 4;
                    Diamond(cx + offset, y, 8, Brass);
                    Diamond(cx - offset, y, 8, Brass);
                }
                Text(choices[i], cx, y, selected ? 32 : 29, selected ? Brass : Ivory, heading: true);
            }
        }

        private void Footer(BellGame game)
        {
            Text("↑ ↓   선택       Enter   확인", 106, 1006, 22, Fade(Ivory, 0.86f), TextAnchor.MiddleLeft);
            Text("← →   음량    " + game.VolumeLevel + " / 10", 1814, 1006, 22, Ivory, TextAnchor.MiddleRight);
        }

        private void Chapter(int index)
        {
            Wash(Fade(Dark, 0.66f));
            Text("C H A P T E R     " + Chapters[index], 960, 291, 25, Brass, heading: true);
            Text(Course.Names[index], 960, 398, 79, Ivory, heading: true);
            Ornament(960, 500, 782);
            Text(Lines[index], 960, 620, 32, Ivory, heading: true);
            Prompt("Enter    여정 시작", 871);
        }

        private void Menu(BellGame game, string title, string caption)
        {
            Wash(Fade(Dark, 0.81f));
            Text(caption, 960, 241, 23, Brass, heading: true);
            Text(title, 960, 335, 63, Ivory, heading: true);
            Ornament(960, 419, 683);
            Options(game, 960, 525, 77);
            Footer(game);
        }

        private void Help()
        {
            Wash(Fade(Dark, 0.91f));
            Text("장송기사의 검", 960, 125, 58, Ivory, heading: true);
            Ornament(960, 202, 659);
            for (int i = 0; i < HelpKeys.Length; i++)
            {
                float y = 277 + i * 65;
                Text(HelpKeys[i], 834, y, 26, Brass, TextAnchor.MiddleRight);
                Diamond(882, y, 4, Brass);
                Text(HelpText[i], 932, y, 27, Ivory, TextAnchor.MiddleLeft);
            }
            Text("영혼은 20까지 저절로 차오릅니다. 망자를 쓰러뜨리거나 보스에게 검을 맞혀 더 모을 수 있습니다.",
                960, 891, 23, new Color(0.64f, 0.88f, 0.91f));
            Prompt("Esc    돌아가기", 998);
        }

        private void Prompt(string text, float y)
        {
            Text(text, 960, y, 25, Fade(Ivory, 0.87f + 0.12f * Mathf.Sin(clock * 3)));
        }

        private void Ending(float elapsed)
        {
            Wash(Fade(Ivory, Mathf.Max(0, 1 - elapsed * 0.56f)));
            Tint(Fade(Dark, 0.76f * Mathf.Clamp01(elapsed / 3)));
            GUI.DrawTextureWithTexCoords(new Rect(Screen.width * 0.33f, 0, Screen.width * 0.67f, Screen.height),
                shade, new Rect(1, 0, -1, 1));
            opacity = Mathf.Clamp01((elapsed - 0.8f) / 1.7f);
            Text("마지막 종소리", 1410, 337, 63, Ivory, heading: true);
            Ornament(1410, 425, 588);
            Text("종이 울리자 검에 깃든 이름들이 별처럼 흩어졌다.\n마지막으로 불린 이름은 장송기사의 것이었다.",
                1410, 547, 28, Ivory, heading: true);
            Text("그해 봄, 왕국에는 다시 새벽이 찾아왔다.", 1410, 680, 26, Brass, heading: true);
            Text("Enter    첫 화면으로", 1410, 911, 23, Ivory);
            opacity = 1;
        }

        private void Status(Journey run)
        {
            var hero = run.Hero;
            var life = hero.Life;
            Ribbon(175, 36, 1120, 125, Fade(Dark, 0.72f));
            Meter(113, 58, 330, 22, life.Health, Rose);
            Meter(114, 97, 270, 16, life.Souls, Soul);
            Box(168, 94, 2, 22, Ivory);
            Text(life.Health + " HP", 462, 69, 21, Ivory, TextAnchor.MiddleLeft);
            Text(life.Souls + " SP", 405, 104, 20, Ivory, TextAnchor.MiddleLeft);
            Tint(Color.white);
            GUI.DrawTexture(R(37, 33, 109, 109), crest);
            bool ready = hero.DashCooldown == 0;
            float dash = 1 - hero.DashCooldown / (float)Knight.DashDelay;
            Box(143, 133, 107, 3, Fade(Dark, 0.86f));
            Box(143, 133, 107 * dash, 3, ready ? Brass : Ivory);
            Diamond(253, 134, 7, ready ? Brass : Dark);
            int index = run.Map.Index;
            Ribbon(1820, 45, 812, 83, Fade(Dark, 0.61f));
            Text(Chapters[index] + "     " + Course.Names[index], 1854, 76, 28, Ivory, TextAnchor.MiddleRight, true);
            float marker = Mathf.Clamp01(run.Hero.Position.x / run.Map.Exit);
            Box(1634, 109, 220, 2, Fade(Ivory, 0.3f));
            Box(1634, 109, 220 * marker, 2, Brass);
            for (int i = 1; i <= 2; i++)
            {
                Diamond(1634 + 220 * run.Map.Bells[i] / run.Map.Exit, 110, 8, run.Checkpoint >= i ? Brass : Ivory);
            }
            if (run.InArena)
            {
                var boss = run.Map.Boss;
                Ribbon(960, 923, 1492, 127, Fade(Dark, 0.77f));
                Text(Course.BossNames[index], 960, 961, 33, Ivory, heading: true);
                Meter(512, 1001, 896, 15, 100f * boss.Health / boss.MaxHealth, Rose);
                Diamond(510, 1008, 12, Brass);
            }
            else if (run.AtExit || run.MessageTicks > 0 || run.Map.Boss.Dead)
            {
                string next = index == 2 ? "돌계단을 올라 장송의 종을 울리세요" : "오른쪽 종으로 향하세요";
                string message = run.AtExit ? "E    종을 울린다" : run.MessageTicks > 0 ? run.Message : next;
                Ribbon(960, 927, 1450, 87, Fade(Dark, 0.88f));
                Text(message, 960, 969, 27, Ivory);
            }
            if (hero.Hurt > 0)
            {
                Wash(Fade(Rose, hero.Hurt * 0.012f));
            }
        }

        private void Meter(float x, float y, float w, float h, float value, Color tint)
        {
            Box(x - 4, y - 4, w + 8, h + 8, Fade(Brass, 0.9f));
            Box(x - 3, y - 3, w + 6, h + 6, Dark);
            float fill = w * value / 100;
            Box(x, y, fill, h, tint);
            Box(x, y, fill, h * 0.26f, Fade(Ivory, 0.19f));
            Box(x, y + h * 0.69f, fill, h * 0.31f, Fade(Dark, 0.24f));
            Diamond(x + w + 4, y + h / 2, h * 0.78f, Brass);
            Diamond(x + w + 4, y + h / 2, h * 0.48f, Dark);
        }
    }
}
