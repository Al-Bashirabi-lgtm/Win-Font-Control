using System.Collections.Generic;
using System.Linq;
using System.Windows.Media;

namespace WinFontControl.Services
{
    public class FontInfo
    {
        public string Name { get; set; } = "";
        public string Family { get; set; } = "";
        public bool SupportsArabic { get; set; }
        public bool IsFavorite { get; set; }
    }

    public static class FontService
    {
        public static List<FontInfo> GetInstalledFonts()
        {
            var list = new List<FontInfo>();
            foreach (var family in Fonts.SystemFontFamilies.OrderBy(f => f.Source))
            {
                string name = family.Source;
                list.Add(new FontInfo
                {
                    Name = name,
                    Family = name,
                    SupportsArabic = CheckArabicSupport(name),
                    IsFavorite = false
                });
            }
            return list;
        }

        private static bool CheckArabicSupport(string fontName)
        {
            // فحص بسيط: الخطوط المشهورة الداعمة للعربية
            string[] arabicFonts = { "Segoe UI", "Tahoma", "Arial", "Cairo", "Amiri", "Almarai", "Tajawal", "IBM Plex Sans Arabic", "Noto" };
            foreach (var f in arabicFonts)
            {
                if (fontName.Contains(f)) return true;
            }
            return false;
        }

        public static List<FontInfo> SearchFonts(string query)
        {
            if (string.IsNullOrWhiteSpace(query)) return GetInstalledFonts();
            query = query.Trim().ToLower();
            return GetInstalledFonts().Where(f => f.Name.ToLower().Contains(query)).ToList();
        }
    }
}
