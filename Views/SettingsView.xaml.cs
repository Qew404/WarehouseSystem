using System.Windows;
using System.Windows.Controls;

namespace WarehouseSystem.Views
{
    public partial class SettingsView : UserControl
    {
        public SettingsView() => InitializeComponent();

        private MainWindow Main => (MainWindow)Window.GetWindow(this);

        private void LightTheme_Click(object sender, RoutedEventArgs e) => Main.ApplyLightTheme();
        private void DarkTheme_Click(object sender, RoutedEventArgs e) => Main.ApplyDarkTheme();

        private void Save_Click(object sender, RoutedEventArgs e)
        {
            MessageBox.Show("Настройки сохранены!", "Успех", MessageBoxButton.OK, MessageBoxImage.Information);
        }
    }
}