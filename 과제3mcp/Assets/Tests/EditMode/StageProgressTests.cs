using System;
using System.IO;
using NUnit.Framework;

namespace RebornBoss
{
    public sealed class StageProgressTests
    {
        private string directory;
        private string path;

        [SetUp]
        public void CreateSandbox()
        {
            directory = Path.Combine(Path.GetTempPath(), "RebornBoss-" + Guid.NewGuid().ToString("N"));
            Directory.CreateDirectory(directory);
            path = Path.Combine(directory, "진행.txt");
        }

        [TearDown]
        public void RemoveSandbox()
        {
            Directory.Delete(directory, true);
        }

        [TestCase("")]
        [TestCase("0")]
        [TestCase("4")]
        [TestCase("-1")]
        [TestCase("two")]
        [TestCase("2extra")]
        [TestCase("2 3")]
        [TestCase("2\0", TestName = "NullTerminatedStageIsIgnored")]
        [TestCase("999999999999999999999")]
        public void CorruptSaveIsIgnoredAndLeftUntouched(string contents)
        {
            File.WriteAllText(path, contents);
            var progress = new StageProgress(path);
            Assert.AreEqual(1, progress.UnlockedStage);
            Assert.IsFalse(progress.SavePending);
            Assert.AreEqual(contents, File.ReadAllText(path));
        }

        [Test]
        public void NewRunCreatesThenReplacesACompatibleSave()
        {
            var progress = new StageProgress(path);
            Assert.AreEqual(1, progress.UnlockedStage);
            Assert.IsFalse(File.Exists(path));
            for (int stage = 1; stage <= 2; stage++)
            {
                Assert.IsTrue(progress.CompleteStage(stage));
                Assert.AreEqual((stage + 1) + "\n", File.ReadAllText(path));
                Assert.AreEqual(stage + 1, new StageProgress(path).UnlockedStage);
            }
            CollectionAssert.AreEqual(new[] { path }, Directory.GetFiles(directory));
        }

        [Test]
        public void EveryTransitionIsMonotonicAndRejectsLockedStages()
        {
            foreach (int unlocked in new[] { 1, 2, 3 })
            {
                foreach (int stage in new[] { int.MinValue, -1, 0, 1, 2, 3, 4, int.MaxValue })
                {
                    string original = $" {unlocked} \r\n";
                    File.WriteAllText(path, original);
                    var progress = new StageProgress(path);
                    Assert.AreEqual(unlocked, progress.UnlockedStage);
                    Assert.AreEqual(stage >= 1 && stage <= unlocked, progress.CompleteStage(stage));
                    Assert.That(progress.UnlockedStage, Is.InRange(unlocked, Math.Min(unlocked + 1, 3)));
                    Assert.AreEqual(progress.UnlockedStage, new StageProgress(path).UnlockedStage);
                    if (stage != unlocked || unlocked == 3)
                    {
                        Assert.AreEqual(original, File.ReadAllText(path));
                    }
                    else
                    {
                        Assert.AreEqual(unlocked + 1, progress.UnlockedStage);
                    }
                }
            }
        }

        [Test]
        public void ReadOnlySaveSurvivesAndSessionUnlockCanBeRetried()
        {
            File.WriteAllText(path, "1\n");
            var progress = new StageProgress(path);
            File.SetAttributes(path, FileAttributes.ReadOnly);
            try
            {
                Assert.IsFalse(progress.CompleteStage(1));
                Assert.IsTrue(progress.SavePending);
                Assert.AreEqual(2, progress.UnlockedStage);
                Assert.AreEqual(1, new StageProgress(path).UnlockedStage);
            }
            finally
            {
                File.SetAttributes(path, FileAttributes.Normal);
            }
            Assert.IsTrue(progress.CompleteStage(1));
            Assert.IsFalse(progress.SavePending);
            Assert.AreEqual(2, new StageProgress(path).UnlockedStage);
        }

        [Test]
        public void FailedReplacementCleansUpAndResumesFromLatestSessionUnlock()
        {
            Directory.CreateDirectory(path);
            var progress = new StageProgress(path);
            Assert.IsFalse(progress.CompleteStage(1));
            Assert.IsFalse(progress.CompleteStage(2));
            Assert.AreEqual(3, progress.UnlockedStage);
            Assert.IsTrue(progress.SavePending);
            Assert.IsEmpty(Directory.GetFiles(directory));
            Directory.Delete(path);
            Assert.IsTrue(progress.CompleteStage(3));
            Assert.AreEqual(3, new StageProgress(path).UnlockedStage);
            Assert.IsFalse(progress.SavePending);
        }
    }
}
