using UnityEngine.InputSystem;

namespace RebornBoss
{
    internal readonly struct GameKeys
    {
        private readonly Keyboard keyboard;
        private readonly bool alternate;

        public GameKeys(Keyboard keyboard, bool alternate)
        {
            this.keyboard = keyboard;
            this.alternate = alternate;
        }

        public bool Press(Key key) => keyboard != null && keyboard[key].wasPressedThisFrame;
        public bool Held(Key key) => keyboard != null && keyboard[key].isPressed;
        public bool Enter => Press(Key.Enter) || Press(Key.NumpadEnter);
        public bool EnterHeld => Held(Key.Enter) || Held(Key.NumpadEnter);
        public bool Confirm => Press(Key.Z) || (alternate && (Press(Key.J) || Enter));
        public bool Cancel => Bomb || Press(Key.Escape);
        public bool Bomb => Press(Key.X) || (alternate && Press(Key.K));
        public bool Shoot => Held(Key.Z) || (alternate && Held(Key.J));
        public bool Slow => Held(Key.LeftShift) || Held(Key.RightShift) ||
                            (alternate && (Held(Key.Space) || Held(Key.L)));
        public bool Skip => alternate && (Held(Key.LeftCtrl) || Held(Key.RightCtrl) || Held(Key.Semicolon));

        private bool Right => Press(Key.RightArrow) || Press(Key.Numpad6) || (alternate && Press(Key.D));
        private bool Left => Press(Key.LeftArrow) || Press(Key.Numpad4) || (alternate && Press(Key.A));
        private bool Down => Press(Key.DownArrow) || Press(Key.Numpad2) || (alternate && Press(Key.S));
        private bool Up => Press(Key.UpArrow) || Press(Key.Numpad8) || (alternate && Press(Key.W));

        private static int Axis(bool positive, bool negative) => (positive ? 1 : 0) - (negative ? 1 : 0);

        public int Horizontal => Axis(Right, Left);
        public int Vertical => Axis(Down, Up);
        public int Menu => Axis(Down || Right, Up || Left);

        public int X => Axis(
            Held(Key.RightArrow) || Held(Key.Numpad6) || Held(Key.Numpad3) || Held(Key.Numpad9) || (alternate && Held(Key.D)),
            Held(Key.LeftArrow) || Held(Key.Numpad4) || Held(Key.Numpad1) || Held(Key.Numpad7) || (alternate && Held(Key.A)));

        public int Y => Axis(
            Held(Key.DownArrow) || Held(Key.Numpad2) || Held(Key.Numpad1) || Held(Key.Numpad3) || (alternate && Held(Key.S)),
            Held(Key.UpArrow) || Held(Key.Numpad8) || Held(Key.Numpad7) || Held(Key.Numpad9) || (alternate && Held(Key.W)));
    }
}
