namespace MoviesApp.DTOs
{
    public class CreateMovieDto
    {       
        public string Title { get; set; } = "";
        public string Genre { get; set; } = "";
        public int ReleaseYear { get; set; }
        public string? Description { get; set; }
    }

    public class MovieResponseDto
    {
        public int Id { get; set; }
        public string Title { get; set; } = "";
        public string? Description { get; set; }
        public string Genre { get; set; } = "";
        public int ReleaseYear { get; set; }
    }
}
