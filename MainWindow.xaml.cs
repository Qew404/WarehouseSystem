using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Media.Animation;
using WarehouseSystem.Views;

namespace WarehouseSystem
{
    public partial class MainWindow : Window
    {
        private Button? _activeButton;

        public MainWindow()
        {
            InitializeComponent();
            ApplyLightTheme();

            _activeButton = BtnHome;
            NavigateTo("Home");
        }

        private void NavButton_Click(object sender, RoutedEventArgs e)
        {
            if (sender is Button button)
            {
                // Убираем активность с предыдущей кнопки
                if (_activeButton != null)
                    _activeButton.Tag = "";

                // Делаем текущую кнопку активной
                button.Tag = "Active";
                _activeButton = button;

                // Определяем какую страницу открыть
                string pageName = button.Name switch
                {
                    "BtnHome" => "Home",
                    "BtnWarehouses" => "Warehouses",
                    "BtnMarketplaces" => "Marketplaces",
                    "BtnProducts" => "Products",
                    "BtnIncoming" => "Incoming",
                    "BtnOutgoing" => "Outgoing",
                    "BtnReports" => "Reports",
                    "BtnSettings" => "Settings",
                    _ => "Home"
                };

                NavigateTo(pageName);
            }
        }

        private void NavigateTo(string pageName)
        {
            string title;
            string subtitle;
            UserControl content;

            switch (pageName)
            {
                case "Home":
                    title = "Панель управления";
                    subtitle = "Обзор системы складского учёта";
                    content = new HomeView();
                    break;
                case "Warehouses":
                    title = "Склады";
                    subtitle = "Управление складами";
                    content = new WarehousesView();
                    break;
                case "Marketplaces":
                    title = "Маркетплейсы";
                    subtitle = "Интеграция с маркетплейсами";
                    content = new MarketplacesView();
                    break;
                case "Products":
                    title = "Товары";
                    subtitle = "Каталог товаров";
                    content = new ProductsView();
                    break;
                case "Incoming":
                    title = "Приход";
                    subtitle = "Поступление товаров";
                    content = new IncomingView();
                    break;
                case "Outgoing":
                    title = "Расход";
                    subtitle = "Отгрузка товаров";
                    content = new OutgoingView();
                    break;
                case "Reports":
                    title = "Отчёты";
                    subtitle = "Аналитика и отчёты";
                    content = new ReportsView();
                    break;
                case "Settings":
                    title = "Настройки";
                    subtitle = "Настройки приложения";
                    content = new SettingsView();
                    break;
                default:
                    title = "Панель управления";
                    subtitle = "Обзор системы";
                    content = new HomeView();
                    break;
            }

            HeaderTitle.Text = title;
            HeaderSubtitle.Text = subtitle;
            MainContent.Content = content;

            // Анимация
            var storyboard = (Storyboard)FindResource("FadeIn");
            storyboard.Begin(MainContent);
        }

        public void ApplyLightTheme()
        {
            Resources["WindowBackgroundBrush"] = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#F3F4F6"));
            Resources["ContentBackgroundBrush"] = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#F9FAFB"));
            Resources["CardBackgroundBrush"] = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#FFFFFF"));
            Resources["PrimaryTextBrush"] = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#111827"));
            Resources["SecondaryTextBrush"] = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#6B7280"));
            Resources["BorderBrushTheme"] = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#E5E7EB"));
            Resources["SidebarBackgroundBrush"] = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#1F2937"));
            Resources["SidebarForegroundBrush"] = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#F9FAFB"));
            Resources["SidebarHoverBrush"] = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#374151"));
        }

        public void ApplyDarkTheme()
        {
            Resources["WindowBackgroundBrush"] = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#0F172A"));
            Resources["ContentBackgroundBrush"] = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#111827"));
            Resources["CardBackgroundBrush"] = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#1F2937"));
            Resources["PrimaryTextBrush"] = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#F9FAFB"));
            Resources["SecondaryTextBrush"] = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#9CA3AF"));
            Resources["BorderBrushTheme"] = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#374151"));
            Resources["SidebarBackgroundBrush"] = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#020617"));
            Resources["SidebarForegroundBrush"] = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#F9FAFB"));
            Resources["SidebarHoverBrush"] = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#334155"));
        }
    }
}