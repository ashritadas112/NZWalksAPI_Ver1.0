using AutoMapper;
using NZWalksAPI_Ver1._0.Models.Domain;
using NZWalksAPI_Ver1._0.Models.DTO;

namespace NZWalksAPI_Ver1._0.AutoMapper
{
    public class AutoMapperProfiles:Profile
    {
        public AutoMapperProfiles()
        {   
            CreateMap<Region, RegionDto>().ReverseMap();
            CreateMap<AddRegionRequestDto, Region>().ReverseMap();
            CreateMap<UpdateRegionRequestDto, Region>().ReverseMap();

            CreateMap<AddWalkRequestDto, Walk>().ReverseMap();
            CreateMap<Walk, WalkDto>().ReverseMap();
            CreateMap<Diffculty, DifficultyDto>().ReverseMap();
            CreateMap<UpdateWalkRegionRequestDto, Walk>().ReverseMap();
        }
    }
}
