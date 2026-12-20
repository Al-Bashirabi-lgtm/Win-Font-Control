using System;
using System.Collections.Generic;
using System.IO;
using System.Text.Json;

namespace WinFontControl.Services
{
    public class BackupItem
    {
        public DateTime Date { get; set; }
        public string Description { get; set; } = "";
        public Dictionary<string, string> Values { get; set; } = new();
    }

    public static class BackupService
    {
        private static string BackupFolder
        {
            get
            {
                string folder = Path.Combine(
                    Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments),
                    "WinFontControl", "Backups");
                if (!Directory.Exists(folder)) Directory.CreateDirectory(folder);
                return folder;
            }
        }

        public static string CreateBackup(string description, Dictionary<string, string> values)
        {
            var item = new BackupItem
            {
                Date = DateTime.Now,
                Description = description,
                Values = values
            };
            string fileName = "Backup_" + DateTime.Now.ToString("yyyyMMdd_HHmmss") + ".json";
            string fullPath = Path.Combine(BackupFolder, fileName);
            string json = JsonSerializer.Serialize(item, new JsonSerializerOptions { WriteIndented = true });
            File.WriteAllText(fullPath, json);
            return fullPath;
        }

        public static List<string> GetBackups()
        {
            if (!Directory.Exists(BackupFolder)) return new List<string>();
            return new List<string>(Directory.GetFiles(BackupFolder, "*.json"));
        }
    }
}
