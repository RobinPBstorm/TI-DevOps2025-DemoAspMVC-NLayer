using MediaStore.BLL.DTO;
using MediaStore.BLL.Models;

namespace MediaStore.Models.Mappers
{
	public static class ProductMapper
	{
		public static ProductIndexResponse ToResponse(this ProductDTO dto)
		{
			return new ProductIndexResponse(
				dto.Id,
				dto.Name,
				dto.Price,
				dto.Category.Name
			);
		}

		public static ProductDetailsResponse ToDetailsResponse(this ProductDTO dto)
		{
			return new ProductDetailsResponse(
				dto.Id,
				dto.Name,
				dto.Description,
				dto.Price,
				dto.Category.Name
			);
		}

		public static ProductFilterDTO ToDTO(this ProductFilterRequest request)
		{
			return new ProductFilterDTO
			{
				CategoryId = request.CategoryId,
				Name = request.Name,
				MinPrice = request.MinPrice,
				MaxPrice = request.MaxPrice,
			};
		}

		public static ProductDTO ToDTO(this ProductRequest request)
		{
			return new ProductDTO
			{
				Name = request.Name,
				Description = request.Description,
				Price = request.Price,
				CategoryId = request.CategoryId,
			};
		}

		public static ProductRequest ToProductRequest(this ProductDTO dto)
		{
			return new ProductRequest
			{
				Name = dto.Name,
				Description = dto.Description,
				Price = dto.Price,
				CategoryId = dto.CategoryId,
			};
		}
	}
}
