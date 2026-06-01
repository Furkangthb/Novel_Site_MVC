using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;
using System.ComponentModel.DataAnnotations.Schema;

namespace NovelSiteMVC.Models
{
    public class Chapter
    {
        public int Id { get; set; }
        public string Title { get; set; } = string.Empty;
        public string Content { get; set; } = string.Empty;
        public int ChapterNumber { get; set; }
        public DateTime PublishedAt { get; set; } = DateTime.Now;

        public int NovelId { get; set; }
        [ForeignKey("NovelId")]
        [ValidateNever]
        public Novel Novel { get; set; } = null!;
    }
}