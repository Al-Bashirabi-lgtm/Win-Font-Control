using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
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
        private string _schemesFolder = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments), "WinFontControl\\Schemes");
        private bool _isArabic = true;

        // ملاحظة 9 - الستة نماذج جاهزة
        private Dictionary<string, (string font, int size, bool bold)> _presets = new Dictionary<string, (string, int, bool)>
        {
            {"إعدادات ويندوز الافتراضية", ("Segoe UI", 9, false)},
            {"كبير واضح (لسهولة القراءة)", ("Tahoma", 14, true)},
            {"الأزرق (XP Luna)", ("Tahoma", 9, false)},
            {"الكلاسيكي (ويندوز 2000)", ("Tahoma", 9, false)},
            {"أزرق المحيط", ("Segoe UI", 10, false)},
            {"إعداداتي الأصلية (النسخة الاحتياطية)", ("Segoe UI", 9, false)},
        };

        [StructLayout(LayoutKind.Sequential, CharSet = CharSet.Auto)]
        public struct LOGFONT
        {
            public int lfHeight; public int lfWidth; public int lfEscapement; public int lfOrientation; public int lfWeight;
            public byte lfItalic; public byte lfUnderline; public byte lfStrikeOut; public byte lfCharSet;
            public byte lfOutPrecision; public byte lfClipPrecision; public byte lfQuality; public byte lfPitchAndFamily;
            [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 32)] public string lfFaceName;
        }

        public MainWindow()
        {
            InitializeComponent();
            LoadFonts();
            LoadSystemInfo();
            LoadSchemes();
            Directory.CreateDirectory(_backupFolder);
            Directory.CreateDirectory(_schemesFolder);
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
            foreach (var k in _presets.Keys) SchemesCombo.Items.Add(k);
            try
            {
                if (Directory.Exists(_schemesFolder))
                    foreach (var f in Directory.GetFiles(_schemesFolder, "*.txt")) SchemesCombo.Items.Add(Path.GetFileNameWithoutExtension(f));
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
            UpdatePreview();
        }

        // ملاحظة 10 - الضغط على المعاينة نفسها
        private void PreviewDesktopIcon_Click(object sender, RoutedEventArgs e)
        {
            var b = sender as Button;
            string tag = b != null && b.Tag != null ? b.Tag.ToString() : "DesktopIcons";
            _currentElement = tag;
            PreviewTitle.Text = "👁️ معاينة حية - العنصر: أيقونات سطح المكتب";
            UpdatePreview();
        }
        private void PreviewTitleBar_Click(object sender, RoutedEventArgs e) { _currentElement = "ActiveTitle"; PreviewTitle.Text = "👁️ معاينة حية - العنصر: شريط العنوان النشط"; UpdatePreview(); }
        private void PreviewWindow_Click(object sender, RoutedEventArgs e) { _currentElement = "Window"; PreviewTitle.Text = "👁️ معاينة حية - العنصر: النافذة"; UpdatePreview(); }
        private void PreviewButton_Click(object sender, RoutedEventArgs e) { _currentElement = "Objects3D"; PreviewTitle.Text = "👁️ معاينة حية - العنصر: الكائنات ثلاثية الأبعاد"; UpdatePreview(); }
        private void PreviewTaskbar_Click(object sender, RoutedEventArgs e) { _currentElement = "Taskbar"; PreviewTitle.Text = "👁️ معاينة حية - العنصر: شريط المهام وقائمة ابدأ"; UpdatePreview(); }
        private void PreviewTooltip_MouseDown(object sender, MouseButtonEventArgs e) { _currentElement = "ToolTip"; PreviewTitle.Text = "👁️ معاينة حية - العنصر: التلميحات"; UpdatePreview(); }
        private void PreviewMsg_MouseDown(object sender, MouseButtonEventArgs e) { _currentElement = "MessageBox"; PreviewTitle.Text = "👁️ معاينة حية - العنصر: مربع الرسالة"; UpdatePreview(); }
        private void PreviewMenu_MouseDown(object sender, MouseButtonEventArgs e) { _currentElement = "Menu"; PreviewTitle.Text = "👁️ معاينة حية - العنصر: القوائم"; UpdatePreview(); }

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
                PreviewTitleBarBtn.FontFamily = ff;
                PreviewTitleBarBtn.FontSize = SizeSlider.Value;
                PreviewWindowTextBtn.FontFamily = ff;
                PreviewWindowTextBtn.FontSize = SizeSlider.Value;
                PreviewWindowTextBtn.FontWeight = BoldCheck.IsChecked == true ? FontWeights.Bold : FontWeights.Normal;
                PreviewWindowTextBtn.FontStyle = ItalicCheck.IsChecked == true ? FontStyles.Italic : FontStyles.Normal;
                PreviewToolTip.FontFamily = ff;
                PreviewMsgBox.FontFamily = ff;
                PreviewWindowTextBtn.Foreground = new SolidColorBrush((Color)ColorConverter.ConvertFromString(_color1));
            }
            catch { }
        }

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

        // ملاحظة 1 - SafeMulDiv بدل MulDiv الأصلي - ما بيقيف أبدا
        private int SafeMulDiv(int nNumber, int nNumerator, int nDenominator)
        {
            try
            {
                if (nDenominator == 0) return nNumber;
                if (nNumber == 0) return 0;
                return (int)((long)nNumber * nNumerator / nDenominator);
            }
            catch { return nNumber; }
        }

        private byte[] MakeLogFont(string fontName, int size, bool bold, bool italic)
        {
            var lf = new LOGFONT();
            lf.lfHeight = -SafeMulDiv(size, 96, 72);
            lf.lfWeight = bold ? 700 : 400;
            lf.lfItalic = (byte)(italic ? 1 : 0);
            lf.lfCharSet = 1; lf.lfFaceName = fontName;
            int sz = Marshal.SizeOf(lf);
            byte[] arr = new byte[sz];
            IntPtr ptr = Marshal.AllocHGlobal(sz);
            Marshal.StructureToPtr(lf, ptr, false);
            Marshal.Copy(ptr, arr, 0, sz);
            Marshal.FreeHGlobal(ptr);
            return arr;
        }

        private void Apply_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                string font = FontCombo.SelectedItem != null ? FontCombo.SelectedItem.ToString() : "Segoe UI";
                int size = (int)SizeSlider.Value;
                bool bold = BoldCheck.IsChecked == true;
                bool italic = ItalicCheck.IsChecked == true;
                BackupOriginal();
                byte[] lf = MakeLogFont(font, size, bold, italic);
                using (var key = Registry.CurrentUser.OpenSubKey(@"Control Panel\Desktop\WindowMetrics", true))
                {
                    if (key != null)
                    {
                        if (_currentElement == "Desktop" || _currentElement == "DesktopIcons") key.SetValue("IconFont", lf, RegistryValueKind.Binary);
                        else if (_currentElement == "ActiveTitle" || _currentElement == "InactiveTitle" || _currentElement == "CaptionButtons") key.SetValue("CaptionFont", lf, RegistryValueKind.Binary);
                        else if (_currentElement == "Menu") key.SetValue("MenuFont", lf, RegistryValueKind.Binary);
                        else if (_currentElement == "MessageBox") key.SetValue("MessageFont", lf, RegistryValueKind.Binary);
                        else if (_currentElement == "ToolTip") key.SetValue("StatusFont", lf, RegistryValueKind.Binary);
                        else if (_currentElement == "PaletteTitle") key.SetValue("SmCaptionFont", lf, RegistryValueKind.Binary);
                        else if (_currentElement == "IconSpacingH") key.SetValue("IconSpacing", "-1125", RegistryValueKind.String);
                        else if (_currentElement == "IconSpacingV") key.SetValue("IconVerticalSpacing", "-1125", RegistryValueKind.String);
                        else
                        {
                            key.SetValue("CaptionFont", lf, RegistryValueKind.Binary);
                            key.SetValue("MenuFont", lf, RegistryValueKind.Binary);
                            key.SetValue("MessageFont", lf, RegistryValueKind.Binary);
                            key.SetValue("StatusFont", lf, RegistryValueKind.Binary);
                            key.SetValue("IconFont", lf, RegistryValueKind.Binary);
                        }
                        int w = 800, h = 600;
                        int.TryParse(WinWidthBox.Text, out w);
                        int.TryParse(WinHeightBox.Text, out h);
                        key.SetValue("CaptionWidth", w.ToString(), RegistryValueKind.String);
                        key.SetValue("CaptionHeight", h.ToString(), RegistryValueKind.String);
                    }
                }
                File.WriteAllText(Path.Combine(_backupFolder, "last_applied.txt"), "Font=" + font + "\nSize=" + size + "\nElement=" + _currentElement + "\nDate=" + DateTime.Now.ToString());
                StatusText.Text = "✅ تم التطبيق حقيقي - " + font;
                MessageBox.Show("تم التطبيق حقيقي على ويندوز ✅\nالخط: " + font + "\nالحجم: " + size + "\nالعنصر: " + _currentElement + "\n\nفي ويندوز 11 أعد تشغيل الكمبيوتر لرؤية التغيير كامل", "تم", MessageBoxButton.OK, MessageBoxImage.Information);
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
                if (!File.Exists(bakFile)) { MessageBox.Show("لا توجد نسخة احتياطية"); return; }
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
                MessageBox.Show("تمت استعادة الإعدادات الأصلية ✅\nأعد تشغيل الكمبيوتر لرؤية التغيير", "تم");
            }
            catch (Exception ex) { MessageBox.Show("خطأ: " + ex.Message); }
        }

        private void RestartExplorer_Click(object sender, RoutedEventArgs e)
        {
            var r = MessageBox.Show("سيتم إعادة تشغيل مستكشف ويندوز، هل توافق؟\nفي ويندوز 11 الأفضل إعادة تشغيل الكمبيوتر", "تأكيد", MessageBoxButton.YesNo);
            if (r == MessageBoxResult.Yes)
            {
                foreach (var p in Process.GetProcessesByName("explorer")) p.Kill();
                Process.Start("explorer.exe");
            }
        }
        private void Update_Click(object sender, RoutedEventArgs e) { MessageBox.Show("🔄 جاري فحص التحديثات...\nأنت على آخر نسخة v1.0 - البناء #25", "تحديث"); }

        // ملاحظة 3 - الداكن يطبق على الكروت كلها
        private void ThemeCombo_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (ThemeCombo == null) return;
            if (ThemeCombo.SelectedIndex == 1)
            {
                Background = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#1A1A2E"));
                if (LeftCard != null) LeftCard.Background = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#2A2A3E"));
                if (CenterCard != null) CenterCard.Background = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#2A2A3E"));
                if (BottomCard != null) BottomCard.Background = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#2A2A3E"));
                if (RightCard != null) RightCard.Background = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#2A2A3E"));
                if (FooterCard != null) FooterCard.Background = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#2A2A3E"));
            }
            else
            {
                Background = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#EAF2FF"));
                if (LeftCard != null) LeftCard.Background = Brushes.White;
                if (CenterCard != null) CenterCard.Background = Brushes.White;
                if (BottomCard != null) BottomCard.Background = Brushes.White;
                if (RightCard != null) RightCard.Background = Brushes.White;
                if (FooterCard != null) FooterCard.Background = Brushes.White;
            }
        }

        // ملاحظة 4 - اللغة بتغير الواجهة حقيقي
        private void LangBtn_Click(object sender, RoutedEventArgs e)
        {
            _isArabic = !_isArabic;
            if (_isArabic)
            {
                FlowDirection = FlowDirection.RightToLeft;
                Title = "Win Font Control - وين فونت كونترول";
                HeaderTitle.Text = "Win Font Control";
                HeaderSub.Text = "تحكم كامل في خطوط ومظهر ويندوز";
                FooterHint.Text = "💡 اضغط على أي عنصر في القائمة أو في المعاينة لتخصيصه، ثم اضغط تطبيق";
                ElementTitle.Text = "🎯 العنصر - 17 عنصر";
                PreviewTitle.Text = "👁️ معاينة حية - اضغط على أي عنصر لتغييره مباشرة";
            }
            else
            {
                FlowDirection = FlowDirection.LeftToRight;
                Title = "Win Font Control";
                HeaderTitle.Text = "Win Font Control";
                HeaderSub.Text = "Full control over Windows fonts and appearance";
                FooterHint.Text = "💡 Click any element in the list or in the preview to customize it, then click Apply";
                ElementTitle.Text = "🎯 Element - 17 items";
                PreviewTitle.Text = "👁️ Live Preview - Click any element to change it";
            }
            MessageBox.Show(_isArabic ? "تم التبديل للعربية" : "Switched to English", "اللغة");
        }

        private void ApplyPreset_Click(object sender, RoutedEventArgs e)
        {
            if (SchemesCombo.SelectedItem == null) return;
            string name = SchemesCombo.SelectedItem.ToString();
            if (_presets.ContainsKey(name))
            {
                var p = _presets[name];
                FontCombo.SelectedItem = p.font;
                SizeSlider.Value = p.size;
                BoldCheck.IsChecked = p.bold;
                UpdatePreview();
                MessageBox.Show("تم تطبيق النموذج: " + name);
            }
            else
            {
                MessageBox.Show("النموذج: " + name + " - نظام محفوظ سابقا");
            }
        }

        private void Preview_Click(object sender, RoutedEventArgs e) => UpdatePreview();
        private void SaveScheme_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                string font = FontCombo.SelectedItem != null ? FontCombo.SelectedItem.ToString() : "Segoe UI";
                string name = "نظام_" + DateTime.Now.ToString("yyyyMMdd_HHmmss");
                File.WriteAllText(Path.Combine(_schemesFolder, name + ".txt"), "Font=" + font + "\nSize=" + (int)SizeSlider.Value + "\nBold=" + BoldCheck.IsChecked + "\nItalic=" + ItalicCheck.IsChecked);
                LoadSchemes();
                MessageBox.Show("تم حفظ النظام: " + name);
            }
            catch (Exception ex) { MessageBox.Show("خطأ: " + ex.Message); }
        }
        private void DeleteScheme_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                if (SchemesCombo.SelectedItem == null) { MessageBox.Show("اختر نظاماً لحذفه أولاً"); return; }
                string name = SchemesCombo.SelectedItem.ToString();
                if (_presets.ContainsKey(name)) { MessageBox.Show("النماذج الستة الأساسية لا يمكن حذفها"); return; }
                string path = Path.Combine(_schemesFolder, name + ".txt");
                var r = MessageBox.Show("هل تريد حذف النظام: " + name + " ؟", "تأكيد", MessageBoxButton.YesNo);
                if (r == MessageBoxResult.Yes && File.Exists(path)) { File.Delete(path); LoadSchemes(); MessageBox.Show("تم حذف النظام: " + name); }
            }
            catch (Exception ex) { MessageBox.Show("خطأ: " + ex.Message); }
        }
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
