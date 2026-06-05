using E_Commerce.Domain.Entities.OrderModule;

namespace E_Commerce.Services.Specifications
{
    internal class OrderWithItemsAndDeliveryMethodSpecification
        : BaseSpecifications<Order, Guid>
    {
        public OrderWithItemsAndDeliveryMethodSpecification(Guid id)
            : base(order => order.Id == id)
        {
            AddInclude(order => order.DeliveryMethod);
            AddInclude(order => order.OrderItems);
        }

        public OrderWithItemsAndDeliveryMethodSpecification(string userEmail)
            : base(order => order.UserEmail == userEmail)
        {
            AddInclude(order => order.DeliveryMethod);
            AddInclude(order => order.OrderItems);
        }
    }
}