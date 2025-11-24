using AutoMapper;
using NationalPark_EcomercerProject_WithAPI_23_10_25.Model;
using NationalPark_EcomercerProject_WithAPI_23_10_25.Model.DTOS;

namespace NationalPark_EcomercerProject_WithAPI_23_10_25.DtoMapping
{
    public class MappingProfile : Profile
    {
        public MappingProfile()
        {
            CreateMap<NationalParkDto,NationalPark>().ReverseMap();
            CreateMap<Trail,TrailDto>().ReverseMap();
        }
    }
}
