using AutoMapper;
using SkillForge.Application.DTOs;
using SkillForge.Domain.Entities;

namespace SkillForge.Application.Mappers
{
    public class AutoMapperProfile : Profile
    {
        public AutoMapperProfile()
        {
            // User mappings
            CreateMap<User, UserDto>()
                .ForMember(dest => dest.UserId, opt => opt.MapFrom(src => src.UserId))
                .ForMember(dest => dest.Email, opt => opt.MapFrom(src => src.Email))
                .ReverseMap();

            // Add more mappings as needed
        }
    }
}
