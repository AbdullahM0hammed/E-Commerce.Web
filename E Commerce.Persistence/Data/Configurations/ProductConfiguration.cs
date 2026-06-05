using E_Commerce.Domain.Entities.ProductModule;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace E_Commerce.Persistence.Data.Configurations
{
    public class ProductConfiguration : IEntityTypeConfiguration<Product>
    {
        public void Configure(EntityTypeBuilder<Product> builder)
        {
            /*
Product Entity
Name : nvarchar(100)
Description : nvarchar(500)
PictureUrl : nvarchar(200)
Price : decimal(18,2)
BrandId : Foreign key for Product Brand
TypeId :  Foreign key for Type Brand
             */
            builder.Property(p => p.Name)
                .HasMaxLength(100);
            builder.Property(p => p.Description)
                .HasMaxLength(500);
            builder.Property(p => p.PictureUrl)
                .HasMaxLength(200);
            builder.Property(p=>p.Price)
                .HasPrecision(18,2);

            #region keys
            builder.HasOne(X=>X.ProductBrand)
                .WithMany()
                .HasForeignKey(X=>X.BrandId);
            builder.HasOne(X=>X.ProductType)
                .WithMany()
                .HasForeignKey(X=>X.TypeId);
            #endregion
        }
    }
}
