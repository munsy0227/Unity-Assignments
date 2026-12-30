using System;
using System.Globalization;
using System.IO;

namespace RebornBoss
{
    public sealed class StageProgress
    {
        private readonly string path;

        public int UnlockedStage { get; private set; } = 1;
        public bool SavePending { get; private set; }

        public StageProgress(string path)
        {
            this.path = path;
            try
            {
                string text = File.ReadAllText(path);
                if (text.IndexOf('\0') < 0 &&
                    int.TryParse(text, NumberStyles.Integer, CultureInfo.InvariantCulture, out int stage) &&
                    stage >= 1 && stage <= 3)
                {
                    UnlockedStage = stage;
                }
            }
            catch (Exception ex) when (ex is IOException || ex is UnauthorizedAccessException)
            {
                // A missing or unreadable save starts at the forest without touching the file.
            }
        }

        public bool CompleteStage(int stage)
        {
            if (stage < 1 || stage > UnlockedStage)
            {
                return false;
            }
            if (stage == UnlockedStage && stage < 3)
            {
                UnlockedStage++;
                SavePending = true;
            }
            if (SavePending)
            {
                SavePending = !TrySave();
            }
            return !SavePending;
        }

        private bool TrySave()
        {
            string temporary = path + ".tmp-" + Guid.NewGuid().ToString("N");
            try
            {
                bool replace = File.Exists(path);
                // On Unix, renaming over a read-only file can still succeed.
                if (replace && (File.GetAttributes(path) & FileAttributes.ReadOnly) != 0)
                {
                    return false;
                }

                var output = new FileStream(temporary, FileMode.CreateNew, FileAccess.Write, FileShare.None);
                try
                {
                    using (output)
                    {
                        output.WriteByte((byte)('0' + UnlockedStage));
                        output.WriteByte((byte)'\n');
                        output.Flush(true);
                    }
                    if (replace)
                    {
                        File.Replace(temporary, path, null);
                    }
                    else
                    {
                        File.Move(temporary, path);
                    }
                    return true;
                }
                finally
                {
                    File.Delete(temporary);
                }
            }
            catch (Exception ex) when (ex is IOException || ex is UnauthorizedAccessException ||
                                       ex is NotSupportedException)
            {
                return false;
            }
        }
    }
}
