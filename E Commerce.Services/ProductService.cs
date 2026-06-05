using AutoMapper;
using E_Commerce.Domain.Contracts;
using E_Commerce.Domain.Entities.ProductModule;
using E_Commerce.Services.Exceptions;
using E_Commerce.Services.Specifications;
using E_Commerce.Services_Abstraction;
using E_Commerce.Shared;
using E_Commerce.Shared.Common;
using E_Commerce.Shared.DTOs.ProductDTOs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace E_Commerce.Services
{
    public class ProductService : IProductService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;

        public ProductService(IUnitOfWork unitOfWork, IMapper mapper)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
        }

        public async Task<IEnumerable<BrandDTO>> GetAllBrandsAsync()
        {
            var Brands = await _unitOfWork.GetRepository<ProductBrand, int>().GetAllAsync();
            return _mapper.Map<IEnumerable<BrandDTO>>(source: Brands);
        }

        public async Task<PaginatedResult<ProductDTO>> GetAllProductsAsync(ProductQueryParams queryParams)
        {
            var Spec = new ProductWithTypeAndBrandSpecification(queryParams);
            var Products = await _unitOfWork.GetRepository<Product, int>()
                                            .GetAllAsync( Spec);

            var DataToReturn = _mapper.Map<IEnumerable<ProductDTO>>( Products);
            var CountOfReturnedData = DataToReturn.Count();

            var CountSpec = new ProductCountSpecifications(queryParams);
            var CountOfAllProducts = await _unitOfWork.GetRepository<Product, int>()
                                                      .CountAsync( CountSpec);

            return new PaginatedResult<ProductDTO>(queryParams.PageIndex,CountOfReturnedData,CountOfAllProducts,DataToReturn);
        }

        public async Task<IEnumerable<TypeDTO>> GetAllTypesAsync()
        {
            var types = await _unitOfWork.GetRepository<ProductType, int>().GetAllAsync();
            return _mapper.Map<IEnumerable<TypeDTO>>(source: types);
        }

        public async Task<Result<ProductDTO>> GetProductByIdAsync(int id)
        {
            var Spec = new ProductWithTypeAndBrandSpecification(id);
            var Product = await _unitOfWork.GetRepository<Product, int>().GetByIdAsync(Spec);

            if (Product is null)
                return Error.NotFound("Product.NotFound",$"Product With Id {id} Is Not Found");
            return _mapper.Map<ProductDTO>(Product);
        }
    }
}
