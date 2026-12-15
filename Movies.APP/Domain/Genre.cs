using Movies.Core.Domain;
using System.ComponentModel.DataAnnotations;

namespace Movies.APP.Domain
{
    public class Genre : Record
    {
        [Required, StringLength(25)]
        public string Name { get; set; }

        public List<MovieGenre> MovieGenres { get; set; } = new();
    }
}
