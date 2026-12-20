using System;
using System.IO;
using System.Text.Json;

namespace WinFontControl.Services
{
    public static class ExportService
    {
        public static bool ExportProfile(FontProfile profile, string filePath)
        {
            try
            {
                string json = JsonSerializer.Serialize(profile, new JsonSerializerOptions { WriteIndented = true });
                File.WriteAllText(filePath, json);
                HistoryService.Add("تصدير نمط", "تم تصدير النمط: " + profile.Name, true);
                return true;
            }
            catch
            {
                HistoryService.Add("تصدير نمط", "فشل تصدير النمط: " + profile.Name, false);
                return false;
            }
        }

        public static FontProfile? ImportProfile(string filePath)
        {
            try
            {
                if (!File.Exists(filePath)) return null;
                string json = File.ReadAllText(filePath);
                var profile = JsonSerializer.Deserialize<FontProfile>(json);
                if (profile != null)
                {
                    HistoryService.Add("استيراد نمط", "تم استيراد النمط: " + profile.Name, true);
                }
                return profile;
            }
            catch
            {
                HistoryService.Add("استيراد نمط", "فشل استيراد ملف", false);
                return null;
            }
        }
    }
}
