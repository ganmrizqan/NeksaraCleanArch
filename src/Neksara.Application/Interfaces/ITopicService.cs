using Neksara.Domain.Entities;
using Microsoft.AspNetCore.Http;
using Neksara.Application.ViewModels;

namespace Neksara.Application.Interfaces;

public interface ITopicService
{
    Task<(List<Topic> Items, int TotalData)>
        GetPagedAsync(string? search, string? sort, int page, int pageSize);

    Task<List<Category>> GetCategoriesAsync();

    Task<TopicDetailVM?> GetDetailAsync(int topicId);

    Task CreateAsync(Topic model, IFormFile? image);
    Task<Topic?> GetByIdAsync(int id);
    Task UpdateAsync(Topic model, IFormFile? image, string? existingPicture);

    Task ArchiveAsync(int id);
    Task HardDeleteArchiveAsync(int archiveTopicId);
    Task<List<Topic>> GetPopularAsync(int take = 8);
}
