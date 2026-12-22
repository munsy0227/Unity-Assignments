#if UNITY_EDITOR || BELL_REHEARSAL
using System;
using System.Collections.Generic;
using System.IO;
using UnityEngine;

namespace FallenBell
{
    // Opt-in test player only. The release build contains neither the driver nor its command line.
    internal static class Playback
    {
        private static readonly HashSet<string> Shots = new();
        private static Rehearsal controls;
        private static string output;
        private static int speed;
        private static int renders;
        private static int deaths;
        private static bool menuChecked;
        private static bool paused;
        private static bool done;
        private static int lastTick;
        private static PlayerInput held;
        private static KeyboardTrial trial;

        internal static bool Attach(BellGame game)
        {
            string[] args = Environment.GetCommandLineArgs();
            int flag = Array.IndexOf(args, "-bell-rehearse");
            if (flag < 0 || flag + 1 >= args.Length)
            {
                return false;
            }
            output = Path.GetFullPath(args[flag + 1]);
            Directory.CreateDirectory(output);
            int speedFlag = Array.IndexOf(args, "-bell-speed");
            speed = speedFlag >= 0 && speedFlag + 1 < args.Length && int.TryParse(args[speedFlag + 1], out int value)
                ? Mathf.Clamp(value, 1, 32) : 10;
            Application.runInBackground = true;
            QualitySettings.vSyncCount = 0;
            Application.targetFrameRate = -1;
            controls = new Rehearsal();
            lastTick = -1;
            renders = 0;
            if (!Application.isEditor && Array.IndexOf(args, "-bell-keys") >= 0)
            {
                AudioListener.volume = 0;
                trial ??= new KeyboardTrial();
                trial.ChangeScene();
            }
            Debug.Log($"Bell | {game.gameObject.scene.name} {Screen.width}x{Screen.height} {SystemInfo.graphicsDeviceName}");
            return true;
        }

        private static bool Capture(string label)
        {
            if (!Shots.Add(label))
            {
                return false;
            }
            ScreenCapture.CaptureScreenshot(Path.Combine(output, label + ".png"));
            Debug.Log("Bell | screen " + label);
            return true;
        }

        internal static float Update(BellGame game)
        {
            renders++;
            if (done)
            {
                return Journey.Dt;
            }
            if (trial != null)
            {
                trial.Step(game);
                return Journey.Dt;
            }
            if (renders > 56000 || deaths > 4)
            {
                Debug.LogError("Bell | test could not reach the ending");
                Application.Quit(1);
                done = true;
                return Journey.Dt;
            }
            switch (game.Mode)
            {
                case ScreenMode.Title:
                    game.Advance(0.08f, default);
                    if (game.Elapsed >= 1.6f && !Capture("00-title"))
                    {
                        if (!menuChecked)
                        {
                            game.Choose(game.Options.Length - 2);
                        }
                        else
                        {
                            game.Choose(-1);
                        }
                        game.Accept();
                    }
                    break;
                case ScreenMode.Confirm:
                    game.Choose(1);
                    game.Accept();
                    break;
                case ScreenMode.Help:
                    if (!Capture("00-keys"))
                    {
                        menuChecked = true;
                        game.Cancel();
                    }
                    break;
                case ScreenMode.Paused:
                    if (!Capture("01-pause"))
                    {
                        game.Cancel();
                    }
                    break;
                case ScreenMode.Intro:
                    game.Advance(0.08f, default);
                    if (game.Elapsed > 1.6f && !Capture($"{game.Run.Map.Index + 1}-intro"))
                    {
                        game.Accept();
                    }
                    break;
                case ScreenMode.Playing:
                    return Play(game);
                case ScreenMode.Dying:
                    if (game.Elapsed == 0)
                    {
                        deaths++;
                        controls = new Rehearsal();
                        lastTick = -1;
                        Debug.Log($"Bell | fall at {game.Run.Hero.Position}, checkpoint {game.Run.Checkpoint}");
                    }
                    game.Advance(0.08f, default);
                    break;
                case ScreenMode.Crossing:
                    if (game.Elapsed == 0)
                    {
                        var run = game.Run;
                        Debug.Log($"Bell | cleared {run.Map.Index + 1} tick {run.Tick}, defeated {run.Defeated}/{run.Map.Enemies.Count}");
                    }
                    if (game.Elapsed > 0.44f)
                    {
                        Capture($"{game.Run.Map.Index + 1}-ring");
                    }
                    if (game.Elapsed > 3)
                    {
                        Capture("03-release");
                    }
                    game.Advance(0.08f, default);
                    break;
                case ScreenMode.Ending:
                    game.Advance(0.08f, default);
                    if (game.Elapsed > 4)
                    {
                        Capture("04-ending");
                    }
                    if (game.Elapsed > 6)
                    {
                        Debug.Log($"Bell | PASS reached ending, {deaths} deaths, {Shots.Count} captures");
                        done = true;
                        Application.Quit(0);
                    }
                    break;
            }
            return 0.08f;
        }

        private static float Play(BellGame game)
        {
            var run = game.Run;
            var hero = run.Hero;
            int stage = run.Map.Index + 1;
            for (int i = 1; i <= speed; i++)
            {
                if (run.Tick != lastTick)
                {
                    lastTick = run.Tick;
                    held = controls.Read(run);
                }
                game.Advance(Journey.Dt, held);
                float dt = Journey.Dt * i;
                if (game.Mode != ScreenMode.Playing)
                {
                    return dt;
                }
                if (!paused && run.Tick > 106)
                {
                    paused = true;
                    game.Cancel();
                    return dt;
                }
                if (run.Tick == 43 && Capture($"{stage}-start"))
                {
                    return dt;
                }
                if (!run.InArena)
                {
                    if (hero.Position.x > run.Map.InnerGate + 46 && Capture($"{stage}-inner"))
                    {
                        return dt;
                    }
                    if (hero.Swing == 14 && Capture($"{stage}-slash-{run.Checkpoint}"))
                    {
                        return dt;
                    }
                    if (hero.Swing == 7 && hero.SecondHit && Capture($"{stage}-combo-{run.Checkpoint}"))
                    {
                        return dt;
                    }
                    if (hero.Ground == null && hero.Position.y > 1.7f && run.Tick > 400
                        && Capture($"{stage}-jump-{run.Checkpoint}"))
                    {
                        return dt;
                    }
                    if (run.Checkpoint > 0 && Mathf.Abs(hero.Position.x - run.Map.Bells[run.Checkpoint]) < 0.24f
                        && Capture($"{stage}-bell-{run.Checkpoint}"))
                    {
                        return dt;
                    }
                    if (run.AtExit && Capture($"{stage}-exit"))
                    {
                        return dt;
                    }
                }
                else
                {
                    var foe = run.Map.Boss;
                    if (foe.Action == Intent.Prepare && foe.Progress > 0.69f && Capture($"{stage}-warning"))
                    {
                        return dt;
                    }
                    if (hero.Swing == 14 && Capture($"{stage}-duel-{(foe.Enraged ? 2 : 1)}"))
                    {
                        return dt;
                    }
                    if (foe.Action == Intent.Strike && foe.Age >= 8 && Capture($"{stage}-clash"))
                    {
                        return dt;
                    }
                    if (run.Projectiles.Count > 0 && Capture($"{stage}-wave"))
                    {
                        return dt;
                    }
                }
            }
            return Journey.Dt * speed;
        }
    }
}
#endif
