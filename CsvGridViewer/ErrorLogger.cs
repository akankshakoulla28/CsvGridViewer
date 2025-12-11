using System;
using System.IO;

namespace CsvGridViewer
{
    public static class ErrorLogger
    {
        public static void Log(Exception ex)
        {
            try
            {
                var path = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.Desktop), "CsvGridViewer_ErrorLog.txt");
                File.AppendAllText(path, ex.ToString() + "\n\n");
            }
            catch { }
        }
    }
}
