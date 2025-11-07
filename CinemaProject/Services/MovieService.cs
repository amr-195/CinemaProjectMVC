using CinemaProject.Models;
using CinemaProject.Repositories.IRepository;
using CinemaProject.Services.Interfaces;
using Microsoft.EntityFrameworkCore;
using System.Linq.Expressions;

namespace CinemaProject.Services
{
    public class MovieService : IMovieService
    {
        private readonly IRepository<Movie> _movieRepo;

        public MovieService(IRepository<Movie> movieRepo)
        {
            _movieRepo = movieRepo;
        }

        public async Task<IEnumerable<Movie>> GetPaginatedAsync(int currentPage, int pageSize, CancellationToken cancellationToken)
        {
            var allMovies = await _movieRepo.GetAsync(
                includes: new Expression<Func<Movie, object>>[] { m => m.Cinema, m => m.Category },
                tracked: false,
                cancellationToken: cancellationToken
            );

            return allMovies
                .OrderByDescending(m => m.Id)
                .Skip((currentPage - 1) * pageSize)
                .Take(pageSize)
                .ToList();
        }

        public async Task<int> GetTotalCountAsync(CancellationToken cancellationToken)
        {
            var movies = await _movieRepo.GetAsync(tracked: false, cancellationToken: cancellationToken);
            return movies.Count();
        }

        public async Task<Movie?> GetByIdAsync(int id, CancellationToken cancellationToken)
        {
            return await _movieRepo.GetOneAsync(m => m.Id == id, cancellationToken: cancellationToken);
        }

        public async Task CreateAsync(Movie movie, IFormFile? mainImage, List<IFormFile>? subImages, CancellationToken cancellationToken)
        {
            // حفظ الصورة الرئيسية
            if (mainImage != null)
            {
                var fileName = $"{Guid.NewGuid()}{Path.GetExtension(mainImage.FileName)}";
                var path = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot/Images/Movies", fileName);
                Directory.CreateDirectory(Path.GetDirectoryName(path)!);
                using var stream = File.Create(path);
                await mainImage.CopyToAsync(stream, cancellationToken);
                movie.ImgUrl = fileName;
            }

            await _movieRepo.AddAsync(movie, cancellationToken);
            await _movieRepo.CommitAsync(cancellationToken);

            // الصور الفرعية
            if (subImages != null && subImages.Count > 0)
            {
                var subDir = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot/Images/Movies/SubImages");
                Directory.CreateDirectory(subDir);

                foreach (var file in subImages)
                {
                    var subFileName = $"{Guid.NewGuid()}{Path.GetExtension(file.FileName)}";
                    var subPath = Path.Combine(subDir, subFileName);
                    using var stream = File.Create(subPath);
                    await file.CopyToAsync(stream, cancellationToken);
                }
            }
        }

        public async Task UpdateAsync(Movie movie, IFormFile? mainImage, List<IFormFile>? subImages, CancellationToken cancellationToken)
        {
            var movieInDb = await _movieRepo.GetOneAsync(m => m.Id == movie.Id, tracked: false, cancellationToken: cancellationToken);
            if (movieInDb == null)
                return;

            if (mainImage != null)
            {
                var fileName = $"{Guid.NewGuid()}{Path.GetExtension(mainImage.FileName)}";
                var path = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot/Images/Movies", fileName);
                Directory.CreateDirectory(Path.GetDirectoryName(path)!);
                using var stream = File.Create(path);
                await mainImage.CopyToAsync(stream, cancellationToken);
                movie.ImgUrl = fileName;
            }
            else
            {
                movie.ImgUrl = movieInDb.ImgUrl;
            }

            _movieRepo.Update(movie);
            await _movieRepo.CommitAsync(cancellationToken);

            if (subImages != null && subImages.Count > 0)
            {
                var subDir = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot/Images/Movies/SubImages");
                Directory.CreateDirectory(subDir);

                foreach (var file in subImages)
                {
                    var subFileName = $"{Guid.NewGuid()}{Path.GetExtension(file.FileName)}";
                    var subPath = Path.Combine(subDir, subFileName);
                    using var stream = File.Create(subPath);
                    await file.CopyToAsync(stream, cancellationToken);
                }
            }
        }

        public async Task DeleteAsync(int id, CancellationToken cancellationToken)
        {
            var movie = await _movieRepo.GetOneAsync(m => m.Id == id, cancellationToken: cancellationToken);
            if (movie == null)
                return;

            _movieRepo.Delete(movie);
            await _movieRepo.CommitAsync(cancellationToken);
        }
    }
}
