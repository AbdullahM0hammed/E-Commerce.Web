using E_Commerce.Domain.Entities.OrderModule;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace E_Commerce.Persistence.Data.Configurations
{
    public class DeliveryMethodConfiguration : IEntityTypeConfiguration<DeliveryMethod>
    {
        public void Configure(EntityTypeBuilder<DeliveryMethod> builder)
        {
            builder.Property( X => X.Price)
                   .HasPrecision(precision: 8, scale: 2);

            builder.Property( X => X.ShortName).HasMaxLength(maxLength: 50);
            builder.Property( X => X.DeliveryTime).HasMaxLength(maxLength: 50);
            builder.Property( X => X.Description).HasMaxLength(maxLength: 100);
        }
    }
}
