using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Identity;

namespace Photo_Album.Models
{
    public class Album
    {
        public int Id { get; set; }

        [Required]
        public string Title { get; set; }

        public string Description { get; set; }

        // 🔥 FIX → nullable
        public string? CreatedByUserId { get; set; }
        public IdentityUser? CreatedByUser { get; set; }

        public DateTime CreatedAt { get; set; } = DateTime.Now;

        public List<Photo>? Photos { get; set; }
    }
}