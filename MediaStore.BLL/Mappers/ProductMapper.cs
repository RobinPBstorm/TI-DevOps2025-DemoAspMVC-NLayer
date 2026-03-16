using MediaStore.BLL.Models;
using MediaStore.BLL.Mapper;
using MediaStore.DAL.Entities;

namespace MediaStore.BLL.Mappers
{
	public static class ProductMapper
	{
		public static ProductDTO ToDTO (this ProductEntity entity)
		{
			return new ProductDTO
			{
				Id = entity.Id,
				Name = entity.Name,
				Description = entity.Description,
				Price = entity.Price,
				CategoryId = entity.CategoryId,
				Category = entity.Category?.ToDTO(),
			};
		}

		public static ProductEntity ToEntity(this ProductDTO dto)
		{
			return new ProductEntity
			{
				Id = dto.Id,
				Name = dto.Name,
				Description = dto.Description,
				Price = dto.Price,
				CategoryId = dto.CategoryId,
				Category = dto.Category?.ToEntity(),
			};
		}
	}
}
