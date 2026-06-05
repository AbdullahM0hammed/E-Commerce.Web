using E_Commerce.Domain.Entities.OrderModule;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace E_Commerce.Persistence.Data.Configurations
{
    public class OrderItemConfiguration : IEntityTypeConfiguration<OrderItem>
    {
        public void Configure(EntityTypeBuilder<OrderItem> builder)
        {
            builder.Property( X => X.Price)
                   .HasPrecision(precision: 8, scale: 2);

            builder.OwnsOne(X => X.Product, buildAction: OEntity =>
            {
                OEntity.Property( X => X.ProductName).HasMaxLength(maxLength: 100);
                OEntity.Property( X => X.PictureUrl).HasMaxLength(maxLength: 200);
            });
        }
    }
}
