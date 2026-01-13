using Neksara.Domain.Entities;
using System.Collections.Generic;
namespace Neksara.Application.ViewModels;

public class TopicListVM
{
    public List<TopicCardVM> Topics { get; set; } = new();
    public int? CurrentCategory { get; set; }
    public int CurrentPage { get; set; }
    public int TotalPages { get; set; }
    public DateTime? PublishedAt { get; set; } 
}
