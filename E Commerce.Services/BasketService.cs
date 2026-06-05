using AutoMapper;
using E_Commerce.Domain.Contracts;
using E_Commerce.Domain.Entities.Basket_Module;
using E_Commerce.Services.Exceptions;
using E_Commerce.Services_Abstraction;
using E_Commerce.Shared.DTOs.BasketDTOs;

namespace E_Commerce.Services
{
    public class BasketService : IBasketService
    {
        private readonly IBasketRepository _basketRepository;
        private readonly IMapper _mapper;

        public BasketService(IBasketRepository basketRepository, IMapper mapper)
        {
            _basketRepository = basketRepository;
            _mapper = mapper;
        }

        public async Task<BasketDTO> CreateOrUpdateBasketAsync(BasketDTO basket)
        {
            var CustomerBasket = _mapper.Map<BasketDTO, CustomerBasket>(source: basket);
            var CreatedOrUpdatedBasket = await _basketRepository.CreateOrUpdateBasketAsync(basket: CustomerBasket);
            return _mapper.Map<CustomerBasket, BasketDTO>(source: CreatedOrUpdatedBasket!);
        }

        public async Task<bool> DeleteBasketAsync(string id)
            => await _basketRepository.DeleteBasketAsync(basketId: id);

        public async Task<BasketDTO> GetBasketAsync(string id)
        {
            var Basket = await _basketRepository.GetBasketAsync(basketId: id);

            return Basket is null ? throw new BasketNotFoundException(Id: id) : _mapper.Map<CustomerBasket, BasketDTO>(source: Basket!);
        }
    }
}
/*
 public class BasketService : IBasketService
{
    private readonly IBasketRepository _basketRepository;
    private readonly BasketMapper _mapper = new();

    public BasketService(IBasketRepository basketRepository)
    {
        _basketRepository = basketRepository;
    }

    public async Task<BasketDTO> CreateOrUpdateBasketAsync(BasketDTO basket)
    {
        var customerBasket = _mapper.ToEntity(basket);
        var result = await _basketRepository.CreateOrUpdateBasketAsync(basket: customerBasket);
        return _mapper.ToDTO(result!);
    }

    public async Task<bool> DeleteBasketAsync(string id)
        => await _basketRepository.DeleteBasketAsync(basketId: id);

    public async Task<BasketDTO> GetBasketAsync(string id)
    {
        var basket = await _basketRepository.GetBasketAsync(basketId: id);
        return _mapper.ToDTO(basket!);
    }
}
 */