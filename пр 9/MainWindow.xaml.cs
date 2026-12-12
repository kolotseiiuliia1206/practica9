using np_9.Views; 
using System.Windows;

namespace np_9
{
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
            // При запуске приложения сразу показываем страницу товаров
            MainFrame.Navigate(new ProductsPage());
        }

        // Обработчик кнопки "Товары"
        private void GoToProducts(object sender, RoutedEventArgs e)
            => MainFrame.Navigate(new ProductsPage());

        // Обработчик кнопки "Корзина"
        private void GoToCart(object sender, RoutedEventArgs e)
            => MainFrame.Navigate(new CartPage());
    }
}