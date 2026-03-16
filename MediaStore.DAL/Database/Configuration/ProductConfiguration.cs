using MediaStore.DAL.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace MediaStore.DAL.Database.Configuration
{
	public class ProductConfiguration: IEntityTypeConfiguration<ProductEntity>
	{
		
	public void Configure(EntityTypeBuilder<ProductEntity> builder)
		{
			builder.ToTable("Product", p => p.HasCheckConstraint("CK_PRODUCT_PRICE", "PRICE >= 0"))
				.HasKey(p => p.Id);

			builder.Property(p => p.Id).ValueGeneratedOnAdd();

			builder.Property(p => p.Name).IsRequired().HasMaxLength(50);

			builder.Property(p => p.Description).HasMaxLength(500);

			builder.Property(p => p.Price).IsRequired();

			builder.HasIndex(p => p.Name).IsUnique();

			builder.HasOne(p => p.Category)
					.WithMany(c => c.Products)
					.HasForeignKey(p => p.CategoryId)
					.IsRequired();

			List<ProductEntity> products = new List<ProductEntity>()
			{
				new ProductEntity
				{
					Id = 1,
					Name = "Bass Fender",
					Description = "Super bass fender",
					Price = 140000,
					CategoryId = 2,
				},
				new ProductEntity
				{
					Id = 2,
					Name = "Saxophone Yanagisawa",
					Description = "Super saxo de compet",
					Price = 300000,
					CategoryId = 1,
				},
				new ProductEntity
				{
					Id = 3,
					Name = "Batterie Yamaha",
					Description = "Super batterie",
					Price = 250000,
					CategoryId = 3,
				},
			};

			builder.HasData(products);
		}
	}
}
