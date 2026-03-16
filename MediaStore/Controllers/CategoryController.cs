using MediaStore.BLL.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace MediaStore.Controllers
{
	public class CategoryController : Controller
	{
		private readonly ICategoryService _service;

		public CategoryController(ICategoryService service)
		{
			_service = service;
		}

		public IActionResult Index()
		{
			return View();
		}
	}
}
