using Neksara.Domain.Entities;

namespace Neksara.Application.Interfaces
{
    public interface ITestimoniService
    {
        Task<List<Testimoni>> GetPublishedAsync(int? rating);
        Task CreateAsync(Testimoni model);
    }
}
