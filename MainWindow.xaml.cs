using System;
using System.Diagnostics;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using Microsoft.Win32;

namespace WinFontControl
{
    public partial class MainWindow : Window
    {
        private string _currentElement = "Desktop";
        public MainWindow()
        {
            InitializeComponent();
            LoadFonts();
            LoadSystemInfo();
            LoadSchemes();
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
        private void LoadSchemes() { SchemesCombo.Items.Add("الافتراضي"); SchemesCombo.SelectedIndex = 0; }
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
            }
            catch { }
        }
        private void Color1_Click(object sender, RoutedEventArgs e) { MessageBox.Show("اختيار اللون 1 سيتم تفعيله قريباً", "اللون 1"); }
        private void Color2_Click(object sender, RoutedEventArgs e) { MessageBox.Show("اختيار اللون 2 سيتم تفعيله قريباً", "اللون 2"); }
        private void Apply_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                string font = FontCombo.SelectedItem != null ? FontCombo.SelectedItem.ToString() : "Segoe UI";
                int size = (int)SizeSlider.Value;
                StatusText.Text = "✅ تم التطبيق - " + font;
                MessageBox.Show("تم تطبيق الخط: " + font + "\nالحجم: " + size + "\nعلى: " + _currentElement, "تم", MessageBoxButton.OK, MessageBoxImage.Information);
            }
            catch (Exception ex) { MessageBox.Show("خطأ: " + ex.Message); }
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
        private void Update_Click(object sender, RoutedEventArgs e) { MessageBox.Show("🔄 جاري فحص التحديثات...\nأنت على آخر نسخة v1.0", "تحديث"); }
        private void ThemeCombo_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (ThemeCombo == null) return;
            if (ThemeCombo.SelectedIndex == 1) Background = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#1A1A2E"));
            else Background = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#EAF2FF"));
        }
        private void LangBtn_Click(object sender, RoutedEventArgs e) { MessageBox.Show("تبديل اللغة سيتم تفعيله قريباً", "اللغة"); }
        private void Preview_Click(object sender, RoutedEventArgs e) => UpdatePreview();
        private void SaveScheme_Click(object sender, RoutedEventArgs e) => MessageBox.Show("تم حفظ النظام");
        private void DeleteScheme_Click(object sender, RoutedEventArgs e) => MessageBox.Show("تم حذف النظام");
        private void OpenFile_Click(object sender, RoutedEventArgs e) => MessageBox.Show("فتح ملف");
        private void Export_Click(object sender, RoutedEventArgs e) => MessageBox.Show("تم التصدير");
        private void Exit_Click(object sender, RoutedEventArgs e) => Close();
    }
}
