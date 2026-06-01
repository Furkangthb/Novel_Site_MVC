using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;

namespace NovelSiteMVC.Models
{
    public class Author
    {
        public int Id { get; set; }
        public string FullName { get; set; } = string.Empty;
        public string Bio { get; set; } = string.Empty;

        [ValidateNever]
        public List<Novel> Novels { get; set; } = new();
    }
}