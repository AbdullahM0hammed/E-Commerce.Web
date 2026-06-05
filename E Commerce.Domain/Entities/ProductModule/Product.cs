using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace E_Commerce.Domain.Entities.ProductModule
{
    public class Product : BaseEntity<int>
    {
        /*
Name (string): The name or title of the product
Description (string): Detailed information about the product
PictureUrl (string): URL of the product image
Price (decimal): The cost of the product
         */
        public string Name { get; set; }=default!;
        public string Description { get; set; }=default!;
        public string PictureUrl { get; set; }=default!;
        public decimal Price { get; set; }

        #region Relations
        public int BrandId { get; set; }
        public ProductBrand ProductBrand { get; set; } = default!;

        public int TypeId { get; set; }
        public ProductType ProductType { get; set; } = default!;
        #endregion
    }
}
