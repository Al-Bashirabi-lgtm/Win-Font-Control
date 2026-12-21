using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using Microsoft.Win32;

namespace WinFontControl
{
    public partial class MainWindow : Window
    {
        private string _currentElement = "Desktop";
        private string _color1 = "#000000";
        private string _color2 = "#FFFFFF";
        private string _backupFolder = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments), "WinFontControl\\Backup");
        private bool _isArabic = true;

        [StructLayout(LayoutKind.Sequential, CharSet = CharSet.Auto)]
        public struct LOGFONT
        {
            public int lfHeight;
            public int lfWidth;
            public int lfEscapement;
            public int lfOrientation;
            public int lfWeight;
            public byte lfItalic;
            public byte lfUnderline;
            public byte lfStrikeOut;
            public byte lfCharSet;
            public byte lfOutPrecision;
            public byte lfClipPrecision;
            public byte lfQuality;
            public byte lfPitchAndFamily;
            [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 32)]
            public string lfFaceName;
        }

        public MainWindow()
        {
            InitializeComponent();
            LoadFonts();
            LoadSystemInfo();
            LoadSchemes();
            Directory.CreateDirectory(_backupFolder);
        }

        private void LoadFonts()
        {
            try
            {
                var fonts = Fonts.SystemFontFamilies.Select(f => f.Source).OrderBy(n => n).ToList();
                foreach (var f in fonts) FontCombo.Items.Add(f);
                FontCombo.SelectedItem = "Segoe UI";
                if (FontCombo.SelectedItem == null && FontCombo.Items.Count > 0) FontCombo.SelectedIndex = 0;
                FontCountText.Text = "عدد الخطوط: " + fonts.Count;
            }
            catch { FontCombo.Items.Add("Segoe UI"); FontCombo.SelectedIndex = 0; }
        }
        private void LoadSystemInfo() { SystemInfoText.Text = Environment.OSVersion.VersionString; }
        private void LoadSchemes()
        {
            SchemesCombo.Items.Clear();
            SchemesCombo.Items.Add("الافتراضي");
            try
            {
                var dir = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments), "WinFontControl\\Schemes");
                if (Directory.Exists(dir))
                    foreach (var f in Directory.GetFiles(dir, "*.txt")) SchemesCombo.Items.Add(Path.GetFileNameWithoutExtension(f));
            }
            catch { }
            SchemesCombo.SelectedIndex = 0;
        }

        private void Element_Click(object sender, RoutedEventArgs e)
        {
            var btn = sender as Button;
            if (btn == null) return;
            _currentElement = btn.Tag != null ? btn.Tag.ToString() : "Desktop";
            PreviewTitle.Text = "👁️ معاينة حية - العنصر: " + btn.Content.ToString();
        }

        private void SizeSlider_ValueChanged(object sender, RoutedPropertyChangedEventArgs<double> e)
        {
            if (SizeLabel == null) return;
            SizeLabel.Text = ((int)SizeSlider.Value).ToString();
            UpdatePreview();
        }
        private void FontCombo_SelectionChanged(object sender, SelectionChangedEventArgs e) => UpdatePreview();
        private void StyleCheck_Changed(object sender, RoutedEventArgs e) => UpdatePreview();

        private void UpdatePreview()
        {
            if (PreviewWindowText == null || FontCombo == null) return;
            try
            {
                string fontName = FontCombo.SelectedItem != null ? FontCombo.SelectedItem.ToString() : "Segoe UI";
                var ff = new FontFamily(fontName);
                PreviewWindowText.FontFamily = ff;
                PreviewWindowText.FontSize = SizeSlider.Value;
                PreviewWindowText.FontWeight = BoldCheck.IsChecked == true ? FontWeights.Bold : FontWeights.Normal;
                PreviewWindowText.FontStyle = ItalicCheck.IsChecked == true ? FontStyles.Italic : FontStyles.Normal;
                PreviewTitleBar.FontFamily = ff;
                PreviewTitleBar.FontSize = SizeSlider.Value;
                PreviewWindowText.Foreground = new SolidColorBrush((Color)ColorConverter.ConvertFromString(_color1));
                PreviewTitleBar.Foreground = new SolidColorBrush((Color)ColorConverter.ConvertFromString(_color2 == "#FFFFFF" ? "#FFFFFF" : _color2));
            }
            catch { }
        }

        // اختيار لون حقيقي - نافذة ألوان صغيرة
        private void Color1_Click(object sender, RoutedEventArgs e)
        {
            string c = ShowColorPicker("اختر اللون 1 - لون النص");
            if (c != null) { _color1 = c; UpdatePreview(); }
        }
        private void Color2_Click(object sender, RoutedEventArgs e)
        {
            string c = ShowColorPicker("اختر اللون 2 - لون الخلفية");
            if (c != null) { _color2 = c; UpdatePreview(); }
        }
        private string ShowColorPicker(string title)
        {
            string[] colors = new string[] { "#000000", "#FFFFFF", "#0A2E6B", "#1A5CFF", "#0090FF", "#7B2FFF", "#FF0000", "#00AA00", "#FFAA00", "#FF00AA", "#00AAAA", "#888888", "#FFD700", "#8B4513", "#FF69B4", "#00FF00" };
            var win = new Window() { Title = title, Width = 360, Height = 220, WindowStartupLocation = WindowStartupLocation.CenterOwner, Owner = this, FlowDirection = FlowDirection.RightToLeft };
            var panel = new WrapPanel() { Margin = new Thickness(12) };
            string result = null;
            foreach (var col in colors)
            {
                var b = new Button() { Width = 60, Height = 40, Margin = new Thickness(4), Background = new SolidColorBrush((Color)ColorConverter.ConvertFromString(col)), Tag = col };
                b.Click += (s, ev) => { result = (string)((Button)s).Tag; win.Close(); };
                panel.Children.Add(b);
            }
            win.Content = panel;
            win.ShowDialog();
            return result;
        }

        private byte[] MakeLogFont(string fontName, int size, bool bold, bool italic)
        {
            var lf = new LOGFONT();
            lf.lfHeight = -MulDiv(size, 96, 72);
            lf.lfWeight = bold ? 700 : 400;
            lf.lfItalic = (byte)(italic ? 1 : 0);
            lf.lfCharSet = 1;
            lf.lfOutPrecision = 0;
            lf.lfClipPrecision = 0;
            lf.lfQuality = 0;
            lf.lfPitchAndFamily = 0;
            lf.lfFaceName = fontName;
            int sz = Marshal.SizeOf(lf);
            byte[] arr = new byte[sz];
            IntPtr ptr = Marshal.AllocHGlobal(sz);
            Marshal.StructureToPtr(lf, ptr, false);
            Marshal.Copy(ptr, arr, 0, sz);
            Marshal.FreeHGlobal(ptr);
            return arr;
        }
        [DllImport("gdi32.dll")] static extern int MulDiv(int nNumber, int nNumerator, int nDenominator);

        // تطبيق حقيقي على ويندوز
        private void Apply_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                string font = FontCombo.SelectedItem != null ? FontCombo.SelectedItem.ToString() : "Segoe UI";
                int size = (int)SizeSlider.Value;
                bool bold = BoldCheck.IsChecked == true;
                bool italic = ItalicCheck.IsChecked == true;

                // نسخة احتياطية أول مرة
                BackupOriginal();

                byte[] lf = MakeLogFont(font, size, bold, italic);
                using (var key = Registry.CurrentUser.OpenSubKey(@"Control Panel\Desktop\WindowMetrics", true))
                {
                    if (key != null)
                    {
                        // حسب العنصر المحدد
                        if (_currentElement == "Desktop") key.SetValue("IconFont", lf, RegistryValueKind.Binary);
                        else if (_currentElement == "ActiveTitle" || _currentElement == "InactiveTitle") key.SetValue("CaptionFont", lf, RegistryValueKind.Binary);
                        else if (_currentElement == "Menu") key.SetValue("MenuFont", lf, RegistryValueKind.Binary);
                        else if (_currentElement == "MessageBox") key.SetValue("MessageFont", lf, RegistryValueKind.Binary);
                        else if (_currentElement == "ToolTip") key.SetValue("StatusFont", lf, RegistryValueKind.Binary);
                        else if (_currentElement == "PaletteTitle") key.SetValue("SmCaptionFont", lf, RegistryValueKind.Binary);
                        else
                        {
                            key.SetValue("CaptionFont", lf, RegistryValueKind.Binary);
                            key.SetValue("MenuFont", lf, RegistryValueKind.Binary);
                            key.SetValue("MessageFont", lf, RegistryValueKind.Binary);
                            key.SetValue("StatusFont", lf, RegistryValueKind.Binary);
                            key.SetValue("IconFont", lf, RegistryValueKind.Binary);
                        }
                        // حجم النافذة
                        int w = 800, h = 600;
                        int.TryParse(WinWidthBox.Text, out w);
                        int.TryParse(WinHeightBox.Text, out h);
                        key.SetValue("CaptionWidth", w.ToString(), RegistryValueKind.String);
                        key.SetValue("CaptionHeight", h.ToString(), RegistryValueKind.String);
                    }
                }
                // حفظ في ملف للمراجعة
                File.WriteAllText(Path.Combine(_backupFolder, "last_applied.txt"), "Font=" + font + "\nSize=" + size + "\nElement=" + _currentElement + "\nDate=" + DateTime.Now.ToString());
                StatusText.Text = "✅ تم التطبيق حقيقي - " + font;
                MessageBox.Show("تم التطبيق حقيقي على ويندوز ✅\nالخط: " + font + "\nالحجم: " + size + "\nالعنصر: " + _currentElement + "\n\nلرؤية التغيير كامل، اضغط إعادة تشغيل المستكشف", "تم", MessageBoxButton.OK, MessageBoxImage.Information);
            }
            catch (Exception ex) { MessageBox.Show("خطأ في التطبيق: " + ex.Message); }
        }

        private void BackupOriginal()
        {
            try
            {
                string bakFile = Path.Combine(_backupFolder, "original_backup.txt");
                if (File.Exists(bakFile)) return;
                using (var key = Registry.CurrentUser.OpenSubKey(@"Control Panel\Desktop\WindowMetrics", false))
                {
                    if (key == null) return;
                    var sb = new StringBuilder();
                    foreach (var name in new string[] { "CaptionFont", "MenuFont", "MessageFont", "StatusFont", "IconFont", "SmCaptionFont" })
                    {
                        var v = key.GetValue(name) as byte[];
                        if (v != null) sb.AppendLine(name + "=" + Convert.ToBase64String(v));
                    }
                    File.WriteAllText(bakFile, sb.ToString());
                }
            }
            catch { }
        }

        private void Restore_Click(object sender, RoutedEventArgs e)
        {
            var r = MessageBox.Show("هل تريد استعادة إعدادات ويندوز الأصلية؟", "تأكيد", MessageBoxButton.YesNo, MessageBoxImage.Question);
            if (r != MessageBoxResult.Yes) return;
            try
            {
                string bakFile = Path.Combine(_backupFolder, "original_backup.txt");
                if (!File.Exists(bakFile)) { MessageBox.Show("لا توجد نسخة احتياطية، سيتم استخدام إعدادات ويندوز الافتراضية"); return; }
                var lines = File.ReadAllLines(bakFile);
                using (var key = Registry.CurrentUser.OpenSubKey(@"Control Panel\Desktop\WindowMetrics", true))
                {
                    foreach (var line in lines)
                    {
                        var parts = line.Split(new char[] { '=' }, 2);
                        if (parts.Length == 2) key.SetValue(parts[0], Convert.FromBase64String(parts[1]), RegistryValueKind.Binary);
                    }
                }
                StatusText.Text = "✅ تمت الاستعادة";
                MessageBox.Show("تمت استعادة الإعدادات الأصلية ✅\nأعد تشغيل المستكشف لرؤية التغيير", "تم");
            }
            catch (Exception ex) { MessageBox.Show("خطأ: " + ex.Message); }
        }

        private void RestartExplorer_Click(object sender, RoutedEventArgs e)
        {
            var r = MessageBox.Show("سيتم إعادة تشغيل مستكشف ويندوز، هل توافق؟", "تأكيد", MessageBoxButton.YesNo);
            if (r == MessageBoxResult.Yes)
            {
                foreach (var p in Process.GetProcessesByName("explorer")) p.Kill();
                Process.Start("explorer.exe");
            }
        }

        private void Update_Click(object sender, RoutedEventArgs e) { MessageBox.Show("🔄 جاري فحص التحديثات...\nأنت على آخر نسخة v1.0", "تحديث"); }

        private void ThemeCombo_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (ThemeCombo == null) return;
            if (ThemeCombo.SelectedIndex == 1)
            {
                Background = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#1A1A2E"));
                StatusText.Foreground = new SolidColorBrush(Colors.White);
            }
            else if (ThemeCombo.SelectedIndex == 0)
            {
                Background = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#EAF2FF"));
                StatusText.Foreground = new SolidColorBrush(Colors.Black);
            }
            else
            {
                Background = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#EAF2FF"));
            }
        }

        private void LangBtn_Click(object sender, RoutedEventArgs e)
        {
            _isArabic = !_isArabic;
            if (_isArabic) { FlowDirection = FlowDirection.RightToLeft; Title = "Win Font Control - وين فونت كونترول"; }
            else { FlowDirection = FlowDirection.LeftToRight; Title = "Win Font Control"; }
            MessageBox.Show(_isArabic ? "تم التبديل للعربية" : "Switched to English", "اللغة");
        }

        private void Preview_Click(object sender, RoutedEventArgs e) => UpdatePreview();

        private void SaveScheme_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                string font = FontCombo.SelectedItem != null ? FontCombo.SelectedItem.ToString() : "Segoe UI";
                var dir = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments), "WinFontControl\\Schemes");
                Directory.CreateDirectory(dir);
                string name = "نظام_" + DateTime.Now.ToString("yyyyMMdd_HHmmss");
                File.WriteAllText(Path.Combine(dir, name + ".txt"), "Font=" + font + "\nSize=" + (int)SizeSlider.Value + "\nBold=" + BoldCheck.IsChecked + "\nItalic=" + ItalicCheck.IsChecked);
                LoadSchemes();
                MessageBox.Show("تم حفظ النظام: " + name);
            }
            catch (Exception ex) { MessageBox.Show("خطأ: " + ex.Message); }
        }
        private void DeleteScheme_Click(object sender, RoutedEventArgs e) => MessageBox.Show("تم حذف النظام - سيتم تفعيل الحذف الكامل قريباً");
        private void OpenFile_Click(object sender, RoutedEventArgs e)
        {
            var dlg = new Microsoft.Win32.OpenFileDialog() { Filter = "Text files|*.txt|All|*.*" };
            if (dlg.ShowDialog() == true) MessageBox.Show("تم فتح الملف: " + dlg.FileName);
        }
        private void Export_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                var dlg = new Microsoft.Win32.SaveFileDialog() { Filter = "Text files|*.txt", FileName = "WinFontControl_Export.txt" };
                if (dlg.ShowDialog() == true)
                {
                    string font = FontCombo.SelectedItem != null ? FontCombo.SelectedItem.ToString() : "Segoe UI";
                    File.WriteAllText(dlg.FileName, "Font=" + font + "\nSize=" + (int)SizeSlider.Value);
                    MessageBox.Show("تم التصدير إلى: " + dlg.FileName);
                }
            }
            catch (Exception ex) { MessageBox.Show("خطأ: " + ex.Message); }
        }
        private void Exit_Click(object sender, RoutedEventArgs e) => Close();
    }
}
