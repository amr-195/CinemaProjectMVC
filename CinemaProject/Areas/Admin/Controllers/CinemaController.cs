using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using CinemaProject.Models;
using CinemaProject.Repositories.IRepository;

namespace CinemaProject.Areas.Admin.Controllers
{
    [Area("Admin")]
    public class CinemaController : Controller
    {
        private readonly IRepository<Cinema> _cinemaRepo;
        private const int PageSize = 8;

        public CinemaController(IRepository<Cinema> cinemaRepo)
        {
            _cinemaRepo = cinemaRepo;
        }

        public async Task<IActionResult> Index(int currentPage = 1, CancellationToken cancellationToken = default)
        {
            var cinemas = await _cinemaRepo.GetAsync(tracked: false, cancellationToken: cancellationToken);
            var totalCinemas = cinemas.Count();
            var totalPages = (int)Math.Ceiling(totalCinemas / (double)PageSize);

            var pagedCinemas = cinemas
                .OrderByDescending(c => c.Id)
                .Skip((currentPage - 1) * PageSize)
                .Take(PageSize)
                .ToList();

            ViewData["CurrentPage"] = currentPage;
            ViewData["TotalPages"] = totalPages;

            return View(pagedCinemas);
        }

        [HttpGet]
        public IActionResult Create()
        {
            return View(new Cinema());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Cinema cinema, IFormFile? image, CancellationToken cancellationToken)
        {
            if (!ModelState.IsValid)
                return View(cinema);

            if (image != null && image.Length > 0)
            {
                string fileName = $"{Guid.NewGuid()}{Path.GetExtension(image.FileName)}";
                string path = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot/Images/Cinemas", fileName);

                Directory.CreateDirectory(Path.GetDirectoryName(path)!);

                using var stream = System.IO.File.Create(path);
                await image.CopyToAsync(stream);

                cinema.CinemaLogo = fileName;
            }

            await _cinemaRepo.AddAsync(cinema, cancellationToken);
            await _cinemaRepo.CommitAsync(cancellationToken);

            return RedirectToAction(nameof(Index));
        }

        [HttpGet]
        public async Task<IActionResult> Edit(int id, CancellationToken cancellationToken)
        {
            var cinema = await _cinemaRepo.GetOneAsync(c => c.Id == id, tracked: false, cancellationToken: cancellationToken);
            if (cinema == null)
                return NotFound();

            return View(cinema);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(Cinema cinema, IFormFile? image, CancellationToken cancellationToken)
        {
            if (!ModelState.IsValid)
                return View(cinema);

            var oldCinema = await _cinemaRepo.GetOneAsync(c => c.Id == cinema.Id, tracked: false, cancellationToken: cancellationToken);
            if (oldCinema == null)
                return NotFound();

            if (image != null && image.Length > 0)
            {
                string fileName = $"{Guid.NewGuid()}{Path.GetExtension(image.FileName)}";
                string path = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot/Images/Cinemas", fileName);

                Directory.CreateDirectory(Path.GetDirectoryName(path)!);

                using var stream = System.IO.File.Create(path);
                await image.CopyToAsync(stream);

                cinema.CinemaLogo = fileName;
            }
            else
            {
                cinema.CinemaLogo = oldCinema.CinemaLogo;
            }

            _cinemaRepo.Update(cinema);
            await _cinemaRepo.CommitAsync(cancellationToken);

            return RedirectToAction(nameof(Index));
        }

        [HttpGet]
        public async Task<IActionResult> Delete(int id, CancellationToken cancellationToken)
        {
            var cinema = await _cinemaRepo.GetOneAsync(c => c.Id == id, cancellationToken: cancellationToken);
            if (cinema == null)
                return NotFound();

            _cinemaRepo.Delete(cinema);
            await _cinemaRepo.CommitAsync(cancellationToken);

            return RedirectToAction(nameof(Index));
        }
    }
}

