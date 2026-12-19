using AutoMapper;
using Microsoft.Extensions.Logging.Abstractions;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using WareHouseManagerSystem.DTO;
using WareHouseManagerSystem.Entities;

namespace WareHouseManagerSystem.Mapping
{
    public static class AutoMapperHelper
    {
        public static readonly IMapper Mapper = new MapperConfiguration(cfg =>
        {
            cfg.CreateMap<LocationDto, Location>();
            cfg.CreateMap<Location, LocationDto>();
            cfg.CreateMap<InstoreDto, Instore>();
            cfg.CreateMap<Instore, InstoreDto>();
        }, NullLoggerFactory.Instance).CreateMapper();
    }
}
