using AutoMapper;
using FilmesAPI.Data.Dtos;
using FilmesAPI.Models;

namespace FilmesAPI.Profiles;

public class FilmeProfile : Profile
{
    public FilmeProfile()
    {
        CreateMap<CreateFilmeDto, Filmes>(); 
        CreateMap<UpdateFilmeDto, Filmes>();
        CreateMap<Filmes, UpdateFilmeDto>();
        CreateMap<Filmes, ReadFilmeDto>().ForMember(filmeDto => filmeDto.Sessoes,
                opt => opt.MapFrom(filme => filme.Sessoes));
    }



}



