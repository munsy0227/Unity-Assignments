using System;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

namespace FallenBell
{
    public enum ScreenMode
    {
        Title,
        Intro,
        Playing,
        Paused,
        Help,
        Confirm,
        Dying,
        Crossing,
        Ending
    }

    [DisallowMultipleComponent]
    public sealed class BellGame : MonoBehaviour
    {
        private string Record => Rehearsing ? "FallenBell.TrialCheckpoint" : "FallenBell.Checkpoint";
        private const string Volume = "FallenBell.Volume";
        private static readonly string[] Theme = { "forest", "tide", "crown" };
        private static readonly string[] Home = { "새로운 여정", "조작법", "게임 종료" };
        private static readonly string[] Resume = { "이어하기", "새로운 여정", "조작법", "게임 종료" };
        private static readonly string[] Pause = { "계속하기", "마지막 종에서 재시작", "조작법", "첫 화면으로" };
        private static readonly string[] Confirm = { "돌아가기", "새로 시작" };
        private static int requestedCheckpoint;
        private static bool continuing;

        internal ScreenMode Mode { get; private set; }
        internal Journey Run { get; private set; }
        internal int Selected { get; private set; }
        internal float Elapsed { get; private set; }
        internal float CrossingDuration => Run.Map.Index == 2 ? 5.2f : 2.05f;
        internal float FadeIn { get; private set; }
        internal int VolumeLevel { get; private set; }
        internal bool HasSave => PlayerPrefs.HasKey(Record);
        internal int SavePoint => Mathf.Clamp(PlayerPrefs.GetInt(Record), 0, 8);
        internal string[] Options => Mode == ScreenMode.Paused ? Pause : Mode == ScreenMode.Confirm ? Confirm : HasSave ? Resume : Home;

        private BellAudio sound;
        private BookUi ui;
        private Ink ink;
        private Kingdom kingdom;
        private CombatView combat;
        private Camera lens;
        private Vector2 focus;
        private Vector2 smoothing;
        private float shake;
        private float freeze;
        private float accumulator;
        private float skyTime;
        private float viewHeight;
        private float viewWidth;
        private Sprite title;
        private Sprite dawn;
        private ScreenMode back;
        private int returnSelection;
        private PlayerInput pending;
        private bool loading;
        private bool quietWindow;
        internal bool Rehearsing { get; private set; }

        private void Awake()
        {
            Application.targetFrameRate = 120;
            lens = Camera.main;
            lens.orthographic = true;
            lens.clearFlags = CameraClearFlags.SolidColor;
            lens.backgroundColor = new Color(0.025f, 0.04f, 0.07f);
            sound = gameObject.AddComponent<BellAudio>();
            ink = new Ink(transform);
            ui = new BookUi();
            VolumeLevel = Mathf.Clamp(PlayerPrefs.GetInt(Volume, 8), 0, 10);
            AudioListener.volume = VolumeLevel / 10f;
#if UNITY_EDITOR || BELL_REHEARSAL
            Rehearsing = Playback.Attach(this);
#endif
            int index = Array.IndexOf(Course.Scenes, gameObject.scene.name);
            if (index == -1)
            {
                title = ink.Plate("Vespers");
                sound.Music("title");
                Switch(ScreenMode.Title);
            }
            else
            {
                combat = new CombatView(ink);
                kingdom = new Kingdom(ink, index);
                StartChapter(new Journey(index, requestedCheckpoint), !continuing);
            }
            requestedCheckpoint = 0;
            continuing = false;
        }

        private void StartChapter(Journey chapter, bool showIntro)
        {
            if (Run != null)
            {
                Run.OnSignal -= React;
            }
            Run = chapter;
            Run.OnSignal += React;
            combat.Reset();
            focus = new Vector2(Run.Hero.Position.x + 2.1f, 2.06f);
            smoothing = Vector2.zero;
            shake = freeze = 0;
            FadeIn = 0.68f;
            Switch(showIntro ? ScreenMode.Intro : ScreenMode.Playing);
            sound.Music(Theme[Run.Map.Index]);
            Save();
        }

        private void Save()
        {
            PlayerPrefs.SetInt(Record, Run.Map.Index * 3 + Run.Checkpoint);
            PlayerPrefs.Save();
        }

        private void Update()
        {
            if (loading)
            {
                return;
            }
            float dt = Mathf.Min(Time.unscaledDeltaTime, 0.09f);
#if UNITY_EDITOR || BELL_REHEARSAL
            if (Rehearsing)
            {
                dt = Playback.Update(this);
                Paint(dt);
                return;
            }
#endif
            HandleKeyboard(quietWindow ? null : Keyboard.current, dt);
            Paint(dt);
        }

        internal void HandleKeyboard(Keyboard k, float dt)
        {
            var previous = Mode;
            if (k != null)
            {
                ReadKeys(k);
            }
            if (previous != ScreenMode.Playing && Mode == ScreenMode.Playing)
            {
                return;
            }
            Advance(dt, pending);
            pending = new PlayerInput { Move = pending.Move, Attack = pending.Attack, Down = pending.Down };
        }

        private void ReadKeys(Keyboard k)
        {
            if (k.f11Key.wasPressedThisFrame)
            {
                Screen.fullScreen = !Screen.fullScreen;
            }
            if (k.escapeKey.wasPressedThisFrame)
            {
                Cancel();
                return;
            }
            if (Mode != ScreenMode.Playing)
            {
                if (k.upArrowKey.wasPressedThisFrame || k.wKey.wasPressedThisFrame)
                {
                    Choose(-1);
                }
                if (k.downArrowKey.wasPressedThisFrame || k.sKey.wasPressedThisFrame)
                {
                    Choose(1);
                }
                if (k.leftArrowKey.wasPressedThisFrame || k.rightArrowKey.wasPressedThisFrame)
                {
                    ChangeVolume(k.leftArrowKey.wasPressedThisFrame ? -1 : 1);
                }
                if (k.enterKey.wasPressedThisFrame || k.numpadEnterKey.wasPressedThisFrame || k.spaceKey.wasPressedThisFrame)
                {
                    Accept();
                }
                return;
            }
            pending.Move = (k.dKey.isPressed || k.rightArrowKey.isPressed ? 1 : 0)
                - (k.aKey.isPressed || k.leftArrowKey.isPressed ? 1 : 0);
            pending.Down = k.sKey.isPressed || k.downArrowKey.isPressed;
            pending.Jump = k.spaceKey.wasPressedThisFrame;
            pending.Attack = k.jKey.isPressed || k.jKey.wasPressedThisFrame;
            pending.Dash = k.leftShiftKey.wasPressedThisFrame || k.rightShiftKey.wasPressedThisFrame;
            pending.Heal = k.kKey.wasPressedThisFrame;
            pending.Interact = k.eKey.wasPressedThisFrame;
        }

        private PlayerInput buffered;

        internal void Advance(float dt, PlayerInput input)
        {
            Elapsed += dt;
            FadeIn = Mathf.Max(0, FadeIn - dt);
            if (Mode is not (ScreenMode.Help or ScreenMode.Paused))
            {
                skyTime += dt;
            }
            if (Mode == ScreenMode.Dying && Elapsed >= 1.36f)
            {
                Restart();
                return;
            }
            else if (Mode == ScreenMode.Crossing && Elapsed >= CrossingDuration)
            {
                if (Run.Map.Index == 2)
                {
                    PlayerPrefs.DeleteKey(Record);
                    PlayerPrefs.Save();
                    dawn = ink.Plate("Daybreak");
                    Switch(ScreenMode.Ending);
                }
                else
                {
                    Load(Run.Map.Index + 1);
                }
            }
            if (Mode != ScreenMode.Playing || loading)
            {
                return;
            }

            buffered.Move = input.Move;
            buffered.Down = input.Down;
            buffered.Attack |= input.Attack;
            buffered.Dash |= input.Dash;
            buffered.Jump |= input.Jump;
            buffered.Heal |= input.Heal;
            buffered.Interact |= input.Interact;
            if (freeze > 0)
            {
                freeze -= dt;
                return;
            }
            accumulator += dt;
            while (accumulator >= Journey.Dt && Mode == ScreenMode.Playing)
            {
                accumulator -= Journey.Dt;
                Run.Step(buffered);
                buffered = new PlayerInput { Move = input.Move, Down = input.Down, Attack = input.Attack };
                if (Run.Hero.Life.Dead)
                {
                    sound.Play("death");
                    Switch(ScreenMode.Dying);
                }
                else if (Run.Finished)
                {
                    Switch(ScreenMode.Crossing);
                    sound.Music(Run.Map.Index == 2 ? "ending" : "");
                }
                if (freeze > 0)
                {
                    accumulator = 0;
                    break;
                }
            }
        }

        internal void Choose(int delta)
        {
            if (Mode is ScreenMode.Title or ScreenMode.Paused or ScreenMode.Confirm)
            {
                Selected = (Selected + delta + Options.Length) % Options.Length;
                sound.Play("move");
            }
        }

        private void ChangeVolume(int change)
        {
            if (Mode is ScreenMode.Title or ScreenMode.Paused)
            {
                VolumeLevel = Mathf.Clamp(VolumeLevel + change, 0, 10);
                AudioListener.volume = VolumeLevel / 10f;
                PlayerPrefs.SetInt(Volume, VolumeLevel);
                sound.Play("move");
            }
        }

        internal void Cancel()
        {
            if (Mode == ScreenMode.Playing)
            {
                Switch(ScreenMode.Paused);
            }
            else if (Mode == ScreenMode.Paused)
            {
                Switch(ScreenMode.Playing);
            }
            else if (Mode == ScreenMode.Help || Mode == ScreenMode.Confirm)
            {
                Switch(back);
                Selected = returnSelection;
            }
            else if (Mode == ScreenMode.Intro)
            {
                Switch(ScreenMode.Playing);
            }
            else if (Mode == ScreenMode.Ending)
            {
                Load(-1);
            }
        }

        internal void Accept()
        {
            if (loading)
            {
                return;
            }
            sound.Play("select");
            switch (Mode)
            {
                case ScreenMode.Title:
                    if (HasSave && Selected == 0)
                    {
                        Load(SavePoint / 3, SavePoint % 3, true);
                    }
                    else if (Selected == Options.Length - 3)
                    {
                        if (HasSave)
                        {
                            Overlay(ScreenMode.Confirm);
                        }
                        else
                        {
                            Load(0);
                        }
                    }
                    else if (Selected == Options.Length - 2)
                    {
                        Overlay(ScreenMode.Help);
                    }
                    else
                    {
#if UNITY_EDITOR
                        UnityEditor.EditorApplication.isPlaying = false;
#else
                        Application.Quit();
#endif
                    }
                    break;
                case ScreenMode.Confirm:
                    if (Selected == 1)
                    {
                        Load(0);
                    }
                    else
                    {
                        Cancel();
                    }
                    break;
                case ScreenMode.Help:
                    Cancel();
                    break;
                case ScreenMode.Intro:
                    FadeIn = 0.28f;
                    Switch(ScreenMode.Playing);
                    break;
                case ScreenMode.Paused:
                    if (Selected == 0)
                    {
                        Cancel();
                    }
                    else if (Selected == 1)
                    {
                        Restart();
                    }
                    else if (Selected == 2)
                    {
                        Overlay(ScreenMode.Help);
                    }
                    else
                    {
                        Load(-1);
                    }
                    break;
                case ScreenMode.Ending:
                    if (Elapsed > 1.5f)
                    {
                        Load(-1);
                    }
                    break;
            }
        }

        private void Restart()
        {
            StartChapter(Run.Retry(), false);
        }

        private void Overlay(ScreenMode mode)
        {
            back = Mode;
            returnSelection = Selected;
            Switch(mode);
        }

        private void Load(int scene, int checkpoint = 0, bool resume = false)
        {
            loading = true;
            continuing = resume;
            requestedCheckpoint = checkpoint;
            SceneManager.LoadSceneAsync(scene < 0 ? "Vespers" : Course.Scenes[scene]);
        }

        private void Switch(ScreenMode mode)
        {
            Mode = mode;
            Selected = 0;
            Elapsed = accumulator = 0;
            pending = buffered = default;
        }

        private void React(string cue, Vector2 at, int direction)
        {
            combat.React(cue, at, Run.Tick, direction);
            switch (cue)
            {
                case "hurt":
                case "slam":
                    shake = 0.13f;
                    freeze = cue == "hurt" ? 0.065f : 0.032f;
                    break;
                case "hit":
                    freeze = 0.034f;
                    shake = Mathf.Max(shake, 0.042f);
                    break;
                case "bossdeath":
                    shake = 0.22f;
                    freeze = 0.1f;
                    sound.Music(Theme[Run.Map.Index]);
                    break;
                case "arena":
                    sound.Music("boss");
                    return;
                case "bell":
                    Save();
                    break;
                case "return":
                    focus = at + Vector2.up * 2.12f;
                    smoothing = Vector2.zero;
                    return;
            }
            string effect = cue switch
            {
                "cut" => "swing2",
                "seal" => "bell",
                "crumble" => "rock",
                "block" => "hit",
                _ => cue
            };
            sound.Play(effect, cue is "step" or "crumble" ? 0.58f : 1);
        }

        private void Paint(float dt)
        {
            float aspect = Mathf.Max(0.5f, lens.aspect);
            viewHeight = Mathf.Max(5, 8.8f / aspect);
            viewWidth = viewHeight * aspect;
            lens.orthographicSize = viewHeight;
            if (Run == null || Mode == ScreenMode.Ending)
            {
                focus = Vector2.zero;
                float size = Mathf.Max(viewHeight * 2, viewWidth * 1.13f);
                ink.Stamp(Run == null ? title : dawn, focus, size, -100, Color.white);
                for (int i = 0; i < 31; i++)
                {
                    float t = Mathf.Repeat(i * 0.359f + skyTime * 0.043f, 1);
                    Vector2 p = new(Mathf.Sin(i * 9.71f) * viewWidth + Mathf.Sin(t * 7 + i), -5 + t * 10);
                    ink.Glow(p, 0.16f, Ink.Gold, Mathf.Sin(t * 3.14f) * 0.52f);
                }
            }
            else
            {
                var hero = Run.Hero;
                Vector2 target = hero.Position;
                target.x += hero.Facing * 1.4f;
                float groundLevel = Run.Map.Boss.Dead ? Mathf.Min(Run.Map.BelfryHeight, target.y) : 0;
                target.y = 2.02f + groundLevel + Mathf.Max(0, target.y - groundLevel - 0.82f) * 0.62f;
                if (Run.InArena)
                {
                    target = new Vector2(Run.Map.Arena + Journey.ArenaWidth / 2, 2.11f);
                }
                float ringing = Mode == ScreenMode.Crossing ? Elapsed : 0;
                if (ringing > 0)
                {
                    target = new Vector2(Run.Map.Exit, Run.Map.BelfryHeight + 2.5f + ringing * 0.23f);
                }
                if (Mode is not (ScreenMode.Paused or ScreenMode.Help))
                {
                    focus = Vector2.SmoothDamp(focus, target, ref smoothing, 0.25f, 26, dt);
                    shake = Mathf.MoveTowards(shake, 0, dt * 0.74f);
                }
                kingdom.Paint(Run, focus, viewWidth, viewHeight, ringing);
                combat.Draw(Run, focus, viewWidth, Mode == ScreenMode.Dying ? Elapsed : 0, ringing);
            }
            lens.transform.position = new Vector3(focus.x + shake * Mathf.Sin(skyTime * 126),
                focus.y + shake * Mathf.Sin(skyTime * 95), -10);
            ink.EndFrame();
        }

        private void OnApplicationFocus(bool focused)
        {
            quietWindow = !focused;
            if (!focused && Mode == ScreenMode.Playing && !Rehearsing)
            {
                Switch(ScreenMode.Paused);
            }
        }

        private void OnGUI()
        {
            if (Event.current.type == EventType.Repaint && ui != null)
            {
                ui.Draw(this);
            }
        }

        private void OnDestroy()
        {
            if (Run != null)
            {
                Run.OnSignal -= React;
            }
            ink?.Dispose();
            ui?.Dispose();
        }
    }
}
