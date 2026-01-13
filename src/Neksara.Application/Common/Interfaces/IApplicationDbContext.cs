using Microsoft.EntityFrameworkCore;
using Neksara.Domain.Entities;

namespace Neksara.Application.Common.Interfaces;

public interface IApplicationDbContext
{
    DbSet<Admin> Admins { get; }
    DbSet<User> Users { get; }
    DbSet<Category> Categories { get; }
    DbSet<Topic> Topics { get; }
    DbSet<Feedback> Feedbacks { get; }
    DbSet<TopicView> TopicViews { get; }
    DbSet<SearchLog> SearchLogs { get; }
    DbSet<ArchiveTopic> ArchiveTopics { get; }
    DbSet<Testimoni> Testimonis { get; }

    Task<int> SaveChangesAsync(CancellationToken cancellationToken = default);
}
