using np_9.Data;                    
using np_9.Infrastructure;          
using np_9.Models;                  
using System.Collections.ObjectModel; 
using System.ComponentModel;       
using System.Runtime.CompilerServices; 
using System.Windows.Input;         

namespace np_9.ViewModels
{
    
    public class ProductsViewModel : INotifyPropertyChanged
    {
        private readonly CartManager _cart = CartManager.Instance; 

        
        public ObservableCollection<Product> Products { get; } = new();

        
        public ICommand AddToCartCommand { get; }

        
        public event Action? GoToCartRequested;

        
        public ProductsViewModel()
        {
            AddToCartCommand = new RelayCommand(AddToCart); 
            LoadProducts(); 
        }

        
        private void LoadProducts()
        {
            using var db = new StoreContext(); 
            var products = db.Products.ToList(); 
            foreach (var p in products) Products.Add(p); 
        }

        
        private void AddToCart(object? parameter)
        {
            if (parameter is Product product) 
            {
                _cart.AddProduct(product); 
            }
        }

        
        public event PropertyChangedEventHandler? PropertyChanged;
        protected void OnPropertyChanged([CallerMemberName] string? name = null)
            => PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
    }
}