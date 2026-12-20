using System.Collections.Generic;

namespace WinFontControl.Services
{
    public enum AppLanguage
    {
        Arabic,
        English
    }

    public static class LocalizationService
    {
        public static AppLanguage CurrentLanguage { get; private set; } = AppLanguage.Arabic;

        private static readonly Dictionary<string, string> Arabic = new()
        {
            ["Dashboard"] = "الرئيسية",
            ["Fonts"] = "إدارة الخطوط",
            ["Appearance"] = "تخصيص الواجهة",
            ["LivePreview"] = "المعاينة المباشرة",
            ["Backup"] = "النسخ الاحتياطي",
            ["Settings"] = "الإعدادات",
            ["Apply"] = "تطبيق التغييرات",
            ["Cancel"] = "إلغاء",
            ["Undo"] = "تراجع",
            ["Restore"] = "استعادة الأصل",
            ["Preview"] = "معاينة",
            ["BeforeAfter"] = "قبل / بعد"
        };

        private static readonly Dictionary<string, string> English = new()
        {
            ["Dashboard"] = "Dashboard",
            ["Fonts"] = "Fonts",
            ["Appearance"] = "Appearance",
            ["LivePreview"] = "Live Preview",
            ["Backup"] = "Backup",
            ["Settings"] = "Settings",
            ["Apply"] = "Apply Changes",
            ["Cancel"] = "Cancel",
            ["Undo"] = "Undo",
            ["Restore"] = "Restore Original",
            ["Preview"] = "Preview",
            ["BeforeAfter"] = "Before / After"
        };

        public static void SetLanguage(AppLanguage lang)
        {
            CurrentLanguage = lang;
        }

        public static void ToggleLanguage()
        {
            CurrentLanguage = CurrentLanguage == AppLanguage.Arabic ? AppLanguage.English : AppLanguage.Arabic;
        }

        public static string Get(string key)
        {
            var dict = CurrentLanguage == AppLanguage.Arabic ? Arabic : English;
            if (dict.TryGetValue(key, out var value)) return value;
            return key;
        }
    }
}
