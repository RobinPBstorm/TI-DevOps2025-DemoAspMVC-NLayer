namespace MediaStore.Models
{
	public record ProductDetailsResponse(
		int Id,
		string Name,
		string? Description,
		int Price,
		string CategoryName
	);
}
