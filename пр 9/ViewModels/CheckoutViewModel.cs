using np_9.Data;                    
using np_9.Infrastructure;          
using np_9.Models;                  
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Windows;               
using System.Windows.Input;

namespace np_9.ViewModels
{
    // ViewModel для страницы оформления заказа — собирает данные покупателя и сохраняет заказ
    public class CheckoutViewModel : INotifyPropertyChanged
    {
        // Поля для хранения введённых данных
        private string _fullName = string.Empty;
        private string _email = string.Empty;
        private string _address = string.Empty;

        // Свойства, к которым привязываются текстовые поля в интерфейсе
        public string FullName
        {
            get => _fullName;
            set { _fullName = value; OnPropertyChanged(); }
        }
        public string Email
        {
            get => _email;
            set { _email = value; OnPropertyChanged(); }
        }
        public string Address
        {
            get => _address;
            set { _address = value; OnPropertyChanged(); }
        }

        // Список товаров в заказе (копия корзины на момент оформления)
        public ObservableCollection<CartItem> OrderItems { get; } = new();

        // Общая сумма заказа
        public decimal TotalPrice => OrderItems.Sum(i => i.TotalPrice);

        // Команда для кнопки "Заказать"
        public ICommand PlaceOrderCommand { get; }

        // Событие — сообщаем, что заказ оформлен (чтобы вернуться на главную)
        public event Action? OrderPlacedSuccessfully;

        // Конструктор
        public CheckoutViewModel()
        {
            var cart = CartManager.Instance;
            // Копируем товары из корзины в список заказа
            foreach (var item in cart.Items) OrderItems.Add(item);

            // Команда "Заказать" активна только если заполнены все поля
            PlaceOrderCommand = new RelayCommand(PlaceOrder, _ =>
                !string.IsNullOrWhiteSpace(FullName) &&
                !string.IsNullOrWhiteSpace(Email) &&
                !string.IsNullOrWhiteSpace(Address));
        }

        // Метод оформления заказа — сохраняет данные в БД
        private void PlaceOrder(object? parameter)
        {
            using var db = new StoreContext(); // Подключение к БД

            // Создаём новый заказ
            var order = new Order
            {
                FullName = FullName,
                Email = Email,
                DeliveryAddress = Address,
                OrderDate = DateTime.Now, // Текущая дата и время
                TotalPrice = TotalPrice,
                // Создаём позиции заказа из товаров корзины
                Items = OrderItems.Select(i => new OrderItem
                {
                    ProductId = i.Product.Id,
                    Quantity = i.Quantity,
                    Price = i.Product.Price // Цена на момент покупки
                }).ToList()
            };

            db.Orders.Add(order); // Добавляем заказ в БД
            db.SaveChanges();     // Сохраняем изменения

            CartManager.Instance.Clear(); // Очищаем корзину

            // Показываем сообщение об успехе
            MessageBox.Show("Заказ успешно оформлен!", "Успех", MessageBoxButton.OK, MessageBoxImage.Information);

            OrderPlacedSuccessfully?.Invoke(); // Сообщаем, что нужно вернуться на главную
        }

       
        public event PropertyChangedEventHandler? PropertyChanged;
        protected void OnPropertyChanged([CallerMemberName] string? name = null)
            => PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
    }
}