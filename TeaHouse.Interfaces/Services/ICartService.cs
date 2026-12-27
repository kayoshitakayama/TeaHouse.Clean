using System.Collections.ObjectModel;
using TeaHouse.Interfaces.DTO;

namespace TeaHouse.Interfaces.Services
{
    public interface ICartService
    {
        ObservableCollection<CartItemDto> Cart { get; }
        int GetQuantityInCart(int productId);
        void AddToCart(ProductDto product);
        void RemoveOneFromCart(CartItemDto item);
        void RemoveAllFromCart(CartItemDto item);
        void Clear();
        void UpdateTotals();
    }
}