using TeaHouse.Interfaces.DTO;
using TeaHouse.PL.MVVM;

namespace TeaHouse.PL.ViewModels
{
    public class OrderDetailsViewModel : BaseViewModel
    {
        public OrderDto Order { get; }

        public OrderDetailsViewModel(OrderDto order)
        {
            Order = order;
        }

        public string DeliveryInfo
        {
            get
            {
                if (Order.DeliveryType == "Delivery")
                    return $"Доставка: {Order.DeliveryAddress}";
                return $"Самовывоз: {Order.SalePointAddress}";
            }
        }
    }
}