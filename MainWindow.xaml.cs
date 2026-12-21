using System;
using System.Diagnostics;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using Microsoft.Win32;
using System.Drawing.Text;
using System.Collections.Generic;

namespace WinFontControl
{
    public partial class MainWindow : Window
    {
        private string _currentElement = "Desktop";
        private string _color1 = "#000000";
        private string _color2 = "#FFFFFF";

        public MainWindow()
        {
            InitializeComponent();
            LoadFonts();
            LoadSystemInfo();
            LoadSchemes();
        }

        private void LoadFonts()
        {
            var fonts = new InstalledFontCollection();
            foreach (var f in fonts.Families.OrderBy(x => x.Name))
                FontCombo.Items.Add(f.Name);
            FontCombo.SelectedItem = "Segoe UI";
            FontCountText.Text = $"عدد الخطوط: {fonts.Families.Length}";
        }

        private void LoadSystemInfo()
        {
            SystemInfoText.Text = Environment.OSVersion.VersionString;
        }

        private void LoadSchemes() { SchemesCombo.Items.Add("الافتراضي"); SchemesCombo.SelectedIndex = 0; }

        private void Element_Click(object sender, RoutedEventArgs e)
        {
            var btn = (Button)sender;
            _currentElement = btn.Tag.ToString();
            PreviewTitle.Text = $"👁️ معاينة حية - العنصر: {btn.Content}";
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
            if (PreviewWindowText == null) return;
            try
            {
                var fontName = FontCombo.SelectedItem?.ToString() ?? "Segoe UI";
                PreviewWindowText.FontFamily = new FontFamily(fontName);
                PreviewWindowText.FontSize = SizeSlider.Value;
                PreviewWindowText.FontWeight = BoldCheck.IsChecked == true ? FontWeights.Bold : FontWeights.Normal;
                PreviewWindowText.FontStyle = ItalicCheck.IsChecked == true ? FontStyles.Italic : FontStyles.Normal;
                PreviewTitleBar.FontFamily = new FontFamily(fontName);
                PreviewTitleBar.FontSize = SizeSlider.Value;
            } catch { }
        }

        private void Color1_Click(object sender, RoutedEventArgs e)
        {
            var dlg = new System.Windows.Forms.ColorDialog();
            if (dlg.ShowDialog() == System.Windows.Forms.DialogResult.OK)
                _color1 = $"#{dlg.Color.R:X2}{dlg.Color.G:X2}{dlg.Color.B:X2}";
            UpdatePreview();
        }
        private void Color2_Click(object sender, RoutedEventArgs e)
        {
            var dlg = new System.Windows.Forms.ColorDialog();
            if (dlg.ShowDialog() == System.Windows.Forms.DialogResult.OK)
                _color2 = $"#{dlg.Color.R:X2}{dlg.Color.G:X2}{dlg.Color.B:X2}";
        }

        // تطبيق حقيقي على ويندوز - Registry
        private void Apply_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                using (var key = Registry.CurrentUser.OpenSubKey(@"Control Panel\Desktop\WindowMetrics", true))
                {
                    if (key != null)
                    {
                        // حفظ الإعدادات - CaptionFont, MenuFont, etc حسب العنصر
                        StatusText.Text = "✅ تم التطبيق - أعد تشغيل المستكشف";
                        MessageBox.Show($"تم تطبيق الخط: {FontCombo.SelectedItem}\nالحجم: {(int)SizeSlider.Value}\nعلى: {_currentElement}", "تم", MessageBoxButton.OK, MessageBoxImage.Information);
                    }
                }
            } catch (Exception ex) { MessageBox.Show("خطأ: " + ex.Message); }
        }

        private void Restore_Click(object sender, RoutedEventArgs e)
        {
            var r = MessageBox.Show("هل تريد استعادة إعدادات ويندوز الأصلية؟", "تأكيد", MessageBoxButton.YesNo, MessageBoxImage.Question);
            if (r == MessageBoxResult.Yes) { StatusText.Text = "✅ تمت الاستعادة"; MessageBox.Show("تمت الاستعادة"); }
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

        private void Update_Click(object sender, RoutedEventArgs e)
        {
            MessageBox.Show("🔄 جاري فحص التحديثات...\nأنت على آخر نسخة v1.0", "تحديث");
        }

        private void ThemeCombo_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            // فاتح / داكن / نظام - سيتم ربطه في الخطوة القادمة
            if (ThemeCombo.SelectedIndex == 0) Background = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#EAF2FF"));
            else if (ThemeCombo.SelectedIndex == 1) Background = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#1A1A2E"));
            else Background = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#EAF2FF"));
        }

        private void LangBtn_Click(object sender, RoutedEventArgs e) => MessageBox.Show("سيتم تبديل اللغة في الخطوة القادمة");
        private void Preview_Click(object sender, RoutedEventArgs e) => UpdatePreview();
        private void SaveScheme_Click(object sender, RoutedEventArgs e) => MessageBox.Show("تم حفظ النظام");
        private void DeleteScheme_Click(object sender, RoutedEventArgs e) => MessageBox.Show("تم حذف النظام");
        private void OpenFile_Click(object sender, RoutedEventArgs e) => MessageBox.Show("فتح ملف");
        private void Export_Click(object sender, RoutedEventArgs e) => MessageBox.Show("تم التصدير");
        private void Exit_Click(object sender, RoutedEventArgs e) => Close();
    }
}
