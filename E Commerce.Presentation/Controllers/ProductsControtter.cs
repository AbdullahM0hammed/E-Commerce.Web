using E_Commerce.Presentation.Attributes;
using E_Commerce.Services_Abstraction;
using E_Commerce.Shared;
using E_Commerce.Shared.DTOs.ProductDTOs;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace E_Commerce.Presentation.Controllers
{
    [ApiController]
    [Route(template: "api/[controller]")]
    public class ProductsController : ApiBaseController
    {
        private readonly IProductService _productService;
        public ProductsController(IProductService productService)
        {
            _productService = productService;
        }
        // GetAllProducts
        //[Authorize]
        [HttpGet]
        [RedisCache]
        // GET : BaseUrl/api/Products
        public async Task<ActionResult<PaginatedResult<ProductDTO>>> 
            GetAllProduct([FromQuery] ProductQueryParams queryParams)
        {
            var Products = await _productService.GetAllProductsAsync(queryParams);
            return Ok(Products);
        }
        // GetProductById
        [HttpGet(template: "{id}")]
        // GET : BaseUrl/api/Products/1
        public async Task<ActionResult<ProductDTO>> GetProduct(int id)
        {
            var Result = await _productService.GetProductByIdAsync(id);
            return HandleResult<ProductDTO>(result: Result);
        }
        // GetAllProductTypes
        // GET : BaseUrl/api/Products/types
        [HttpGet(template: "types")]
        public async Task<ActionResult<IEnumerable<TypeDTO>>> GetAllTypes()
        {
            var Types = await _productService.GetAllTypesAsync();
            return Ok(value: Types);
        }
        // GetAllProductBrands
        [HttpGet(template: "brands")]
        // GET : BaseUrl/api/Products/brands
        public async Task<ActionResult<IEnumerable<BrandDTO>>> GetAllBrands()
        {
            var Brands = await _productService.GetAllBrandsAsync();
            return Ok(value: Brands);
        }
    }
}
