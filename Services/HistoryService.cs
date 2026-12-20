using System;
using System.Collections.Generic;
using System.IO;
using System.Text.Json;

namespace WinFontControl.Services
{
    public class HistoryEntry
    {
        public DateTime Date { get; set; }
        public string Action { get; set; } = "";
        public string Details { get; set; } = "";
        public bool Success { get; set; }
    }

    public static class HistoryService
    {
        private static string HistoryFile
        {
            get
            {
                string folder = Path.Combine(
                    Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments),
                    "WinFontControl");
                if (!Directory.Exists(folder)) Directory.CreateDirectory(folder);
                return Path.Combine(folder, "History.json");
            }
        }

        public static void Add(string action, string details, bool success = true)
        {
            try
            {
                var list = GetAll();
                list.Add(new HistoryEntry
                {
                    Date = DateTime.Now,
                    Action = action,
                    Details = details,
                    Success = success
                });
                string json = JsonSerializer.Serialize(list, new JsonSerializerOptions { WriteIndented = true });
                File.WriteAllText(HistoryFile, json);
            }
            catch { }
        }

        public static List<HistoryEntry> GetAll()
        {
            try
            {
                if (!File.Exists(HistoryFile)) return new List<HistoryEntry>();
                string json = File.ReadAllText(HistoryFile);
                return JsonSerializer.Deserialize<List<HistoryEntry>>(json) ?? new List<HistoryEntry>();
            }
            catch
            {
                return new List<HistoryEntry>();
            }
        }
    }
}
