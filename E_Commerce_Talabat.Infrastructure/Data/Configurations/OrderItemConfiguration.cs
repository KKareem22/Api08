using E_Commerce_Talabat.Domain.Entites.Orders;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace E_Commerce_Talabat.Infrastructure.Data.Configurations
{
    internal class OrderItemConfiguration : IEntityTypeConfiguration<OrderItem>
    {
        public void Configure(EntityTypeBuilder<OrderItem> builder)
        {
            builder.Property(x => x.Price).HasColumnType("decimal(8,2)");
            builder.OwnsOne(x => x.Product, product =>
            {
                product.Property(x => x.PictureUrl).HasMaxLength(200);
                product.Property(x => x.ProductName).HasMaxLength(100);
            });
        }
    }
}
