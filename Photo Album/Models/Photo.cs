using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Identity;

namespace Photo_Album.Models
{
    public class Photo
    {
        public int Id { get; set; }

        [Required]
        public string Title { get; set; }

        [Required]
        [Url] 
        public string ImageUrl { get; set; }

        public int AlbumId { get; set; }
        public Album? Album { get; set; }

        public string? CreatedByUserId { get; set; }
        public IdentityUser? CreatedByUser { get; set; }

        public DateTime UploadedAt { get; set; } = DateTime.Now;
    }
}