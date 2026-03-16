using MediaStore.BLL.Mapper;
using MediaStore.BLL.Models;
using MediaStore.BLL.Services.Interfaces;
using MediaStore.DAL.Repositories.Interfaces;

namespace MediaStore.BLL.Services
{
	public class CategoryService : ICategoryService
	{
		private readonly ICategoryRepository _repository;

		public CategoryService(ICategoryRepository repository)
		{
			_repository = repository;
		}
		public CategoryDTO Create(CategoryDTO entity)
		{
			throw new NotImplementedException();
		}

		public bool Delete(int key)
		{
			throw new NotImplementedException();
		}

		public List<CategoryDTO> GetAll()
		{
			return _repository
				.GetAll()
				.Select(c => c.ToDTO())
				.ToList();
		}

		public CategoryDTO? GetOneById(int key)
		{
			return _repository
				.GetById(key)
				?.ToDTO();
		}

		public bool Update(int key,CategoryDTO dto)
		{
			throw new NotImplementedException();
		}
	}
}
