using np_9.ViewModels; 
using System.Windows.Controls;

namespace np_9.Views
{
    public partial class ProductsPage : Page
    {
        public ProductsPage()
        {
            InitializeComponent();

            
            var vm = new ProductsViewModel();

            // Когда ViewModel попросит перейти в корзину — переходим
            vm.GoToCartRequested += () => NavigationService?.Navigate(new CartPage());

            
            DataContext = vm;
        }
    }
}