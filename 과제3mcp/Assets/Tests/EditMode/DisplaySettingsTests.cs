using NUnit.Framework;
using UnityEngine;

namespace RebornBoss.Tests
{
    public sealed class DisplaySettingsTests
    {
        private static readonly Vector2Int Window = new(960, 600);
        private static readonly Vector2Int Desktop = new(1920, 1080);

        [TestCase(3840, 2160, 11)]
        [TestCase(3440, 1440, 10)]
        [TestCase(1920, 1080, 7)]
        [TestCase(1366, 768, 3)]
        [TestCase(800, 600, 1)]
        public void AvailableSizesFitMonitorAndWrap(int width, int height, int count)
        {
            var desktop = new Vector2Int(width, height);
            var settings = new DisplaySettings(desktop, Window, false);
            var first = settings.Resolution;
            Assert.AreEqual(count, settings.Resolutions.Count);
            CollectionAssert.AllItemsAreUnique(settings.Resolutions);
            foreach (var size in settings.Resolutions)
            {
                Assert.AreEqual(size, settings.Resolution);
                Assert.LessOrEqual(size.x, width);
                Assert.LessOrEqual(size.y, height);
                settings.CycleResolution(1);
            }
            Assert.AreEqual(first, settings.Resolution);
            settings.CycleResolution(-1);
            Assert.AreEqual(desktop, settings.Resolution);
        }

        [TestCase(3840, 2160)]
        [TestCase(-1, 0)]
        [TestCase(980, 610)]
        public void InvalidOrUnavailableSaveReturnsToDefaultWindow(int width, int height)
        {
            var settings = new DisplaySettings(Desktop, new Vector2Int(width, height), true);
            Assert.AreEqual(Window, settings.Resolution);
            Assert.IsFalse(settings.Fullscreen);
            Assert.IsFalse(settings.Changed);
        }

        [Test]
        public void PreviewLocksControlsAndRollsBackAfterFifteenSeconds()
        {
            var settings = new DisplaySettings(Desktop, Window, false);
            settings.CycleResolution(-1);
            settings.ToggleMode();
            settings.Apply();
            Assert.IsTrue(settings.Pending);
            Assert.AreEqual(15, settings.SecondsLeft);
            settings.Tick(14.75f);
            settings.CycleResolution(1);
            settings.ToggleMode();
            settings.ToggleFullscreen();
            settings.Apply();
            Assert.AreEqual(1, settings.SecondsLeft);
            Assert.AreEqual(Desktop, settings.Resolution);
            Assert.IsTrue(settings.Fullscreen);

            settings.Tick(0.25f);
            Assert.IsFalse(settings.Pending);
            Assert.IsFalse(settings.Changed);
            Assert.AreEqual(Window, settings.Resolution);
            Assert.IsFalse(settings.Fullscreen);
        }

        [Test]
        public void ConfirmedSelectionSurvivesCancelAndTimeout()
        {
            var settings = new DisplaySettings(Desktop, Window, false);
            settings.Apply();
            Assert.IsFalse(settings.Pending);
            settings.CycleResolution(1);
            settings.ToggleMode();
            settings.Apply();
            settings.Confirm();
            settings.Tick(20);
            settings.CycleResolution(1);
            settings.Cancel();
            settings.ToggleMode();
            settings.Apply();
            settings.Cancel();
            Assert.AreEqual(new Vector2Int(1280, 720), settings.Resolution);
            Assert.IsTrue(settings.Fullscreen);
            Assert.IsFalse(settings.Pending);
            Assert.IsFalse(settings.Changed);
        }

        [Test]
        public void ShortcutTogglesConfirmedModeWithoutApplyingDraftResolution()
        {
            var settings = new DisplaySettings(Desktop, Desktop, true);
            settings.CycleResolution(1);
            settings.ToggleFullscreen();
            Assert.AreEqual(Desktop, settings.Resolution);
            Assert.IsFalse(settings.Fullscreen);
            Assert.IsFalse(settings.Pending);
            settings.Cancel();
            Assert.IsFalse(settings.Fullscreen);
            settings.ToggleFullscreen();
            Assert.IsTrue(settings.Fullscreen);
            Assert.IsFalse(settings.Changed);
        }
    }
}
