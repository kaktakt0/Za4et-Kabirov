using System;
using System.IO;

namespace NotesApp
{
    public static class Logger
    {
        private static readonly string LogPath = "log.txt";

        public static void Log(string message)
        {
            try
            {
                string line = $"[{DateTime.Now:yyyy-MM-dd HH:mm:ss}] {message}";
                File.AppendAllText(LogPath, line + Environment.NewLine);
            }
            catch
            {
                // ну и ладно, логирование не критично
            }
        }
    }
}
