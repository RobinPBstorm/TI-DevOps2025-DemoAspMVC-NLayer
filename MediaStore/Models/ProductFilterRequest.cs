namespace MediaStore.Models
{
	public record ProductFilterRequest(
		string? Name,
		int? MinPrice,
		int? MaxPrice,
		int? CategoryId
	);
}
