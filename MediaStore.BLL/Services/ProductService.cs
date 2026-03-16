using MediaStore.BLL.DTO;
using MediaStore.BLL.Mappers;
using MediaStore.BLL.Models;
using MediaStore.BLL.Services.Interfaces;
using MediaStore.DAL.Repositories.Interfaces;

namespace MediaStore.BLL.Services
{
	public class ProductService : IProductService
	{
		private readonly IProductRepository _repository;
		private readonly ICategoryService _categoryService;

		public ProductService(IProductRepository repository, ICategoryService categoryService)
		{
			_repository = repository;
			_categoryService = categoryService;
		}
		public ProductDTO Create(ProductDTO dto)
		{
			return _repository
				.Create(dto.ToEntity())
				.ToDTO();
		}

		public bool Delete(int key)
		{
			ProductDTO? product = GetOneById(key);

			if (product is null)
			{
				return false;
			}

			return _repository
				.Delete(key);
		}

		public List<ProductDTO> GetAll()
		{
			throw new NotImplementedException();
		}

		public List<ProductDTO> GetByFilter(ProductFilterDTO filter)
		{

			// IQueryable représente une requête SQL en cours de construction.
			// À ce stade, aucune requête n'est encore envoyée à la base de données.
			// .Include(p => p.Category) prépare le JOIN SQL avec la table Category.
			IQueryable<ProductDTO> query = _repository
				.GetAll()
				.Select(p => p.ToDTO())
				.AsQueryable();

			// Pour chaque critère de filtre non-null, on ajoute un WHERE à la requête.
			// L'opérateur "?." évite un NullReferenceException si filter est null.

			// WHERE Name LIKE '%{filter.Name}%'
			if (filter?.Name != null)
				query = query.Where(p => p.Name.Contains(filter.Name));

			// WHERE Price >= {filter.MinPrice}
			if (filter?.MinPrice != null)
				query = query.Where(p => p.Price >= filter.MinPrice);

			// WHERE Price <= {filter.MaxPrice}
			if (filter?.MaxPrice != null)
				query = query.Where(p => p.Price <= filter.MaxPrice);

			// WHERE CategoryId = {filter.CategoryId}
			if (filter?.CategoryId != null)
				query = query.Where(p => p.CategoryId == filter.CategoryId);

			// .ToList() déclenche l'exécution du SQL final (avec tous les WHERE cumulés).
			// .Select() projette chaque entité Product en DTO avant matérialisation.
			return query.ToList();
		}

		public ProductDTO? GetOneById(int key)
		{
			ProductDTO? product = _repository
				.GetById(key)
				?.ToDTO();

			return product;
		}

		public bool Update(int id,ProductDTO dto)
		{
			if (GetOneById(id) is null)
			{
				return false;
			}

			if (_categoryService.GetOneById(dto.CategoryId) is null)
			{
				return false;
			}

			dto.Id = id;
			return _repository.Update(dto.ToEntity());
		}
	}
}
