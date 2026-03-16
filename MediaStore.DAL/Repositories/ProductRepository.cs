using MediaStore.DAL.Database;
using MediaStore.DAL.Entities;
using MediaStore.DAL.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace MediaStore.DAL.Repositories
{
	public class ProductRepository : IProductRepository
	{
		private readonly StoreContext _dbContext;

		public ProductRepository(StoreContext dbContext)
		{
			_dbContext = dbContext;
		}

		public ProductEntity Create(ProductEntity entity)
		{
			ProductEntity product = _dbContext
				.Products
				.Add(entity)
				.Entity;

			_dbContext.SaveChanges();

			return product;
		}

		public bool Delete(int id)
		{
			ProductEntity entity = _dbContext
				.Products
				.Single(p => p.Id == id);

			_dbContext.Products.Remove(entity);

			_dbContext.SaveChanges();

			return true;
		}

		public List<ProductEntity> GetAll()
		{
			return _dbContext
				.Products
				.Include(p => p.Category)
				.ToList();
		}

		public ProductEntity? GetById(int id)
		{
			return _dbContext
				.Products
				.Include(p => p.Category)
				.SingleOrDefault(p => p.Id == id);
		}

		public bool Update(ProductEntity entity)
		{
			ProductEntity product = GetById(entity.Id);

			product.Name = entity.Name;
			product.Description = entity.Description;
			product.CategoryId = entity.CategoryId;
			product.Price = entity.Price;

			_dbContext.SaveChanges ();

			return true;
		}
	}
}
