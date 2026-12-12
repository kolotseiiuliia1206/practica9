using np_9.Infrastructure;          
using System.Collections.ObjectModel; 
using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Windows.Input;

namespace np_9.ViewModels
{
    
    public class CartViewModel : INotifyPropertyChanged
    {
        private readonly CartManager _cart = CartManager.Instance; 

        
        public ObservableCollection<CartItem> CartItems => _cart.Items;

        
        public ICommand CheckoutCommand { get; }

        
        public event Action? GoToCheckoutRequested;

        
        public CartViewModel()
        {
            
            CheckoutCommand = new RelayCommand(_ => GoToCheckoutRequested?.Invoke(), _ => _cart.Items.Any());
        }

        
        public event PropertyChangedEventHandler? PropertyChanged;
        protected void OnPropertyChanged([CallerMemberName] string? name = null)
            => PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
    }
}