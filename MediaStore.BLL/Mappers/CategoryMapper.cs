using MediaStore.BLL.Models;
using MediaStore.DAL.Entities;

namespace MediaStore.BLL.Mapper
{
	public static class CategoryMapper
	{
		public static CategoryDTO ToDTO(this CategoryEntity entity)
		{
			return new CategoryDTO
			{
				Id = entity.Id,
				Name = entity.Name,
			};
		}

		public static CategoryEntity ToEntity(this CategoryDTO dto)
		{
			return new CategoryEntity
			{
				Id = dto.Id,
				Name = dto.Name,
			};
		}
	}
}
