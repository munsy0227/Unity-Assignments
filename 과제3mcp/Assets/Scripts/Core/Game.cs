using System.IO;
using UnityEngine;
using UnityEngine.InputSystem;

namespace RebornBoss
{
    internal enum Page
    {
        Title, Controls, Lobby, Play, Result
    }

    public sealed class Game : MonoBehaviour
    {
        [SerializeField] private RectTransform viewport;
        [SerializeField] private GameMedia media;

        private StageProgress progress;
        private GameAudio audioPlayer;
        private GameView view;
        private bool committed;
        private int lastStage = 1;

        internal Page Current { get; private set; }
        internal Battle Fight { get; private set; }
        internal DisplaySettings Display { get; private set; }
        internal CheatConsole Console { get; } = new();
        internal int Selected { get; private set; }
        internal bool Alternate { get; private set; }
        internal bool LockedNotice { get; private set; }
        internal bool Paused { get; private set; }
        internal bool Settings { get; private set; }
        internal int SettingRow { get; private set; }
        internal int Unlocked => Console.UnlockAll ? 3 : progress.UnlockedStage;
        internal bool SaveFailed { get; private set; }
        internal float TitleTime { get; private set; }

        private void Awake()
        {
            Display = new DisplaySettings();
            progress = new StageProgress(Path.Combine(Application.persistentDataPath, "progress.txt"));
            audioPlayer = new GameAudio(gameObject, media.sounds);
            view = new GameView(viewport, media);
            ShowMenu(Page.Title);
        }

        private void Update()
        {
            var keys = new GameKeys(Keyboard.current, Alternate);
            float seconds = Mathf.Min(Time.unscaledDeltaTime, 0.05f);
            Display.Tick(Time.unscaledDeltaTime);
            if (keys.Press(Key.F11))
            {
                Display.ToggleFullscreen();
            }
            if (Settings)
            {
                UpdateSettings(keys);
                return;
            }
            if (Console.Handle(keys, Current == Page.Play ? Fight : null))
            {
                return;
            }

            switch (Current)
            {
                case Page.Title:
                case Page.Controls:
                    TitleTime = (TitleTime + seconds) % 20;
                    UpdateTitle(keys);
                    break;
                case Page.Lobby:
                    UpdateLobby(keys);
                    break;
                case Page.Play:
                    UpdatePlay(keys, seconds);
                    break;
                case Page.Result:
                    UpdateResult(keys);
                    break;
            }
        }

        private void LateUpdate()
        {
            view.Draw(this);
        }

        private void ShowMenu(Page page)
        {
            Current = page;
            Fight = null;
            Selected = page == Page.Lobby ? lastStage - 1 : 0;
            LockedNotice = Paused = false;
            TitleTime = 0;
            audioPlayer.PlayMusic(Sound.Menu);
        }

        private void StartStage(int stage)
        {
            lastStage = stage;
            Fight = new Battle(stage);
            Current = Page.Play;
            Paused = committed = SaveFailed = false;
            Selected = 0;
            audioPlayer.PlayStage(stage, false);
        }

        private void Move(int direction, int count)
        {
            if (direction != 0)
            {
                Selected = (Selected + direction + count) % count;
                LockedNotice = false;
                audioPlayer.Play(Sound.MenuMove);
            }
        }

        private void UpdateTitle(GameKeys keys)
        {
            if (Current == Page.Controls)
            {
                if (keys.Horizontal != 0)
                {
                    Alternate = !Alternate;
                    audioPlayer.Play(Sound.MenuMove);
                }
                else if (keys.Cancel || keys.Confirm)
                {
                    Current = Page.Title;
                }
                return;
            }
            Move(keys.Menu, 4);
            if (!keys.Confirm)
            {
                return;
            }
            audioPlayer.Play(Sound.MenuConfirm);
            switch (Selected)
            {
                case 0: ShowMenu(Page.Lobby); break;
                case 1: Current = Page.Controls; break;
                case 2: OpenSettings(); break;
                case 3:
#if UNITY_EDITOR
                    UnityEditor.EditorApplication.isPlaying = false;
#else
                    Application.Quit();
#endif
                    break;
            }
        }

        private void UpdateLobby(GameKeys keys)
        {
            Move(keys.Menu, 3);
            if (keys.Cancel)
            {
                ShowMenu(Page.Title);
            }
            else if (keys.Confirm)
            {
                LockedNotice = Selected >= Unlocked;
                if (!LockedNotice)
                {
                    audioPlayer.Play(Sound.MenuConfirm);
                    StartStage(Selected + 1);
                }
            }
        }

        private void CommitClear()
        {
            if (committed || !Fight.Cleared)
            {
                return;
            }
            committed = true;
            if (Fight.Stage <= progress.UnlockedStage)
            {
                SaveFailed = !progress.CompleteStage(Fight.Stage);
            }
            audioPlayer.Play(Sound.Clear);
        }

        private void UpdatePlay(GameKeys keys, float seconds)
        {
            CommitClear();
            if (keys.Press(Key.Escape))
            {
                Paused = !Paused;
                Selected = 0;
                Fight.ResetDialogueInput();
                return;
            }
            if (Paused)
            {
                UpdatePause(keys);
                return;
            }

            if (Fight.DialogueCount > 0)
            {
                if (Fight.AdvanceDialogue(seconds, keys.EnterHeld, keys.Enter, keys.Skip))
                {
                    audioPlayer.Play(Sound.MenuMove);
                }
                if (Fight.Phase == StagePhase.Boss)
                {
                    audioPlayer.PlayStage(Fight.Stage, true);
                }
            }
            else
            {
                Fight.Tick(seconds, keys.X, keys.Y, keys.Slow, keys.Shoot, keys.Bomb);
                audioPlayer.PlayEvents(Fight.Events);
                CommitClear();
                if (Fight.Stage == 3 && Fight.Phase == StagePhase.ClearDialogue)
                {
                    audioPlayer.PlayMusic(Sound.Ending);
                }
            }

            if (Fight.Phase == StagePhase.Finished)
            {
                Current = Page.Result;
                Selected = 0;
                if (!Fight.Cleared || Fight.Stage != 3)
                {
                    audioPlayer.PlayMusic(Sound.Menu);
                }
                if (!Fight.Cleared)
                {
                    audioPlayer.Play(Sound.Fail);
                }
            }
        }

        private void UpdatePause(GameKeys keys)
        {
            if (Alternate && keys.Press(Key.R))
            {
                StartStage(lastStage);
            }
            else if (Alternate && keys.Press(Key.Q))
            {
                ShowMenu(Page.Title);
            }
            else if (keys.Cancel)
            {
                Paused = false;
            }
            else
            {
                Move(keys.Menu, 5);
                if (keys.Confirm)
                {
                    audioPlayer.Play(Sound.MenuConfirm);
                    switch (Selected)
                    {
                        case 0: Paused = false; break;
                        case 1: StartStage(lastStage); break;
                        case 2: ShowMenu(Page.Lobby); break;
                        case 3: OpenSettings(); break;
                        case 4: ShowMenu(Page.Title); break;
                    }
                }
            }
        }

        private void UpdateResult(GameKeys keys)
        {
            Move(keys.Menu, Fight.Cleared ? 3 : 2);
            if (keys.Cancel)
            {
                ShowMenu(Page.Lobby);
            }
            else if (keys.Confirm)
            {
                audioPlayer.Play(Sound.MenuConfirm);
                if (Fight.Cleared && Selected == 0)
                {
                    if (lastStage == 3)
                    {
                        ShowMenu(Page.Title);
                    }
                    else
                    {
                        StartStage(lastStage + 1);
                    }
                }
                else if (Selected == (Fight.Cleared ? 1 : 0))
                {
                    StartStage(lastStage);
                }
                else
                {
                    ShowMenu(Page.Lobby);
                }
            }
        }

        private void OpenSettings()
        {
            Settings = true;
            SettingRow = 0;
        }

        private void UpdateSettings(GameKeys keys)
        {
            if (Display.Pending)
            {
                if (keys.Cancel)
                {
                    Display.Cancel();
                }
                else if (keys.Confirm || keys.Enter)
                {
                    Display.Confirm();
                    audioPlayer.Play(Sound.MenuConfirm);
                }
                return;
            }
            if (keys.Cancel)
            {
                Display.Cancel();
                Settings = false;
                return;
            }
            if (keys.Vertical != 0)
            {
                SettingRow = (SettingRow + keys.Vertical + 4) % 4;
                audioPlayer.Play(Sound.MenuMove);
            }
            bool choose = keys.Confirm || keys.Enter;
            if (SettingRow < 2 && (keys.Horizontal != 0 || choose))
            {
                if (SettingRow == 0)
                {
                    Display.CycleResolution(keys.Horizontal == 0 ? 1 : keys.Horizontal);
                }
                else
                {
                    Display.ToggleMode();
                }
                audioPlayer.Play(Sound.MenuMove);
            }
            else if (choose)
            {
                audioPlayer.Play(Sound.MenuConfirm);
                if (SettingRow == 2)
                {
                    Display.Apply();
                }
                else
                {
                    Display.Cancel();
                    Settings = false;
                }
            }
        }
    }
}
