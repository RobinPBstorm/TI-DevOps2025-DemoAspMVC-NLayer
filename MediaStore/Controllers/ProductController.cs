using MediaStore.BLL.Models;
using MediaStore.BLL.Services;
using MediaStore.BLL.Services.Interfaces;
using MediaStore.Models;
using MediaStore.Models.Mappers;
using Microsoft.AspNetCore.Mvc;
using System.Diagnostics;

namespace MediaStore.Controllers
{
	public class ProductController : Controller
	{
		private readonly IProductService _service;
		private readonly ICategoryService _categorService;

		public ProductController(IProductService service, ICategoryService categorService)
		{
			_service = service;
			_categorService = categorService;
		}

		public IActionResult Index([FromQuery] ProductFilterRequest? filter = null)
		{
			List<ProductIndexResponse> dtos = _service
				.GetByFilter(filter.ToDTO())
				.Select(p => p.ToResponse())
				.ToList();

			List<CategoryResponse> categories = _categorService
				.GetAll()
				.Select(c => c.ToResponse())
				.ToList();

			ViewBag.Categories = categories;

			return View(dtos);
		}

		public IActionResult Details([FromRoute] int id)
		{
			ProductDetailsResponse? product = _service
				.GetOneById(id)
				?.ToDetailsResponse();

			if (product == null)
			{
				return View("Error", new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
			}

			return View(product);
		}

		public IActionResult Create()
		{
			// Récupère toutes les catégories converties en DTOs légers
			List<CategoryResponse> categories = _categorService
				.GetAll()
				.Select(c => c.ToResponse())
				.ToList();

			// Rend la liste accessible dans la vue via @ViewBag.Categories
			ViewBag.Categories = categories;

			// Passe un ProductRequest vide pour initialiser le formulaire
			return View(new ProductRequest());
		}

		[HttpPost]
		public IActionResult Create([FromForm] ProductRequest request)
		{
			// ModelState.IsValid est false si une règle de Data Annotation est violée
			// (Required, MaxLength, Range…). On réaffiche le formulaire avec les erreurs.
			if (!ModelState.IsValid)
			{
				// On doit recharger les catégories car ViewBag ne persiste pas entre requêtes
				List<CategoryResponse> categories = _categorService
					.GetAll()
					.Select(c => c.ToResponse())
					.ToList();

				ViewBag.Categories = categories;
				return View(request);
			}

			// Vérification supplémentaire : la catégorie choisie existe-t-elle vraiment en base ?
			// Sécurité contre une manipulation manuelle de la requête HTTP (valeur d'Id invalide).
			if (_categorService.GetOneById(request.CategoryId) is null)
			{
				return View("Error");
			}

			_service.Create(request.ToDTO());

			return RedirectToAction("Index");
		}

		public IActionResult Edit([FromRoute] int id)
		{
			ProductRequest? product = _service
				.GetOneById(id)
				?.ToProductRequest();

			if (product == null)
			{
				return View("Error");
			}

			List<CategoryResponse> categories = _categorService
				.GetAll()
				.Select(c => c.ToResponse())
				.ToList();

			ViewBag.Categories = categories;

			ViewBag.Id = id;

			return View(product);
		}

		[HttpPost]
		public IActionResult Edit([FromRoute] int id, [FromForm] ProductRequest request)
		{
			if (!ModelState.IsValid)
			{
				List<CategoryResponse> categories = _categorService
					.GetAll()
					.Select(c => c.ToResponse())
					.ToList();

				ViewBag.Categories = categories;
				ViewBag.Id = id;
				return View(request);
			}

			if (!_service.Update(id, request.ToDTO())) {
				return View("Error");
			}

			return RedirectToAction("Index");
		}

		/// <summary>
		/// Action correspondant à la route POST /Product/Delete/{id}.
		/// Supprime un produit de la base de données.
		/// 
		/// [HttpPost] : la suppression doit toujours passer par un POST (jamais un GET)
		/// pour éviter qu'un simple lien ou une image puisse déclencher une suppression
		/// (protection CSRF de base).
		/// </summary>
		/// <param name="id">Identifiant du produit à supprimer, extrait de l'URL</param>
		[HttpPost]
		public IActionResult Delete([FromRoute] int id)
		{
			if(!_service.Delete(id))
			{
				return View("Error");
			}

			return RedirectToAction("Index");
		}
	}
}
