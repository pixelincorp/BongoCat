using System;
using System.IO;
using System.Text;

namespace BongoCatMod
{
    public static class ModLogger
    {
        private static string _logPath;
        private static readonly object Sync = new object();
        private static readonly Encoding Utf8 = new UTF8Encoding(false);

        public static void Initialize()
        {
            try
            {
                string dir = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "AUTOCAT");
                Directory.CreateDirectory(dir);
                _logPath = Path.Combine(dir, "autocat.log");
                File.WriteAllBytes(_logPath, Utf8.GetBytes($"=== AUTOCAT started {DateTime.Now:yyyy-MM-dd HH:mm:ss} ===\r\n"));
            }
            catch
            {
                _logPath = null;
            }
        }

        public static void Info(string msg) => Write("INFO", msg);
        public static void Error(string msg) => Write("ERROR", msg);

        private static void Write(string level, string msg)
        {
            if (_logPath == null) return;
            try
            {
                byte[] bytes = Utf8.GetBytes($"[{DateTime.Now:HH:mm:ss}] [{level}] {msg}\r\n");
                lock (Sync)
                {
                    using (FileStream fs = new FileStream(_logPath, FileMode.Append, FileAccess.Write, FileShare.Read))
                    {
                        fs.Write(bytes, 0, bytes.Length);
                    }
                }
            }
            catch
            {
                // Never throw from logging.
            }
        }
    }
}
