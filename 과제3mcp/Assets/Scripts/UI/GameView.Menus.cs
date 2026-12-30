using UnityEngine;

namespace RebornBoss
{
    internal sealed partial class GameView
    {
        private static readonly string[] Numbers = { "01", "02", "03" };
        private static readonly Art[] Guardians = { Art.LillianArt, Art.VivianArt, Art.EleanorArt };
        private static readonly string[] Actions = { "이동", "사격", "폭탄", "저속 이동", "일시정지" };
        private static readonly string[] Classic = { "방향키 / 숫자패드", "Z", "X", "Shift", "Esc" };
        private static readonly string[] Alternate = { "방향키 / 숫자패드 / WASD", "Z / J", "X / K", "Shift / Space / L", "Esc" };
        private static readonly string[] PauseItems = { "계속하기", "처음부터 다시", "스테이지 선택", "환경설정", "타이틀로" };

        private void Focus(float x, float y, float width)
        {
            Box(x, y, width, 44, 0xFF29243A);
            Box(x, y + 8, 3, 28, Accent);
        }

        private void MenuItem(float x, float y, string caption, bool selected, float width = 344)
        {
            if (selected)
            {
                Focus(x, y, width);
            }
            Label(x + 30, y + 9, caption, selected ? Ink : Muted);
        }

        private void MenuBackground()
        {
            Image(Art.Title, 0, 0, 960, 600);
            Box(0, 0, 960, 600, 0x50080B13);
            Shade(0xF7080B13);
        }

        private void Shade(uint color)
        {
            Box(0, 0, 480, 600, color);
            for (int i = 0; i < 32; i++)
            {
                uint alpha = (color >> 24) * (uint)(32 - i) / 32;
                Box(480 + i * 6, 0, 6, 600, (alpha << 24) | 0x080B13);
            }
        }

        private void DrawTitle(Game game)
        {
            float angle = game.TitleTime * Mathf.PI / 10;
            Image(Art.TitleAtmosphere, -12 + 8 * Mathf.Sin(angle), -7.5f + 4 * Mathf.Cos(angle), 984, 615);
            Shade(0xC8080B13);
            if (game.Current == Page.Controls)
            {
                DrawControls(game.Alternate);
                return;
            }
            Label(64, 40, "RebornBoss", Accent, Caption);
            Label(64, 88, "이세계에 전생했더니", Ink, Title);
            Label(64, 140, "요정과 요괴들의", Ink, Title);
            Label(64, 192, "최종 보스가 되었습니다", Ink, Title);
            Box(64, 259, 96, 1, Accent);
            Label(64, 278, "수호자들의 탄막을 넘어", Muted, Caption);
            MenuItem(64, 320, "게임 시작", game.Selected == 0);
            MenuItem(64, 370, "조작법", game.Selected == 1);
            MenuItem(64, 420, "환경설정", game.Selected == 2);
            MenuItem(64, 470, "종료", game.Selected == 3);
            Label(64, 532, game.Alternate ? "방향키 / 숫자패드 / WASD로 선택" : "방향키 / 숫자패드로 선택", Muted, Caption);
            Label(64, 558, game.Alternate ? "Z / J / Enter로 결정" : "Z로 결정", Ink, Caption);
            Label(752, 558, "F11  전체화면 전환", Ink, Caption);
        }

        private void DrawControls(bool alt)
        {
            Box(0, 0, 960, 600, 0xE0080B13);
            Label(64, 40, "조작법", Ink, Title);
            MenuItem(64, 102, "조작법 1", !alt, 140);
            MenuItem(220, 102, "조작법 2", alt, 140);
            Label(64, 158, alt ? "좌우 방향키 / 숫자패드 4·6 / A·D로 변경 · 이번 실행 동안 유지"
                : "좌우 방향키 / 숫자패드 4·6으로 변경 · 이번 실행 동안 유지", Muted, Caption);
            Box(64, 194, 832, 1, Border);
            Box(520, 218, 1, 208, Border);
            Label(64, 214, "전투", Accent, Heading);
            for (int i = 0; i < Actions.Length; i++)
            {
                Label(64, 258 + i * 38, i == 1 ? "사격 (누르기)" : Actions[i], Muted, Caption);
                Label(232, 258 + i * 38, (alt ? Alternate : Classic)[i], Ink, Caption);
            }
            Label(552, 214, "메뉴와 대사", Accent, Heading);
            Label(552, 258, "메뉴 결정", Muted, Caption);
            Label(724, 258, alt ? "Z / J / Enter" : "Z", Ink, Caption);
            Label(552, 296, "메뉴 취소", Muted, Caption);
            Label(724, 296, alt ? "X / K / Esc" : "X / Esc", Ink, Caption);
            Label(552, 334, "다음 대사", Muted, Caption);
            Label(724, 334, "Enter", Ink, Caption);
            if (alt)
            {
                Label(552, 372, "대사 넘기기", Muted, Caption);
                Label(724, 372, "Ctrl / ; 누르기", Ink, Caption);
                Label(552, 410, "일시정지 중 R 재도전 · Q 타이틀", Muted, Caption);
            }
            Box(64, 450, 832, 1, Border);
            Label(64, 470, "저속 이동 중에는 피격 중심점이 보입니다.", Muted, Caption);
            Label(64, 500, "생명·폭탄은 3개로 시작 (최대 5개) · 초록은 점수 · P 10개로 파워 1단계", Muted, Caption);
            Label(64, 554, alt ? "Z / J / Enter 또는 X / K / Esc로 타이틀 돌아가기" : "Z 또는 X / Esc로 타이틀 돌아가기", Ink, Caption);
            Label(724, 554, "F11  전체화면 전환", Muted, Caption);
        }

        private void DrawLobby(Game game)
        {
            MenuBackground();
            int selected = game.Selected;
            bool open = selected < game.Unlocked;
            Image(Guardians[selected], 550, 35, 358.4f, 537.6f, open ? White : 0xFFB0B0B0);
            Label(64, 44, "스테이지 선택", Ink, Title);
            Label(64, 106, "수호자의 영역으로", Muted, Caption);
            Box(64, 146, 96, 1, Accent);
            for (int i = 0; i < 3; i++)
            {
                StageDefinition stage = StageDefinition.Get(i + 1);
                int y = 168 + i * 100;
                bool current = i == selected;
                bool unlocked = i < game.Unlocked;
                if (current)
                {
                    Focus(64, y - 6, 376);
                }
                Label(100, y + 5, Numbers[i], current ? Accent : Muted, Caption);
                Label(148, y, stage.Name, current ? Ink : Muted, Heading);
                Label(148, y + 37, stage.BossName, Muted, Caption);
                Label(148, y + 63, unlocked ? "플레이 가능" : "잠김", current ? Accent : Muted, Caption);
                if (!unlocked)
                {
                    Image(Art.Lock, 400, y + 64, 18, 18);
                }
                if (i < 2)
                {
                    Box(148, y + 91, 280, 1, 0x5039425A);
                }
            }
            if (!open)
            {
                if (game.LockedNotice)
                {
                    Label(64, 466, "아직 잠겨 있습니다.", Danger, Caption);
                }
                Label(64, 495, selected == 1 ? "1스테이지를 클리어하면 열립니다." : "2스테이지를 클리어하면 열립니다.", Ink, Caption);
            }
            Box(64, 528, 376, 1, Border);
            Label(64, 538, game.Alternate ? "방향키 / 숫자패드 / WASD 선택" : "방향키 / 숫자패드 선택", Muted, Caption);
            Label(64, 564, game.Alternate ? "Z / J / Enter 시작 · X / K / Esc 타이틀" : "Z 시작 · X / Esc 타이틀", Ink, Caption);
        }

        private void DrawResult(Game game)
        {
            var fight = game.Fight;
            bool final = fight.Cleared && fight.Stage == 3;
            MenuBackground();
            Image(Art.LeonArt, 550, 35, 358.4f, 537.6f);
            Label(64, 64, $"스테이지 {fight.Stage:00} · {fight.Definition.Name}", Muted, Caption);
            Label(64, 120, final ? "루미나리아 정복 성공" : fight.Cleared ? "스테이지 클리어" : "스테이지 실패",
                fight.Cleared ? Accent : Ink, Title);
            Box(64, 188, 96, 1, Accent);
            Label(64, 224, "획득 점수", Muted, Caption);
            Label(64, 256, fight.Score.ToString(), Ink, Title);
            Label(64, 312, $"전투 시간  {fight.ElapsedSeconds:F1}초", Muted, Caption);
            if (game.SaveFailed)
            {
                Label(64, 348, "저장 실패 · 이번 실행 중 해금은 유지됩니다.", Danger, Caption);
            }
            int retry = fight.Cleared ? 1 : 0;
            if (fight.Cleared)
            {
                MenuItem(64, 390, final ? "타이틀로" : "다음 스테이지", game.Selected == 0);
            }
            MenuItem(64, 390 + retry * 50, "재도전", game.Selected == retry);
            MenuItem(64, 440 + retry * 50, "스테이지 선택", game.Selected == retry + 1);
            Label(64, 556, game.Alternate ? "Z / J / Enter 결정 · X / K / Esc 스테이지 선택"
                : "Z로 결정 · X / Esc로 스테이지 선택", Muted, Caption);
        }

        private void DrawPause(Game game)
        {
            bool alt = game.Alternate;
            if (game.Fight.Phase == StagePhase.Ending)
            {
                Image(Art.Ending, 0, 0, 960, 600);
            }
            else
            {
                DrawField(game.Fight);
            }
            Box(0, 0, 480, 600, 0xF9080D17);
            Box(480, 0, 480, 600, Background);
            Box(480, 0, 1, 600, Border);
            Label(96, 86, "일시정지", Ink, Title);
            Box(96, 152, 64, 2, Accent);
            for (int i = 0; i < PauseItems.Length; i++)
            {
                MenuItem(96, 190 + i * 60, PauseItems[i], game.Selected == i);
            }
            Label(508, 134, "전투 조작", Ink, Heading);
            Box(508, 182, 388, 1, Border);
            for (int i = 0; i < 4; i++)
            {
                Label(508, 201 + i * 38, Actions[i], Ink, Caption);
                Label(620, 201 + i * 38, (alt ? Alternate : Classic)[i], Accent, Caption);
            }
            Box(508, 357, 388, 1, Border);
            Label(508, 376, "Enter  다음 대사", Muted, Caption);
            if (alt)
            {
                Label(508, 410, "Ctrl / ; 누르기  대사 빠르게 넘기기", Muted, Caption);
                Label(508, 444, "R  재도전    Q  타이틀", Muted, Caption);
            }
            Label(96, 536, alt ? "Z / J / Enter  결정    X / K / Esc  계속" : "Z  결정    X / Esc  계속", Muted, Caption);
            Label(704, 536, "F11  전체화면 전환", Muted, Caption);
        }

        private void DrawSettings(Game game)
        {
            var display = game.Display;
            var size = display.Resolution;
            int selected = game.SettingRow;
            Image(Art.TitleAtmosphere, 0, 0, 960, 600);
            Box(0, 0, 960, 600, 0xCF080B13);
            Label(96, 63, "환경설정", Ink, Title);
            Label(724, 82, "F11  전체화면 전환", Accent, Caption);
            Box(96, 137, 768, 1, Border);
            MenuItem(96, 177, "해상도", selected == 0, 768);
            Label(525, 186, $"<    {size.x} × {size.y}    >", selected == 0 ? Accent : Ink);
            MenuItem(96, 241, "화면 모드", selected == 1, 768);
            Label(525, 250, display.Fullscreen ? "<    전체화면    >" : "<    창 모드    >", selected == 1 ? Accent : Ink);
            Box(96, 321, 768, 1, Border);
            if (display.Pending)
            {
                Label(96, 354, "이 화면 설정을 유지할까요?", Ink, Heading);
                Label(96, 407, $"{display.SecondsLeft}초 후 이전 설정으로 돌아갑니다.", Accent);
                Label(96, 528, "Z / Enter  유지    X / Esc  되돌리기", Ink, Caption);
            }
            else
            {
                MenuItem(96, 354, "적용", selected == 2);
                MenuItem(96, 412, "돌아가기", selected == 3);
                if (display.Changed || selected == 2)
                {
                    Label(470, 366, display.Changed ? "적용 후 15초 안에 확정하세요." : "현재 사용 중인 설정입니다.", Accent, Caption);
                }
                Label(96, 502, "상하  항목 선택    좌우  값 변경    Z / Enter  결정    X / Esc  취소", Ink, Caption);
                Label(96, 536, Application.isEditor ? "에디터에서는 실제 창 크기가 바뀌지 않습니다."
                    : "화면 비율이 달라도 전투 영역은 그대로 유지됩니다.", Muted, Caption);
            }
        }

        private void DrawConsole(CheatConsole console)
        {
            Box(0, 0, 960, 600, 0x90000000);
            Box(24, 24, 568, 236, Background);
            Box(24, 24, 568, 2, Accent);
            Label(44, 41, "치트 콘솔", Ink, Heading);
            Label(356, 49, "Enter 실행 · Esc 닫기", Muted, Caption);
            Box(44, 90, 528, 42, Border);
            Box(45, 91, 526, 40, 0xFF171B28);
            Label(57, 98, ">", Accent);
            Label(82, 98, console.Command.Length == 0 ? "명령어 입력" : console.Command,
                console.Command.Length == 0 ? Muted : Ink);
            Label(44, 142, console.Feedback, Ink, Caption);
            Box(44, 174, 528, 1, Border);
            Label(44, 187, "full", Accent, Caption);
            Label(142, 187, "파워 최대 · 무적", Muted, Caption);
            Label(301, 187, "boss", Accent, Caption);
            Label(406, 187, "보스까지 이동", Muted, Caption);
            Label(44, 217, "killboss", Accent, Caption);
            Label(142, 217, "보스 처치", Muted, Caption);
            Label(301, 217, "unlockall", Accent, Caption);
            Label(406, 217, "전 스테이지 개방", Muted, Caption);
        }
    }
}
