using MediaStore.DAL.Entities;
using Microsoft.EntityFrameworkCore;

namespace MediaStore.DAL.Database
{
	public class StoreContext: DbContext
	{

		public DbSet<ProductEntity> Products => Set<ProductEntity>();

		public DbSet<CategoryEntity> Categories => Set<CategoryEntity>();

		public StoreContext(DbContextOptions<StoreContext> options) : base(options) { }

		protected override void OnModelCreating(ModelBuilder modelBuilder)
		{
			// Découverte et application automatique de toutes les configurations
			// définies dans les classes *Configuration de ce projet.
			modelBuilder.ApplyConfigurationsFromAssembly(typeof(StoreContext).Assembly);
		}
	}
}
