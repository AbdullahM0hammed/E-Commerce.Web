using E_Commerce.Domain.Entities.OrderModule;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace E_Commerce.Persistence.Data.Configurations
{
    public class OrderConfiguration : IEntityTypeConfiguration<Order>
    {
        public void Configure(EntityTypeBuilder<Order> builder)
        {
            builder.Property( X => X.SubTotal).HasPrecision( 8,  2);
            builder.OwnsOne( X => X.Address, OEntity =>
            {
                OEntity.Property( X => X.FirstName).HasMaxLength(maxLength: 50);
                OEntity.Property( X => X.LastName).HasMaxLength(maxLength: 50);
                OEntity.Property( X => X.City).HasMaxLength(maxLength: 50);
                OEntity.Property( X => X.Country).HasMaxLength(maxLength: 50);
                OEntity.Property( X => X.Street).HasMaxLength(maxLength: 50);
            });
            builder.HasMany(X=>X.OrderItems).WithOne().OnDelete(DeleteBehavior.Cascade);
        }
    }
}
