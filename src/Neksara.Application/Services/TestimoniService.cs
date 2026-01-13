using Microsoft.EntityFrameworkCore;
using Neksara.Application.Common.Interfaces;
using Neksara.Domain.Entities;
using Neksara.Application.Interfaces;

namespace Neksara.Application.Services
{
    public class TestimoniService : ITestimoniService
    {
        private readonly IApplicationDbContext _context;

        public TestimoniService(IApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<List<Testimoni>> GetPublishedAsync(int? rating)
        {
            var query = _context.Testimonis
                .Where(t => t.IsApproved && t.IsVisible);

            if (rating.HasValue)
            {
                query = query.Where(t => t.TestimoniRating == rating.Value);
            }

            return await query
                .OrderByDescending(t => t.TestimoniRating)
                .ThenByDescending(t => t.CreatedAt)
                .ToListAsync();
        }

        public async Task CreateAsync(Testimoni model)
        {
            model.TestimoniRating = Math.Clamp(model.TestimoniRating, 1, 5);
            model.IsApproved = false; // langsung approved untuk dummy
            model.IsVisible = true;
            model.CreatedAt = DateTime.Now;

            _context.Testimonis.Add(model);
            await _context.SaveChangesAsync();
        }
    }
}
