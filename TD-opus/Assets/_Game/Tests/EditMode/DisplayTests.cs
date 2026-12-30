using NUnit.Framework;
using TD.Presentation;
using UnityEngine;

namespace TD.Tests.EditMode
{
    public sealed class DisplayTests
    {
        [TestCase(0, 2560, 1440)]
        [TestCase(720, 1280, 720)]
        [TestCase(1080, 1920, 1080)]
        [TestCase(1280, 2276, 1280)]
        [TestCase(1440, 2560, 1440)]
        [TestCase(-1, 2560, 1440)]
        public void Borderless(int preset, int width, int height) =>
            Assert.AreEqual(new Vector2Int(width, height), DisplaySettings.Size(new Vector2Int(2560, 1440), false, preset));

        [Test]
        public void SmallerMonitorFallsBackToDesktop() =>
            Assert.AreEqual(new Vector2Int(1920, 1080), DisplaySettings.Size(new Vector2Int(1920, 1080), false, 1440));

        [Test]
        public void WindowFitsWithRoomForBorders()
        {
            var desktop = new Vector2Int(1920, 1080);
            Assert.AreEqual(new Vector2Int(1280, 720), DisplaySettings.Size(desktop, true, 720));
            Assert.AreEqual(new Vector2Int(1728, 972), DisplaySettings.Size(desktop, true, 1080));
        }

        [TestCase(2560, 1440, 2276, 1280)]
        [TestCase(1920, 1080, 1728, 972)]
        public void FirstStart_IsAWindowThatFits(int w, int h, int width, int height) =>
            Assert.AreEqual(new Vector2Int(width, height), DisplaySettings.Size(new Vector2Int(w, h), DisplaySettings.DefaultWindowed, DisplaySettings.DefaultHeight));
    }
}
