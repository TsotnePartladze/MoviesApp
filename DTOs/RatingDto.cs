using System.ComponentModel.DataAnnotations;

namespace MoviesApp.DTOs
{
    public class CreateRatingDto
    {
        public int Id { get; set; }
        [Required]
        public int UserId { get; set; }
        [Required]
        public int MovieId { get; set; }
        [Range(1, 10, ErrorMessage = "Score must be between 1 and 10.")]
        public int Score { get; set; }
        public string? Comment { get; set; }
    }
}
