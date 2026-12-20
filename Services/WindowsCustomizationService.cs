using System;
using Microsoft.Win32;

namespace WinFontControl.Services
{
    public enum SupportLevel
    {
        Supported,
        Partial,
        NotSupported
    }

    public class WindowsElement
    {
        public string Key { get; set; } = "";
        public string DisplayName { get; set; } = "";
        public SupportLevel Support { get; set; } = SupportLevel.Supported;
        public string SupportReason { get; set; } = "";
    }

    public static class WindowsCustomizationService
    {
        public static string GetWindowsVersion()
        {
            try
            {
                using var key = Registry.LocalMachine.OpenSubKey(@"SOFTWARE\Microsoft\Windows NT\CurrentVersion");
                if (key == null) return "Windows 10 / 11";
                string product = key.GetValue("ProductName")?.ToString() ?? "Windows";
                string build = key.GetValue("CurrentBuildNumber")?.ToString() ?? "";
                return product + " (Build " + build + ")";
            }
            catch
            {
                return "Windows 10 / 11";
            }
        }

        public static bool IsWindows11()
        {
            try
            {
                using var key = Registry.LocalMachine.OpenSubKey(@"SOFTWARE\Microsoft\Windows NT\CurrentVersion");
                if (key == null) return false;
                int build = 0;
                int.TryParse(key.GetValue("CurrentBuildNumber")?.ToString(), out build);
                return build >= 22000;
            }
            catch { return false; }
        }

        public static WindowsElement[] GetSupportedElements()
        {
            bool isWin11 = IsWindows11();
            return new WindowsElement[]
            {
                new() { Key = "Menu", DisplayName = "القوائم", Support = SupportLevel.Supported, SupportReason = "مدعوم عبر NONCLIENTMETRICS" },
                new() { Key = "Caption", DisplayName = "شريط العنوان النشط", Support = SupportLevel.Supported, SupportReason = "مدعوم عبر NONCLIENTMETRICS" },
                new() { Key = "MessageBox", DisplayName = "مربعات الرسائل", Support = SupportLevel.Supported, SupportReason = "مدعوم عبر NONCLIENTMETRICS" },
                new() { Key = "ToolTip", DisplayName = "التلميحات", Support = SupportLevel.Supported, SupportReason = "مدعوم عبر NONCLIENTMETRICS" },
                new() { Key = "Taskbar", DisplayName = "شريط المهام", Support = isWin11 ? SupportLevel.Partial : SupportLevel.Partial, SupportReason = "مدعوم جزئياً - يعتمد على إصدار Windows" },
                new() { Key = "Fluent", DisplayName = "واجهة Fluent الحديثة", Support = SupportLevel.NotSupported, SupportReason = "Windows لا يسمح بتغيير خط واجهة Fluent الحديثة" },
            };
        }

        public static bool IsSafeToApply(string key)
        {
            foreach (var el in GetSupportedElements())
            {
                if (el.Key == key) return el.Support != SupportLevel.NotSupported;
            }
            return false;
        }
    }
}
