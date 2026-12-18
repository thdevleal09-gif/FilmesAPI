using AutoMapper;

namespace FilmesAPI.Profiles
{
    public class EnderecoProfile : Profile
    {

        public EnderecoProfile()
        {
            CreateMap<FilmesAPI.Data.Dtos.CreateEnderecoDto, FilmesAPI.Models.Endereco>();
            CreateMap<FilmesAPI.Models.Endereco, FilmesAPI.Data.Dtos.ReadEnderecoDto>();
            CreateMap<FilmesAPI.Data.Dtos.UpdateEnderecoDto, FilmesAPI.Models.Endereco>();
        }




    }
}
