using AutoMapper;
using E_Commerce.Domain.Contracts;
using E_Commerce.Domain.Entities.Basket_Module;
using E_Commerce.Domain.Entities.OrderModule;
using E_Commerce.Services.Specifications;
using E_Commerce.Services_Abstraction;
using E_Commerce.Shared.DTOs.BasketDTOs;
using Microsoft.Extensions.Configuration;
using Stripe;
using System.Reflection.Metadata;
using Product = E_Commerce.Domain.Entities.ProductModule.Product;

namespace E_Commerce.Services
{
    public class PaymentService : IPaymentService
    {
        private readonly IConfiguration _configuration;
        private readonly IBasketRepository _basketRepository;
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;

        public PaymentService(
            IConfiguration configuration,
            IBasketRepository basketRepository,
            IUnitOfWork unitOfWork,
            IMapper mapper)
        {
            _configuration = configuration;
            _basketRepository = basketRepository;
            _unitOfWork = unitOfWork;
            _mapper = mapper;
        }

        public async Task<BasketDTO> CreateOrUpdatePaymentIntentAsync(string basketId)
        {
            // [0] Set up Stripe key
            SetupStripeKey();

            // [1] Get Basket
            var basket = await GetBasketAsync(basketId);

            // [2] Validate items prices from DB
            await ValidateItemsPricesAsync(basket);

            // [3] Validate & set shipping price
            await ValidateShippingPriceAsync(basket);

            // [4] Calculate total amount in cents
            var amount = CalculateAmount(basket);

            // [5] Create or Update PaymentIntent
            await CreateOrUpdatePaymentIntentAsync(basket, amount);

            // [6] Save updated Basket
            await _basketRepository.CreateOrUpdateBasketAsync(basket);

            // [7] Map & return
            return _mapper.Map<BasketDTO>(basket);
        }

        // ──────────────────────────────────────────
        // Helper Methods
        // ──────────────────────────────────────────

        private void SetupStripeKey()
        {
            StripeConfiguration.ApiKey = _configuration
                .GetSection("StripeSettings")["SecretKey"];
        }

        private async Task<CustomerBasket> GetBasketAsync(string basketId)
        {
            return await _basketRepository.GetBasketAsync(basketId)
                ?? throw new Exception($"Basket With Id {basketId} Not Found");
        }

        private async Task ValidateItemsPricesAsync(CustomerBasket basket)
        {
            foreach (var item in basket.Items)
            {
                var product = await _unitOfWork.GetRepository<Product, int>()
                    .GetByIdAsync(id: item.Id)
                    ?? throw new Exception($"Product With Id {item.Id} Not Found");

                item.Price = product.Price;
            }
        }

        private async Task ValidateShippingPriceAsync(CustomerBasket basket)
        {
            if (!basket.DeliveryMethodId.HasValue)
                throw new Exception("No Delivery Method Selected");

            var deliveryMethod = await _unitOfWork.GetRepository<DeliveryMethod, int>()
                .GetByIdAsync(id: basket.DeliveryMethodId.Value)
                ?? throw new Exception(
                    $"Delivery Method With Id {basket.DeliveryMethodId.Value} Not Found");

            basket.ShippingPrice = deliveryMethod.Price;
        }

        private static long CalculateAmount(CustomerBasket basket)
        {
            // Stripe amount must be in cents
            var subTotal = basket.Items.Sum(i => i.Quantity * i.Price);
            var total = subTotal + basket.ShippingPrice;

            return (long)(total * 100);
        }

        private  async Task CreateOrUpdatePaymentIntentAsync(CustomerBasket basket, long amount)
        {
            var stripeService = new PaymentIntentService();

            if (string.IsNullOrWhiteSpace(basket.PaymentIntentId))
            {
                await CreatePaymentIntentAsync(basket, amount, stripeService);
            }
            else
            {
                await UpdatePaymentIntentAsync(basket, amount, stripeService);
            }
        }

        private static async Task CreatePaymentIntentAsync(
            CustomerBasket basket,
            long amount,
            PaymentIntentService stripeService)
        {
            var options = new PaymentIntentCreateOptions()
            {
                Amount = amount,
                Currency = "usd",
                PaymentMethodTypes = ["card"]
            };

            var paymentIntent = await stripeService.CreateAsync(options);

            basket.PaymentIntentId = paymentIntent.Id;
            basket.ClientSecret = paymentIntent.ClientSecret;
        }

        private static async Task UpdatePaymentIntentAsync(
            CustomerBasket basket,
            long amount,
            PaymentIntentService stripeService)
        {
            var options = new PaymentIntentUpdateOptions()
            {
                Amount = amount
            };

            try
            {
                var paymentIntent = await stripeService.UpdateAsync(
                    basket.PaymentIntentId,
                    options);

                basket.PaymentIntentId = paymentIntent.Id;
                basket.ClientSecret = paymentIntent.ClientSecret;
            }
            catch (StripeException ex) when (ex.StripeError?.Code == "resource_missing")
            {
                // PaymentIntent exists in Redis but not in Stripe
                // So create a new PaymentIntent instead of throwing 500
                basket.PaymentIntentId = null;
                basket.ClientSecret = null;

                await CreatePaymentIntentAsync(basket, amount, stripeService);
            }
        }

        public async Task UpdateToPaymentdAsync(string json, string signatureHeader)
        {
            string? endpointSecret = _configuration
                .GetSection("StripeSettings")["WebhookSecret"];

            if (string.IsNullOrWhiteSpace(endpointSecret))
                throw new InvalidOperationException("Stripe WebhookSecret is not configured.");

            var stripeEvent = EventUtility.ConstructEvent(json,signatureHeader,endpointSecret,throwOnApiVersionMismatch: false);

            if (stripeEvent.Data.Object is not PaymentIntent paymentIntent)
                return;

            if (stripeEvent.Type == EventTypes.PaymentIntentSucceeded)
            {
                await UpdatePaymentStatusReceivedAsync(paymentIntent.Id);
            }
            else if (stripeEvent.Type == EventTypes.PaymentIntentPaymentFailed)
            {
                await UpdatePaymentStatusFailedAsync(paymentIntent.Id);
            }
            else
            {
                Console.WriteLine("Unhandled event type: {0}", stripeEvent.Type);
            }
        }
        private async Task UpdatePaymentStatusFailedAsync(string paymentIntentId)
        {
            var orderRepo = _unitOfWork.GetRepository<Order, Guid>();

            var order = await orderRepo.GetByIdAsync(
                new OrderWithPaymentIntentIdSpecifications(paymentIntentId));

            if (order is not null)
            {
                order.OrderStatus = OrderStatus.PaymentFailed;

                orderRepo.Update(order);

                await _unitOfWork.SaveChangesAsync();
            }
        }
        private async Task UpdatePaymentStatusReceivedAsync(string paymentIntentId)
        {
            var orderRepo = _unitOfWork.GetRepository<Order, Guid>();

            var order = await orderRepo.GetByIdAsync(
                new OrderWithPaymentIntentIdSpecifications(paymentIntentId));

            if (order is not null)
            {
                order.OrderStatus = OrderStatus .PaymentRecevied;

                orderRepo.Update(order);

                await _unitOfWork.SaveChangesAsync();
            }
        }
    }
}