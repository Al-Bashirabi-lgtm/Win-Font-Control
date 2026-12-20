using System.Windows;
using System.Windows.Media;

namespace WinFontControl.Services
{
    public enum AppTheme
    {
        Light,
        Dark
    }

    public static class ThemeService
    {
        public static AppTheme CurrentTheme { get; private set; } = AppTheme.Light;

        public static void ApplyTheme(AppTheme theme)
        {
            CurrentTheme = theme;
            var resources = Application.Current.Resources;

            if (theme == AppTheme.Dark)
            {
                resources["MainBackground"] = new SolidColorBrush(Color.FromRgb(0x0F, 0x17, 0x2A));
                resources["CardBackground"] = new SolidColorBrush(Color.FromRgb(0x1E, 0x29, 0x3B));
                resources["TextDark"] = new SolidColorBrush(Color.FromRgb(0xF1, 0xF5, 0xF9));
                resources["TextGray"] = new SolidColorBrush(Color.FromRgb(0x94, 0xA3, 0xB8));
                resources["LightBlue"] = new SolidColorBrush(Color.FromRgb(0x1E, 0x3A, 0x8A));
            }
            else
            {
                resources["MainBackground"] = new SolidColorBrush(Color.FromRgb(0xF2, 0xF6, 0xFF));
                resources["CardBackground"] = new SolidColorBrush(Color.FromRgb(0xFF, 0xFF, 0xFF));
                resources["TextDark"] = new SolidColorBrush(Color.FromRgb(0x1E, 0x29, 0x3B));
                resources["TextGray"] = new SolidColorBrush(Color.FromRgb(0x64, 0x74, 0x8B));
                resources["LightBlue"] = new SolidColorBrush(Color.FromRgb(0xE8, 0xF0, 0xFE));
            }
        }

        public static void ToggleTheme()
        {
            if (CurrentTheme == AppTheme.Light)
                ApplyTheme(AppTheme.Dark);
            else
                ApplyTheme(AppTheme.Light);
        }
    }
}
