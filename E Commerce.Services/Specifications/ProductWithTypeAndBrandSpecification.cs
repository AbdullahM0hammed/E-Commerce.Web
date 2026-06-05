using E_Commerce.Domain.Entities.ProductModule;
using E_Commerce.Shared;

namespace E_Commerce.Services.Specifications
{
    internal class ProductWithTypeAndBrandSpecification : BaseSpecifications<Product, int>
    {
        // Get Product By Id
        public ProductWithTypeAndBrandSpecification(int id)
            : base( P => P.Id == id)
        {
            AddInclude( P => P.ProductType);
            AddInclude( P => P.ProductBrand);
        }

        // Get All Products
        public ProductWithTypeAndBrandSpecification(ProductQueryParams productQueryParams)
            : base( ProductSpecificationsHelper.GetProductCriteria(productQueryParams))
        {
            AddInclude(includeExp: P => P.ProductType);
            AddInclude(includeExp: P => P.ProductBrand);

            switch (productQueryParams.Sort)
            {
                case ProductSortingOptions.NameAsc:
                    AddOrderBy(orderByExp: P => P.Name);
                    break;
                case ProductSortingOptions.NameDesc:
                    AddOrderByDescending( P => P.Name);
                    break;
                case ProductSortingOptions.PriceAsc:
                    AddOrderBy(orderByExp: P => P.Price);
                    break;
                case ProductSortingOptions.PriceDesc:
                    AddOrderByDescending( P => P.Price);
                    break;
                default:
                    AddOrderBy(orderByExp: X => X.Id);
                    break;
            }

            ApplyPagination(pageSize: productQueryParams.PageSize, pageIndex: productQueryParams.PageIndex);
        }
    }
}