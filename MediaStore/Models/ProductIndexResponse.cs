namespace MediaStore.Models
{
	public record ProductIndexResponse(
		int Id,
		string Name,
		int Price,
		string CategoryName
	);
}
