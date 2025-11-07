using CinemaProject.Models;
using CinemaProject.Repositories;
using CinemaProject.Repositories.IRepository;
using Microsoft.AspNetCore.Mvc;

namespace MoviesDashboard.Areas.Admin.Controllers
{
    [Area("Admin")]
    public class CategoryController : Controller
    {
        private readonly IRepository<Category> _categoryRepo;
        private const int PageSize = 8;

        public CategoryController(IRepository<Category> categoryRepo)
        {
            _categoryRepo = categoryRepo;
        }

        public async Task<IActionResult> Index(int currentPage = 1, CancellationToken cancellationToken = default)
        {
            var categories = await _categoryRepo.GetAsync(tracked: false, cancellationToken: cancellationToken);
            var totalCategories = categories.Count();
            var totalPages = (int)Math.Ceiling(totalCategories / (double)PageSize);

            var paginated = categories
                .OrderByDescending(c => c.Id)
                .Skip((currentPage - 1) * PageSize)
                .Take(PageSize)
                .ToList();

            ViewData["CurrentPage"] = currentPage;
            ViewData["TotalPages"] = totalPages;

            return View(paginated);
        }

        [HttpGet]
        public IActionResult Create()
        {
            return View(new Category());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Category category, CancellationToken cancellationToken)
        {
            if (!ModelState.IsValid)
                return View(category);

            await _categoryRepo.AddAsync(category, cancellationToken);
            await _categoryRepo.CommitAsync(cancellationToken);

            return RedirectToAction(nameof(Index));
        }

        [HttpGet]
        public async Task<IActionResult> Edit(int id, CancellationToken cancellationToken)
        {
            var category = await _categoryRepo.GetOneAsync(c => c.Id == id, tracked: true, cancellationToken: cancellationToken);
            if (category == null)
                return NotFound();

            return View(category);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(Category category, CancellationToken cancellationToken)
        {
            if (!ModelState.IsValid)
                return View(category);

            var existing = await _categoryRepo.GetOneAsync(c => c.Id == category.Id, tracked: false, cancellationToken: cancellationToken);
            if (existing == null)
                return NotFound();

            _categoryRepo.Update(category);
            await _categoryRepo.CommitAsync(cancellationToken);

            return RedirectToAction(nameof(Index));
        }

        [HttpGet]
        public async Task<IActionResult> Delete(int id, CancellationToken cancellationToken)
        {
            var category = await _categoryRepo.GetOneAsync(c => c.Id == id, tracked: true, cancellationToken: cancellationToken);
            if (category == null)
                return NotFound();

            _categoryRepo.Delete(category);
            await _categoryRepo.CommitAsync(cancellationToken);

            return RedirectToAction(nameof(Index));
        }
    }
}
