using System;
using System.Collections.Generic;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using WinFontControl.Services;

namespace WinFontControl
{
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
            LoadSystemInfo();
            LoadRealFonts();
            SizeSlider.ValueChanged += OnPreviewChanged;
            FontCombo.SelectionChanged += OnPreviewChanged;
            BoldCheck.Checked += OnPreviewChanged;
            BoldCheck.Unchecked += OnPreviewChanged;
            ItalicCheck.Checked += OnPreviewChanged;
            ItalicCheck.Unchecked += OnPreviewChanged;
            ApplyButton.Click += OnApplyClicked;
            UpdatePreview();
            HistoryService.Add("فتح التطبيق", "تم فتح Win Font Control", true);
        }

        private void LoadSystemInfo()
        {
            try
            {
                string winVer = WindowsCustomizationService.GetWindowsVersion();
                bool is64 = Environment.Is64BitOperatingSystem;
                SystemInfoText.Text = winVer + " - " + (is64 ? "64-bit" : "32-bit") + "\n" + WindowMetricsService.GetInfo();
            }
            catch
            {
                SystemInfoText.Text = "Windows 10 / 11";
            }
        }

        private void LoadRealFonts()
        {
            try
            {
                FontCombo.Items.Clear();
                var fonts = FontService.GetInstalledFonts();
                foreach (var f in fonts)
                {
                    FontCombo.Items.Add(new ComboBoxItem { Content = f.Name });
                }
                if (FontCombo.Items.Count > 0) FontCombo.SelectedIndex = 0;
            }
            catch
            {
                FontCombo.Items.Add(new ComboBoxItem { Content = "Segoe UI" });
                FontCombo.SelectedIndex = 0;
            }
        }

        private void OnPreviewChanged(object sender, RoutedEventArgs e)
        {
            UpdatePreview();
        }

        private void UpdatePreview()
        {
            if (PreviewText == null || PreviewTitle == null) return;
            double size = SizeSlider != null ? SizeSlider.Value : 14;
            PreviewText.FontSize = size;
            PreviewTitle.FontSize = size;
            string fontName = "Segoe UI";
            if (FontCombo != null && FontCombo.SelectedItem is ComboBoxItem item && item.Content != null)
                fontName = item.Content.ToString() ?? "Segoe UI";
            try
            {
                PreviewText.FontFamily = new FontFamily(fontName);
                PreviewTitle.FontFamily = new FontFamily(fontName);
            }
            catch { }
            bool isBold = BoldCheck != null && BoldCheck.IsChecked == true;
            bool isItalic = ItalicCheck != null && ItalicCheck.IsChecked == true;
            PreviewText.FontWeight = isBold ? FontWeights.Bold : FontWeights.Normal;
            PreviewTitle.FontWeight = isBold ? FontWeights.Bold : FontWeights.Bold;
            PreviewText.FontStyle = isItalic ? FontStyles.Italic : FontStyles.Normal;
        }

        private void OnApplyClicked(object sender, RoutedEventArgs e)
        {
            string element = "Menu";
            if (ElementCombo != null && ElementCombo.SelectedItem is ComboBoxItem el && el.Content != null)
                element = el.Content.ToString() ?? "Menu";

            if (!WindowsCustomizationService.IsSafeToApply("Menu"))
            {
                MessageBox.Show("هذا العنصر غير مدعوم في إصدار Windows الحالي.", "Win Font Control", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            var result = MessageBox.Show(
                "سيتم حفظ نسخة احتياطية أولاً ثم حفظ الإعدادات داخل التطبيق.\nهل تريد المتابعة؟\n\nالعنصر: " + element,
                "تأكيد التطبيق",
                MessageBoxButton.YesNo,
                MessageBoxImage.Question);

            if (result != MessageBoxResult.Yes) return;

            try
            {
                string fontName = FontCombo.SelectedItem is ComboBoxItem fi ? fi.Content?.ToString() ?? "" : "";
                var values = new Dictionary<string, string>
                {
                    ["Element"] = element,
                    ["Font"] = fontName,
                    ["Size"] = SizeSlider.Value.ToString(),
                    ["Bold"] = (BoldCheck.IsChecked == true).ToString(),
                    ["Italic"] = (ItalicCheck.IsChecked == true).ToString(),
                    ["Date"] = DateTime.Now.ToString()
                };
                string path = BackupService.CreateBackup("قبل تطبيق " + element, values);
                HistoryService.Add("تطبيق إعدادات", "العنصر: " + element + " - الخط: " + fontName, true);
                MessageBox.Show("تم إنشاء نسخة احتياطية بنجاح.\nتم حفظ إعدادات المعاينة.\n\nمسار النسخة:\n" + path, "Win Font Control", MessageBoxButton.OK, MessageBoxImage.Information);
            }
            catch (Exception ex)
            {
                HistoryService.Add("تطبيق إعدادات", "فشل: " + ex.Message, false);
                MessageBox.Show("حدث خطأ أثناء الحفظ: " + ex.Message, "خطأ", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }
    }
}
