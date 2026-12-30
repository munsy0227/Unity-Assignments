using System;
using System.Collections.Generic;
using UnityEngine;

namespace RebornBoss
{
    public sealed class DisplaySettings
    {
        private const string WidthKey = "RebornBoss.Display.Width";
        private const string HeightKey = "RebornBoss.Display.Height";
        private const string FullscreenKey = "RebornBoss.Display.Fullscreen";
        private static readonly Vector2Int[] Presets =
        {
            new(960, 600), new(1280, 720), new(1280, 800), new(1440, 900),
            new(1600, 900), new(1680, 1050), new(1920, 1080), new(1920, 1200),
            new(2560, 1440), new(2560, 1600), new(3840, 2160)
        };

        private int selected;
        private int confirmed;
        private bool confirmedFullscreen;
        private double remaining;

        public IReadOnlyList<Vector2Int> Resolutions { get; }
        public Vector2Int Resolution => Resolutions[selected];
        public bool Fullscreen { get; private set; }
        public bool Pending => remaining > 0;
        public bool Changed => selected != confirmed || Fullscreen != confirmedFullscreen;
        public int SecondsLeft => (int)Math.Ceiling(remaining);

        public DisplaySettings() : this(DesktopSize(), Application.isEditor ? Presets[0] :
            new Vector2Int(PlayerPrefs.GetInt(WidthKey, 960), PlayerPrefs.GetInt(HeightKey, 600)),
            !Application.isEditor && PlayerPrefs.GetInt(FullscreenKey) == 1)
        {
            SwitchScreen();
        }

        public DisplaySettings(Vector2Int desktop, Vector2Int savedSize, bool fullscreen)
        {
            if (desktop.x <= 0 || desktop.y <= 0)
            {
                desktop = Presets[0];
            }

            var sizes = new List<Vector2Int>();
            foreach (var size in Presets)
            {
                if (size.x <= desktop.x && size.y <= desktop.y && size != desktop)
                {
                    sizes.Add(size);
                }
            }
            sizes.Add(desktop);
            Resolutions = sizes;

            int index = sizes.IndexOf(savedSize);
            confirmed = selected = Math.Max(index, 0);
            confirmedFullscreen = Fullscreen = index >= 0 && fullscreen;
        }

        private static Vector2Int DesktopSize()
        {
            if (!Application.isEditor)
            {
                var display = Screen.mainWindowDisplayInfo;
                if (display.width > 0 && display.height > 0)
                {
                    return new Vector2Int(display.width, display.height);
                }
            }
            var desktop = Screen.currentResolution;
            return new Vector2Int(desktop.width, desktop.height);
        }

        public void CycleResolution(int direction)
        {
            if (!Pending)
            {
                selected = (selected + Math.Sign(direction) + Resolutions.Count) % Resolutions.Count;
            }
        }

        public void ToggleMode()
        {
            if (!Pending)
            {
                Fullscreen = !Fullscreen;
            }
        }

        public void Apply()
        {
            if (Pending || !Changed)
            {
                return;
            }
            SwitchScreen();
            remaining = 15;
        }

        public void Tick(float unscaledSeconds)
        {
            if (!Pending || unscaledSeconds <= 0)
            {
                return;
            }
            if (unscaledSeconds >= remaining)
            {
                Cancel();
                return;
            }
            remaining -= unscaledSeconds;
        }

        public void Confirm()
        {
            if (Pending)
            {
                Save();
            }
        }

        public void Cancel()
        {
            selected = confirmed;
            Fullscreen = confirmedFullscreen;
            if (Pending)
            {
                remaining = 0;
                SwitchScreen();
            }
        }

        public void ToggleFullscreen()
        {
            if (Pending)
            {
                return;
            }
            selected = confirmed;
            Fullscreen = !confirmedFullscreen;
            SwitchScreen();
            Save();
        }

        private void SwitchScreen()
        {
            if (!Application.isEditor)
            {
                // Unity applies the requested mode at frame end, so keep the requested size locally.
                Screen.SetResolution(Resolution.x, Resolution.y,
                    Fullscreen ? FullScreenMode.FullScreenWindow : FullScreenMode.Windowed);
            }
        }

        private void Save()
        {
            remaining = 0;
            confirmed = selected;
            confirmedFullscreen = Fullscreen;
            if (Application.isEditor)
            {
                return;
            }

            try
            {
                PlayerPrefs.SetInt(WidthKey, Resolution.x);
                PlayerPrefs.SetInt(HeightKey, Resolution.y);
                PlayerPrefs.SetInt(FullscreenKey, Fullscreen ? 1 : 0);
                PlayerPrefs.Save();
            }
            catch (PlayerPrefsException error)
            {
                Debug.LogWarning("화면 설정을 저장할 수 없습니다. " + error.Message);
            }
        }
    }
}
