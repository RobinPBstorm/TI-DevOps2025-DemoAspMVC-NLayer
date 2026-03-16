using MediaStore.BLL.Models;

namespace MediaStore.Models.Mappers
{
	public static class CategoryMapper
	{
		public static CategoryResponse ToResponse(this CategoryDTO dto)
		{
			return new CategoryResponse(dto.Id, dto.Name);
		}
	}
}
