using Photo_Album.Models;

namespace Photo_Album.Models
{
    public class PhotoViewModel
    {
        public List<Photo> Photos { get; set; }
        public List<Album> Albums { get; set; }
    }
}