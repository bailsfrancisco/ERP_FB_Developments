using ERP.Domain.Entities.Catalog;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace ERP.Infrastructure.EntitiesProfile
{
    public class ProductEntityProfile : IEntityTypeConfiguration<Product>
    {
        public void Configure(EntityTypeBuilder<Product> builder)
        {
            builder.Property(x => x.ConcurrencyToken).IsConcurrencyToken();

            builder.Property(x => x.Name).HasMaxLength(ConstantConfiguration.Name);
            builder.Property(x => x.Barcode).HasMaxLength(ConstantConfiguration.Code);
            builder.Property(x => x.Description).HasMaxLength(ConstantConfiguration.Description);
        }
    }
}
