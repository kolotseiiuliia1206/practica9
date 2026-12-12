using np_9.Models; 
using System.Collections.ObjectModel; 
using System.Linq; 

namespace np_9.Infrastructure
{
    
    public class CartManager
    {
        private static CartManager? _instance; 
        public static CartManager Instance => _instance ??= new CartManager(); 

        
        public ObservableCollection<CartItem> Items { get; } = new();

        // Считаем общую сумму корзины
        public decimal TotalPrice => Items.Sum(i => i.TotalPrice);

        //  добавления товара в корзину
        public void AddProduct(Product product)
        {
            //  есть ли уже такой товар в корзине
            var existing = Items.FirstOrDefault(i => i.Product.Id == product.Id);

            if (existing != null)
            {
                // Если товар уже есть — увеличиваем количество
                existing.Quantity++;
            }
            else
            {
                // Если товара нет — добавляем новую позицию
                Items.Add(new CartItem { Product = product, Quantity = 1 });
            }
        }

        
        public void Clear() => Items.Clear();
    }

    //  товар + количество
    public class CartItem
    {
        public Product Product { get; set; } = null!; // Какой товар
        public int Quantity { get; set; }             // Сколько штук

        // стоимость этой позиции (цена × количество)
        public decimal TotalPrice => Product.Price * Quantity;
    }
}