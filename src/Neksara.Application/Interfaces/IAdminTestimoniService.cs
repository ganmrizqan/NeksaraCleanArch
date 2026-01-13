using Neksara.Domain.Entities;

namespace Neksara.Application.Interfaces;

public interface IAdminTestimoniService
{
    // Ambil semua testimoni (untuk Admin Panel)
    Task<List<Testimoni>> GetAllAsync();

    // Ambil testimoni yang visible & approved (untuk Homepage)
    Task<List<Testimoni>> GetApprovedVisibleAsync(int take = 6);

    // Approve testimoni tertentu
    Task ApproveAsync(int id);

    // Toggle visibility testimoni (hide <-> show)
    Task ToggleVisibilityAsync(int id);
}
