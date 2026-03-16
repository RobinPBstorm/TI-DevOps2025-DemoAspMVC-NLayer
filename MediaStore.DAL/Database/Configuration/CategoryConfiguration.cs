using MediaStore.DAL.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace MediaStore.DAL.Database.Configuration
{
	public class CategoryConfiguration : IEntityTypeConfiguration<CategoryEntity>
	{
		public void Configure(EntityTypeBuilder<CategoryEntity> builder)
		{
			builder.ToTable("Category").HasKey(c => c.Id);

			builder.Property(c => c.Id).ValueGeneratedOnAdd();

			builder.Property(c => c.Name).IsRequired().HasMaxLength(50);

			builder.HasIndex(c => c.Name).IsUnique();

			builder.HasMany(c => c.Products)
				.WithOne(p => p.Category)
				.HasForeignKey(p => p.CategoryId)
				.IsRequired();

			List<CategoryEntity> categories = new List<CategoryEntity>()
			{
				new CategoryEntity {Id = 1, Name = "Instrument à vent"},
				new CategoryEntity {Id = 2, Name = "Instrument à cordes"},
				new CategoryEntity {Id = 3, Name = "Instrument à percussion"},
			};

			builder.HasData(categories);
		}
	}
}
