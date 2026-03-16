using System.ComponentModel;
using System.ComponentModel.DataAnnotations;

namespace MediaStore.Models
{
	public class ProductRequest
	{
		[Required(ErrorMessage = "Remplis ce champ petit con")]
		[MaxLength(50, ErrorMessage = "Max 50 char")]
		public string Name { get; set; } = null!;

		[MaxLength(500, ErrorMessage = "Max 500 char")]
		public string? Description { get; set; }

		[Required(ErrorMessage = "Champ requis")]
		[Range(0, int.MaxValue, ErrorMessage = "Min 0")]
		public int Price { get; set; }

		[Required(ErrorMessage = "Champ requis")]
		[DisplayName("Category")]
		public int CategoryId { get; set; }
	}
}
