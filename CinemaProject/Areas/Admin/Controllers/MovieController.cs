using CinemaProject.Models;
using CinemaProject.Repositories.IRepository;
using CinemaProject.Services.Interfaces;
using CinemaProject.ViewModels;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace CinemaProject.Areas.Admin.Controllers
{
    [Area("Admin")]
    public class MovieController : Controller
    {
        private readonly IMovieService _movieService;
        private readonly IRepository<Category> _categoryRepo;
        private readonly IRepository<Cinema> _cinemaRepo;
        private const int PageSize = 8;

        public MovieController(
            IMovieService movieService,
            IRepository<Category> categoryRepo,
            IRepository<Cinema> cinemaRepo)
        {
            _movieService = movieService;
            _categoryRepo = categoryRepo;
            _cinemaRepo = cinemaRepo;
        }

        
        public async Task<IActionResult> Index(int currentPage = 1, CancellationToken cancellationToken = default)
        {
            var movies = await _movieService.GetPaginatedAsync(currentPage, PageSize, cancellationToken);
            var totalMovies = await _movieService.GetTotalCountAsync(cancellationToken);
            var totalPages = (int)Math.Ceiling(totalMovies / (double)PageSize);

            ViewData["CurrentPage"] = currentPage;
            ViewData["TotalPages"] = totalPages;

            return View(movies);
        }

        
        [HttpGet]
        public async Task<IActionResult> Create(CancellationToken cancellationToken)
        {
            var categories = await _categoryRepo.GetAsync(cancellationToken: cancellationToken);
            var cinemas = await _cinemaRepo.GetAsync(cancellationToken: cancellationToken);

            var viewModel = new MovieVM
            {
                Movie = new Movie(),
                Categories = new SelectList(categories, "Id", "Name"),
                Cinemas = new SelectList(cinemas, "Id", "Name")
            };

            return View(viewModel);
        }

       
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Movie movie, IFormFile? mainImage, List<IFormFile>? file, CancellationToken cancellationToken)
        {
            await _movieService.CreateAsync(movie, mainImage, file, cancellationToken);
            TempData["Success"] = "Movie created successfully!";
            return RedirectToAction(nameof(Index));
        }

       
        [HttpGet]
        public async Task<IActionResult> Edit(int id, CancellationToken cancellationToken)
        {
            var movie = await _movieService.GetByIdAsync(id, cancellationToken);
            if (movie == null)
                return RedirectToAction(nameof(Index));

            var categories = await _categoryRepo.GetAsync(cancellationToken: cancellationToken);
            var cinemas = await _cinemaRepo.GetAsync(cancellationToken: cancellationToken);

            var viewModel = new MovieVM
            {
                Movie = movie,
                Categories = new SelectList(categories, "Id", "Name", movie.CategoryId),
                Cinemas = new SelectList(cinemas, "Id", "Name", movie.CinemaId)
            };

            return View(viewModel);
        }

        
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(Movie movie, IFormFile? mainImage, List<IFormFile>? file, CancellationToken cancellationToken)
        {
            await _movieService.UpdateAsync(movie, mainImage, file, cancellationToken);
            TempData["Success"] = "Movie updated successfully!";
            return RedirectToAction(nameof(Index));
        }

      
        public async Task<IActionResult> Delete(int id, CancellationToken cancellationToken)
        {
            await _movieService.DeleteAsync(id, cancellationToken);
            TempData["Success"] = "Movie deleted successfully!";
            return RedirectToAction(nameof(Index));
        }
    }
}




//using CinemaProject.Models;
//using CinemaProject.Repositories.IRepository;
//using CinemaProject.ViewModels;
//using Microsoft.AspNetCore.Mvc;
//using Microsoft.AspNetCore.Mvc.Rendering;
//using Microsoft.EntityFrameworkCore;
//using System.Linq.Expressions;

//namespace CinemaProject.Areas.Admin.Controllers
//{
//    [Area("Admin")]
//    public class MovieController : Controller
//    {
//        private readonly IRepository<Movie> _movieRepo;
//        private readonly IRepository<Category> _categoryRepo;
//        private readonly IRepository<Cinema> _cinemaRepo;
//        private const int PageSize = 8;

//        public MovieController(
//            IRepository<Movie> movieRepo,
//            IRepository<Category> categoryRepo,
//            IRepository<Cinema> cinemaRepo)
//        {
//            _movieRepo = movieRepo;
//            _categoryRepo = categoryRepo;
//            _cinemaRepo = cinemaRepo;
//        }


//        public async Task<IActionResult> Index(int currentPage = 1, CancellationToken cancellationToken = default)
//        {
//            var allMovies = await _movieRepo.GetAsync(
//                includes: new Expression<Func<Movie, object>>[] { m => m.Cinema, m => m.Category },
//                tracked: false,
//                cancellationToken: cancellationToken
//            );

//            var totalMovies = allMovies.Count();
//            var totalPages = (int)Math.Ceiling(totalMovies / (double)PageSize);

//            var movies = allMovies
//                .OrderByDescending(m => m.Id)
//                .Skip((currentPage - 1) * PageSize)
//                .Take(PageSize)
//                .ToList();

//            ViewData["CurrentPage"] = currentPage;
//            ViewData["TotalPages"] = totalPages;

//            return View(movies);
//        }


//        [HttpGet]
//        public async Task<IActionResult> Create(CancellationToken cancellationToken)
//        {
//            var categories = await _categoryRepo.GetAsync(cancellationToken: cancellationToken);
//            var cinemas = await _cinemaRepo.GetAsync(cancellationToken: cancellationToken);

//            var viewModel = new MovieVM
//            {
//                Movie = new Movie(),
//                Categories = new SelectList(categories, "Id", "Name"),
//                Cinemas = new SelectList(cinemas, "Id", "Name")
//            };
//            return View(viewModel);
//        }


//        [HttpPost]
//        public async Task<IActionResult> Create(Movie movie, IFormFile? mainImage, List<IFormFile>? file, CancellationToken cancellationToken)
//        {
//            if (mainImage != null && mainImage.Length > 0)
//            {
//                var fileName = Guid.NewGuid() + Path.GetExtension(mainImage.FileName);
//                var filePath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot/Images/Movies", fileName);
//                Directory.CreateDirectory(Path.GetDirectoryName(filePath)!);

//                using var stream = System.IO.File.Create(filePath);
//                await mainImage.CopyToAsync(stream, cancellationToken);
//                movie.ImgUrl = fileName;
//            }

//            await _movieRepo.AddAsync(movie, cancellationToken);
//            await _movieRepo.CommitAsync(cancellationToken);

//            if (file != null && file.Count > 0)
//            {
//                var subDir = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot/Images/Movies/SubImages");
//                Directory.CreateDirectory(subDir);

//                foreach (var item in file)
//                {
//                    var fileName = Guid.NewGuid() + Path.GetExtension(item.FileName);
//                    var filePath = Path.Combine(subDir, fileName);

//                    using var stream = System.IO.File.Create(filePath);
//                    await item.CopyToAsync(stream, cancellationToken);
//                }
//            }

//            TempData["Success"] = "Movie created successfully!";
//            return RedirectToAction(nameof(Index));
//        }


//        [HttpGet]
//        public async Task<IActionResult> Edit(int id, CancellationToken cancellationToken)
//        {
//            var movie = await _movieRepo.GetOneAsync(m => m.Id == id, cancellationToken: cancellationToken);
//            if (movie == null)
//                return RedirectToAction(nameof(Index));

//            var categories = await _categoryRepo.GetAsync(cancellationToken: cancellationToken);
//            var cinemas = await _cinemaRepo.GetAsync(cancellationToken: cancellationToken);

//            var viewModel = new MovieVM
//            {
//                Movie = movie,
//                Categories = new SelectList(categories, "Id", "Name", movie.CategoryId),
//                Cinemas = new SelectList(cinemas, "Id", "Name", movie.CinemaId)
//            };

//            return View(viewModel);
//        }


//        [HttpPost]
//        public async Task<IActionResult> Edit(Movie movie, IFormFile? mainImage, List<IFormFile>? file, CancellationToken cancellationToken)
//        {
//            var movieInDb = await _movieRepo.GetOneAsync(m => m.Id == movie.Id, tracked: false, cancellationToken: cancellationToken);
//            if (movieInDb == null)
//                return RedirectToAction(nameof(Index));

//            if (mainImage != null)
//            {
//                var fileName = Guid.NewGuid() + Path.GetExtension(mainImage.FileName);
//                var filePath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot/Images/Movies", fileName);
//                Directory.CreateDirectory(Path.GetDirectoryName(filePath)!);
//                using var stream = System.IO.File.Create(filePath);
//                await mainImage.CopyToAsync(stream, cancellationToken);
//                movie.ImgUrl = fileName;
//            }
//            else
//            {
//                movie.ImgUrl = movieInDb.ImgUrl;
//            }

//            _movieRepo.Update(movie);
//            await _movieRepo.CommitAsync(cancellationToken);

//            if (file != null && file.Count > 0)
//            {
//                var subDir = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot/Images/Movies/SubImages");
//                Directory.CreateDirectory(subDir);

//                foreach (var item in file)
//                {
//                    var fileName = Guid.NewGuid() + Path.GetExtension(item.FileName);
//                    var filePath = Path.Combine(subDir, fileName);

//                    using var stream = System.IO.File.Create(filePath);
//                    await item.CopyToAsync(stream, cancellationToken);
//                }
//            }

//            TempData["Success"] = "Movie updated successfully!";
//            return RedirectToAction(nameof(Index));
//        }


//        public async Task<IActionResult> Delete(int id, CancellationToken cancellationToken)
//        {
//            var movie = await _movieRepo.GetOneAsync(m => m.Id == id, cancellationToken: cancellationToken);
//            if (movie == null)
//                return RedirectToAction(nameof(Index));

//            _movieRepo.Delete(movie);
//            await _movieRepo.CommitAsync(cancellationToken);

//            TempData["Success"] = "Movie deleted successfully!";
//            return RedirectToAction(nameof(Index));
//        }
//    }
//}
