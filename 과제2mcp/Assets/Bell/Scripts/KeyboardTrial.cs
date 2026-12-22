#if UNITY_EDITOR || BELL_REHEARSAL
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.LowLevel;

namespace FallenBell
{
    // Drives the shipping keyboard path, one 60 Hz frame at a time, inside the standalone test player.
    // The device belongs to this player. No operating system key events are sent.
    internal sealed class KeyboardTrial
    {
        private readonly Keyboard keyboard;
        private Rehearsal bot;
        private ScreenMode last;
        private int frame;
        private int sceneFrames;
        private int previousTick;
        private PlayerInput held;
        private bool paused;
        private bool help;
        private bool navigatingHome;
        private bool resuming;
        private bool continued;
        private bool simultaneous;
        private bool waitingForRetry;
        private Journey failedRun;
        private bool checkedRetry;
        private bool complete;
        private int cleared;
        private int retries;
        private int totalFrames;

        public KeyboardTrial()
        {
            InputSystem.settings.updateMode = InputSettings.UpdateMode.ProcessEventsManually;
            keyboard = InputSystem.AddDevice<Keyboard>();
            Debug.Log("Bell keys | virtual Input System keyboard connected");
        }

        public void ChangeScene()
        {
            sceneFrames = 0;
            previousTick = -1;
            frame = 0;
            held = default;
            bot = new Rehearsal();
            paused = false;
            checkedRetry = false;
            waitingForRetry = false;
        }

        public void Step(BellGame game)
        {
            if (complete)
            {
                return;
            }
            totalFrames++;
            if (++sceneFrames > 50000)
            {
                Fail("frame limit");
                return;
            }
            if (game.Mode != last)
            {
                frame = 0;
                last = game.Mode;
                Debug.Log($"Bell keys | {last} tick {game.Run?.Tick} at {game.Run?.Hero.Position}");
            }
            frame++;
            var state = new KeyboardState();
            switch (game.Mode)
            {
                case ScreenMode.Title:
                    if (navigatingHome)
                    {
                        if (!game.HasSave || game.SavePoint != 1)
                        {
                            Fail("missing first checkpoint in title menu");
                            return;
                        }
                        navigatingHome = false;
                        resuming = true;
                    }
                    int target = resuming ? 0 : game.Options.Length - (help ? 3 : 2);
                    if (frame % 12 == 0)
                    {
                        state.Set(game.Selected == target ? Key.Enter : Key.DownArrow, true);
                    }
                    break;
                case ScreenMode.Help:
                    if (frame == 12)
                    {
                        help = true;
                        state.Set(Key.Escape, true);
                    }
                    break;
                case ScreenMode.Confirm:
                    if (frame % 12 == 0)
                    {
                        state.Set(game.Selected == 1 ? Key.Enter : Key.DownArrow, true);
                    }
                    break;
                case ScreenMode.Intro:
                    state.Set(Key.Enter, frame == 64);
                    break;
                case ScreenMode.Playing:
                    state = Play(game.Run);
                    break;
                case ScreenMode.Paused:
                    if (navigatingHome)
                    {
                        state.Set(Key.UpArrow, frame == 8);
                        state.Set(Key.Enter, frame == 16);
                    }
                    else
                    {
                        state.Set(Key.Escape, frame == 18);
                    }
                    break;
                case ScreenMode.Dying:
                    if (!waitingForRetry)
                    {
                        Fail("unexpected death");
                        return;
                    }
                    break;
                case ScreenMode.Crossing:
                    if (frame == 1)
                    {
                        cleared++;
                    }
                    break;
                case ScreenMode.Ending:
                    if (frame > 100)
                    {
                        if (cleared != 3 || retries != 3 || !simultaneous || !help || !continued || game.HasSave)
                        {
                            Fail("unvisited check");
                            return;
                        }
                        Debug.Log("Bell keys | PASS title, help, simultaneous jump + slash, pause, save, continue, 3 deaths and retries, 3 bosses and ending");
                        Debug.Log($"Bell keys | {totalFrames} frames at 60 Hz, including menus, three losses and checkpoint replays");
                        complete = true;
                        Application.Quit();
                    }
                    break;
            }
            InputSystem.QueueStateEvent(keyboard, state);
            InputSystem.Update();
            game.HandleKeyboard(keyboard, Journey.Dt);
        }

        private KeyboardState Play(Journey run)
        {
            if (resuming)
            {
                if (run.Map.Index != 0 || run.Checkpoint != 1 || run.Hero.Position.x != run.Map.Bells[1])
                {
                    Fail("continue returned to the wrong location");
                    return default;
                }
                Debug.Log("Bell keys | title menu restored first checkpoint");
                resuming = false;
                continued = true;
            }
            if (!continued && run.Map.Index == 0 && run.Checkpoint == 1)
            {
                navigatingHome = true;
                return new KeyboardState(Key.Escape);
            }
            if (waitingForRetry && run != failedRun)
            {
                if (run.Checkpoint != 2 || run.Hero.Life.Health != 100 || run.Hero.Life.Souls != 20
                    || run.Projectiles.Count != 0 || run.Hero.Position.x != run.Map.Bells[2])
                {
                    Fail("incorrect boss retry");
                    return default;
                }
                retries++;
                Debug.Log($"Bell keys | restored stage {run.Map.Index + 1} HP {run.Hero.Life.Health} SP {run.Hero.Life.Souls}");
                failedRun = null;
                checkedRetry = true;
                waitingForRetry = false;
                previousTick = -1;
                bot = new Rehearsal();
            }
            if (!paused && run.Tick > 90)
            {
                paused = true;
                return new KeyboardState(Key.Escape);
            }
            if (!checkedRetry && run.InArena)
            {
                waitingForRetry = true;
                failedRun = run;
                return default;
            }
            if (!simultaneous && run.Tick == 0)
            {
                return new KeyboardState(Key.Space, Key.J);
            }
            if (!simultaneous && run.Hero.Swing > 0 && run.Hero.Ground == null)
            {
                simultaneous = true;
            }
            if (run.Tick != previousTick)
            {
                previousTick = run.Tick;
                held = bot.Read(run);
            }
            var state = new KeyboardState();
            state.Set(Key.D, held.Move > 0);
            state.Set(Key.LeftArrow, held.Move < 0);
            state.Set(Key.S, held.Down);
            state.Set(Key.J, held.Attack);
            state.Set(Key.Space, held.Jump);
            state.Set(Key.LeftShift, held.Dash);
            state.Set(Key.K, held.Heal);
            state.Set(Key.E, held.Interact);
            return state;
        }

        private void Fail(string reason)
        {
            Debug.LogError("Bell keys | FAIL " + reason);
            complete = true;
            Application.Quit(1);
        }
    }
}
#endif
