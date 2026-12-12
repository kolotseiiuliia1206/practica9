using np_9.ViewModels;
using System.Windows.Controls;

namespace np_9.Views
{
    public partial class CheckoutPage : Page
    {
        public CheckoutPage()
        {
            InitializeComponent();

            var vm = new CheckoutViewModel();

            // После успешного заказа возвращаемся на страницу товаров
            vm.OrderPlacedSuccessfully += () => NavigationService?.Navigate(new ProductsPage());

            DataContext = vm;
        }
    }
}