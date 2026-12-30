using UnityEngine.InputSystem;

namespace RebornBoss
{
    internal sealed class CheatConsole
    {
        private bool chordDown;
        private bool releasing;

        public bool Open { get; private set; }
        public bool UnlockAll { get; private set; }
        public string Command { get; private set; } = "";
        public string Feedback { get; private set; } = "";

        public bool Handle(GameKeys keys, Battle battle)
        {
            bool ctrl = keys.Held(Key.LeftCtrl);
            bool shift = keys.Held(Key.LeftShift);
            bool c = keys.Held(Key.C);
            bool toggle = ctrl && shift && c && !chordDown;
            chordDown = ctrl && shift && c;
            if (releasing)
            {
                releasing = ctrl || shift || c || keys.Held(Key.Escape);
                return releasing;
            }
            if (toggle || (Open && keys.Press(Key.Escape)))
            {
                Open = !Open;
                releasing = !Open;
                Feedback = Command = "";
                return true;
            }
            if (!Open)
            {
                return false;
            }
            if (keys.Enter)
            {
                if (Command.Length > 0)
                {
                    Feedback = Execute(battle);
                    Command = "";
                }
                return true;
            }
            if (keys.Press(Key.Backspace) && Command.Length > 0)
            {
                Command = Command.Substring(0, Command.Length - 1);
            }
            if (!ctrl && !keys.Held(Key.RightCtrl))
            {
                for (int i = 0; i < 26 && Command.Length < 24; i++)
                {
                    if (keys.Press(Key.A + i))
                    {
                        Command += (char)('a' + i);
                    }
                }
            }
            return true;
        }

        private string Execute(Battle battle)
        {
            if (Command == "unlockall")
            {
                UnlockAll = true;
                return "이번 실행에서 모든 스테이지를 개방했습니다.";
            }
            if (Command != "full" && Command != "boss" && Command != "killboss")
            {
                return "알 수 없는 명령입니다.";
            }
            if (battle == null)
            {
                return "스테이지 안에서 사용할 수 있는 명령입니다.";
            }
            if (Command == "full")
            {
                return battle.ApplyFullCheat() ? "파워 최대 및 무적을 적용했습니다." : "이미 전투가 끝났습니다.";
            }
            if (Command == "boss")
            {
                return battle.SkipToBossForCheat() ? "보스 등장으로 이동했습니다." : "이미 보스 구간에 도달했습니다.";
            }
            return battle.DefeatBossForCheat() ? "보스를 처치했습니다." : "현재 처치할 보스가 없습니다.";
        }
    }
}
