using System;
using System.Collections.Generic;
using System.IO;
using System.Text.Json;

namespace WinFontControl.Services
{
    public class FontProfile
    {
        public string Name { get; set; } = "";
        public string FontName { get; set; } = "Segoe UI";
        public double FontSize { get; set; } = 14;
        public bool IsBold { get; set; }
        public bool IsItalic { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.Now;
    }

    public static class ProfileService
    {
        private static string ProfilesFile
        {
            get
            {
                string folder = Path.Combine(
                    Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments),
                    "WinFontControl");
                if (!Directory.Exists(folder)) Directory.CreateDirectory(folder);
                return Path.Combine(folder, "Profiles.json");
            }
        }

        public static List<FontProfile> GetAll()
        {
            try
            {
                if (!File.Exists(ProfilesFile)) return GetDefaults();
                string json = File.ReadAllText(ProfilesFile);
                return JsonSerializer.Deserialize<List<FontProfile>>(json) ?? GetDefaults();
            }
            catch
            {
                return GetDefaults();
            }
        }

        public static List<FontProfile> GetDefaults()
        {
            return new List<FontProfile>
            {
                new() { Name = "الافتراضي", FontName = "Segoe UI", FontSize = 14 },
                new() { Name = "واضح وكبير", FontName = "Segoe UI", FontSize = 18, IsBold = true },
                new() { Name = "هادئ للقراءة", FontName = "Calibri", FontSize = 15 },
            };
        }

        public static void Save(FontProfile profile)
        {
            try
            {
                var list = GetAll();
                list.RemoveAll(p => p.Name == profile.Name);
                list.Add(profile);
                string json = JsonSerializer.Serialize(list, new JsonSerializerOptions { WriteIndented = true });
                File.WriteAllText(ProfilesFile, json);
            }
            catch { }
        }

        public static void Delete(string name)
        {
            try
            {
                var list = GetAll();
                list.RemoveAll(p => p.Name == name);
                string json = JsonSerializer.Serialize(list, new JsonSerializerOptions { WriteIndented = true });
                File.WriteAllText(ProfilesFile, json);
            }
            catch { }
        }
    }
}
