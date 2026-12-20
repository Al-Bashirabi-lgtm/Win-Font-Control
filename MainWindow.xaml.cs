using System;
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
        }

        private void LoadSystemInfo()
        {
            try
            {
                var os = Environment.OSVersion;
                SystemInfoText.Text = "Windows " + os.Version.ToString() + " - " + (Environment.Is64BitOperatingSystem ? "64-bit" : "32-bit");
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
            {
                fontName = item.Content.ToString() ?? "Segoe UI";
            }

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
            MessageBox.Show(
                "تم حفظ إعدادات المعاينة داخل التطبيق.\n\nتنبيه: التطبيق على Windows نفسه سيتم في مرحلة محرك Registry الآمن، ولن يتم تطبيق أي تغيير على النظام قبل إنشاء نسخة احتياطية وموافقتك.",
                "Win Font Control",
                MessageBoxButton.OK,
                MessageBoxImage.Information);
        }
    }
}
