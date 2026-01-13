using Neksara.Domain.Entities;
using Neksara.Application.ViewModels;

namespace Neksara.Application.Interfaces;

public interface IAdminEcatalogService
{
    Task<(List<Topic> data, int total)> GetPagedAsync(
        string? search,
        string? sort,
        int page,
        int pageSize);

    Task PublishAsync(int[] topicIds);
    Task WithdrawAsync(int[] topicIds);
    Task ArchiveAsync(int[] topicIds);

    // 🔥 UBAH RETURN TYPE
    Task<TopicDetailVM?> GetDetailAsync(int id);
}
