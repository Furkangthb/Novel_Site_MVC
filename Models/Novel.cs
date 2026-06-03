using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;
using System.ComponentModel.DataAnnotations.Schema;

namespace NovelSiteMVC.Models
{
    public class Novel
    {
        public int Id { get; set; }
        public string Title { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public string Genre { get; set; } = string.Empty;
        public string Status { get; set; } = "Ongoing";
        public string? CoverImagePath { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.Now;

        public int AuthorId { get; set; }
        [ForeignKey("AuthorId")]
        [ValidateNever]
        public Author Author { get; set; } = null!;

        [ValidateNever]
        public List<Chapter> Chapters { get; set; } = new();

        [ValidateNever]
        public List<Review> Reviews { get; set; } = new();
    }
}