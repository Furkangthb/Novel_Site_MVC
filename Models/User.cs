using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;
using System.ComponentModel.DataAnnotations.Schema;

namespace NovelSiteMVC.Models
{
    public class User
    {
        public int Id { get; set; }
        public string Username { get; set; } = string.Empty;
        public string PasswordHash { get; set; } = string.Empty;
        public string Role { get; set; } = "Reader";

        public int? AuthorId { get; set; }
        [ForeignKey("AuthorId")]
        [ValidateNever]
        public Author? Author { get; set; }
    }
}