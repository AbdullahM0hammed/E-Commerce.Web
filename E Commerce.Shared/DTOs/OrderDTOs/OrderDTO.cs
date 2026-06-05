namespace E_Commerce.Shared.DTOs.OrderDTOs
{
    public class OrderDTO
    {
        public string BasketId { get; set; } = default!;
        public int DeliveryMethodId { get; set; }
        public AddressDTO ShipToAddress { get; set; } = default!;
    }
}