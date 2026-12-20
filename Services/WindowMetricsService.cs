using System;
using Microsoft.Win32;

namespace WinFontControl.Services
{
    public class WindowMetrics
    {
        public int CaptionHeight { get; set; } = 23;
        public int IconSize { get; set; } = 32;
        public int IconSpacingX { get; set; } = 75;
        public int IconSpacingY { get; set; } = 75;
        public int BorderWidth { get; set; } = 1;
        public int ScrollbarWidth { get; set; } = 17;
    }

    public static class WindowMetricsService
    {
        public static WindowMetrics GetCurrent()
        {
            var m = new WindowMetrics();
            try
            {
                using var key = Registry.CurrentUser.OpenSubKey(@"Control Panel\Desktop\WindowMetrics");
                if (key == null) return m;
                m.CaptionHeight = Parse(key.GetValue("CaptionHeight")?.ToString(), 23, true);
                m.IconSize = Parse(key.GetValue("Shell Icon Size")?.ToString(), 32, false);
                m.IconSpacingX = Parse(key.GetValue("IconSpacing")?.ToString(), 75, false);
                m.IconSpacingY = Parse(key.GetValue("IconVerticalSpacing")?.ToString(), 75, false);
                m.BorderWidth = Parse(key.GetValue("BorderWidth")?.ToString(), 1, false);
                m.ScrollbarWidth = Parse(key.GetValue("ScrollWidth")?.ToString(), 17, false);
            }
            catch { }
            return m;
        }

        private static int Parse(string? v, int fallback, bool isNegative)
        {
            if (string.IsNullOrEmpty(v)) return fallback;
            if (!int.TryParse(v, out int n)) return fallback;
            if (isNegative) return Math.Abs(n) / 15;
            return n;
        }

        public static bool IsSupported(string key)
        {
            return key switch
            {
                "CaptionHeight" => true,
                "IconSize" => true,
                "BorderWidth" => true,
                "ScrollbarWidth" => true,
                _ => false
            };
        }

        public static string GetInfo()
        {
            var m = GetCurrent();
            return $"شريط العنوان: {m.CaptionHeight}px - الأيقونات: {m.IconSize}px - الحدود: {m.BorderWidth}px - شريط التمرير: {m.ScrollbarWidth}px";
        }
    }
}
