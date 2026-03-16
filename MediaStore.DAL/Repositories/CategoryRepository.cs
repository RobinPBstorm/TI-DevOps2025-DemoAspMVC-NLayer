using MediaStore.DAL.Database;
using MediaStore.DAL.Entities;
using MediaStore.DAL.Repositories.Interfaces;

namespace MediaStore.DAL.Repositories
{
	public class CategoryRepository : ICategoryRepository
	{
		private readonly StoreContext _dbContext;

		public CategoryRepository(StoreContext dbContext)
		{
			_dbContext = dbContext;
		}
		public CategoryEntity Create(CategoryEntity entity)
		{
			throw new NotImplementedException();
		}

		public bool Delete(int id)
		{
			throw new NotImplementedException();
		}

		public List<CategoryEntity> GetAll()
		{
			return _dbContext
				.Categories
				.ToList();
		}

		public CategoryEntity? GetById(int id)
		{
			return _dbContext
				.Categories
				.SingleOrDefault(c => c.Id == id);
		}

		public bool Update(CategoryEntity entity)
		{
			throw new NotImplementedException();
		}
	}
}
