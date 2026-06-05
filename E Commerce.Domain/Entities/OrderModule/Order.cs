using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace E_Commerce.Domain.Entities.OrderModule
{
    public class Order : BaseEntity<Guid>
    {
        public Order(string userEmail, OrderAddress address, ICollection<OrderItem> items
            , DeliveryMethod deliveryMethod,decimal subTotal,string paymentIntentId)
        {
            Id= Guid.NewGuid();
            UserEmail = userEmail;
            Address = address;
            OrderItems = items;
            DeliveryMethod = deliveryMethod;
            SubTotal = subTotal;
            PaymentIntentId = paymentIntentId;
        }
        public Order()
        {
        }
        public string UserEmail { get; set; } = default!;
        public DateTimeOffset OrderDate { get; set; } = DateTimeOffset.Now;
        public OrderStatus OrderStatus { get; set; } = OrderStatus.Pending;
        public OrderAddress Address { get; set; } = default!;
        public DeliveryMethod DeliveryMethod { get; set; } = default!;
        public int DeliveryMethodId { get; set; } // FK
        public ICollection<OrderItem> OrderItems { get; set; } = [];
        public decimal SubTotal { get; set; } // Total Price Of Items

        // public decimal Total { get; set; } // SubTotal + DeliveryMethod.Price
        public string PaymentIntentId { get; set; } = default!;

        public decimal GetTotal() => SubTotal + DeliveryMethod.Price;
    }
}
