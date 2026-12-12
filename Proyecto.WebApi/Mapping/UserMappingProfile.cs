using AutoMapper;
using Proyecto.Aplication.Dtos.Identity.User;
using Proyecto.Entities.MicrosoftIdentity;

namespace Proyecto.WebApi.Mapping
{
    public class UserMappingProfile : Profile
    {
        public UserMappingProfile()
        {
            CreateMap<User, UserResponseDto>()
                .ForMember(dest => dest.Roles,
                    opt => opt.Ignore());
        }
    }
}