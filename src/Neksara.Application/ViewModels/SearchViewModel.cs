using System.Collections.Generic;
using Neksara.Domain.Entities; // Add this if Topic is defined in Models namespace

namespace Neksara.Application.ViewModels
{
    public class SearchViewModel
    {
        public string? SearchQuery { get; set; }

        public List<Topic> Topics { get; set; } = new();
        public List<Category> Category { get; set; } = new();
    }
}
