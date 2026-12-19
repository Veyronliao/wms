using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using AutoMapper;
using WareHouseManagerSystem.DTO;
using WareHouseManagerSystem.Entities;
using WareHouseManagerSystem.ViewModels;
namespace WareHouseManagerSystem.Mapping
{
   

    //public class CargoMappingProfile : Profile
    //{
    //    public CargoMappingProfile()
    //    {
    //        // 数据库实体 -> DTO
    //        CreateMap<Location, LocationDto>();

    //        // DTO -> 数据库实体
    //        CreateMap<LocationDto, Location>();

    //        // DTO -> ViewModel（嵌套属性）
    //        CreateMap<LocationDto, LocationViewModel>()
    //            .ForMember(
    //                dest => dest.LocationDto,
    //                opt => opt.MapFrom(src => src)
    //            );

    //        // ViewModel -> DTO
    //        CreateMap<LocationViewModel, LocationDto>()
    //            .ForMember(
    //                dest => dest,
    //                opt => opt.MapFrom(src => src.LocationDto)
    //            );
    //    }
    //}
}
