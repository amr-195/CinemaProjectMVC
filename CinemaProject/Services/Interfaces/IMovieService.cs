using CinemaProject.Models;

namespace CinemaProject.Services.Interfaces
{
    public interface IMovieService
    {
        Task<IEnumerable<Movie>> GetPaginatedAsync(int currentPage, int pageSize, CancellationToken cancellationToken);
        Task<int> GetTotalCountAsync(CancellationToken cancellationToken);
        Task<Movie?> GetByIdAsync(int id, CancellationToken cancellationToken);
        Task CreateAsync(Movie movie, IFormFile? mainImage, List<IFormFile>? subImages, CancellationToken cancellationToken);
        Task UpdateAsync(Movie movie, IFormFile? mainImage, List<IFormFile>? subImages, CancellationToken cancellationToken);
        Task DeleteAsync(int id, CancellationToken cancellationToken);
    }
}
