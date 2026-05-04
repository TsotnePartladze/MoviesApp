using AutoMapper;
using MoviesApp.Models;
using MoviesApp.DTOs;

namespace MoviesApp.Mapping
{
    public class MappingProfile : Profile
    {
        public MappingProfile()
        {
            
            CreateMap<Rating, CreateRatingDto>().ReverseMap();         
            CreateMap<RegisterDto, User>()
                .ForMember(dest => dest.PasswordHash, opt => opt.Ignore());
            CreateMap<LoginDto, User>()
                .ForMember(dest => dest.PasswordHash, opt => opt.Ignore());

            CreateMap<CreateMovieDto, Movie>();   
            CreateMap<Movie, MovieResponseDto>();
        }
    }
}
