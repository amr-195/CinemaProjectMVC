using CinemaProject.Models;
using CinemaProject.Repositories.IRepository;
using Microsoft.AspNetCore.Mvc;

namespace CinemaProject.Areas.Admin.Controllers
{
    [Area("Admin")]
    public class ActorController : Controller
    {
        private readonly IRepository<Actor> _actorRepo;
        private const int PageSize = 8;

        public ActorController(IRepository<Actor> actorRepo)
        {
            _actorRepo = actorRepo;
        }

        public async Task<IActionResult> Index(int currentPage = 1)
        {
            var allActors = await _actorRepo.GetAsync();
            var totalActors = allActors.Count();
            var totalPages = (int)Math.Ceiling(totalActors / (double)PageSize);

            var actors = allActors
                .OrderByDescending(a => a.Id)
                .Skip((currentPage - 1) * PageSize)
                .Take(PageSize)
                .ToList();

            ViewData["CurrentPage"] = currentPage;
            ViewData["TotalPages"] = totalPages;

            return View(actors);
        }

        [HttpGet]
        public IActionResult Create()
        {
            return View(new Actor());
        }

       
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Actor actor, IFormFile? img)
        {
            if (!ModelState.IsValid)
                return View(actor);

            string? fileName = null;
            if (img is not null && img.Length > 0)
            {
                fileName = $"{Guid.NewGuid()}{Path.GetExtension(img.FileName)}";
                var filePath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot/Images/Actors", fileName);
                Directory.CreateDirectory(Path.GetDirectoryName(filePath)!);
                using var stream = System.IO.File.Create(filePath);
                await img.CopyToAsync(stream);
            }

            actor.ProfilePicture = fileName;

            await _actorRepo.AddAsync(actor);
            await _actorRepo.CommitAsync();

            return RedirectToAction(nameof(Index));
        }

       
        [HttpGet]
        public async Task<IActionResult> Edit(int id)
        {
            var actor = await _actorRepo.GetOneAsync(a => a.Id == id);
            if (actor == null)
                return NotFound();

            return View(actor);
        }


        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(Actor actor, IFormFile? img)
        {
            if (!ModelState.IsValid)
                return View(actor);

            var oldActor = await _actorRepo.GetOneAsync(a => a.Id == actor.Id);
            if (oldActor == null)
                return NotFound();

           
            if (img is not null && img.Length > 0)
            {
                string fileName = $"{Guid.NewGuid()}{Path.GetExtension(img.FileName)}";
                var filePath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot/Images/Actors", fileName);
                Directory.CreateDirectory(Path.GetDirectoryName(filePath)!);

                using var stream = System.IO.File.Create(filePath);
                await img.CopyToAsync(stream);

                oldActor.ProfilePicture = fileName;
            }

           
            oldActor.FirstName = actor.FirstName;
            oldActor.LastName = actor.LastName;
            oldActor.Bio = actor.Bio;

            _actorRepo.Update(oldActor);
            await _actorRepo.CommitAsync();

            return RedirectToAction(nameof(Index));
        }



        [HttpGet]
        public async Task<IActionResult> Delete(int id)
        {
            var actor = await _actorRepo.GetOneAsync(a => a.Id == id);
            if (actor == null)
                return NotFound();

            _actorRepo.Delete(actor);
            await _actorRepo.CommitAsync();

            return RedirectToAction(nameof(Index));
        }
    }
}
