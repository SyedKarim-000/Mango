using AutoMapper;
using Mango.Services.CuponAPI.Model;
using Mango.Services.CuponAPI.Model.Dto;

namespace Mango.Services.CuponAPI
{
    public class MappingConfig
    {
        public static MapperConfiguration RegisterMap()
        {
            var mappingConfig = new MapperConfiguration(config =>
            {
                config.CreateMap<Coupon, CouponDto>();
                config.CreateMap<CouponDto, Coupon>();
            });
            return mappingConfig;
        }
    }
}