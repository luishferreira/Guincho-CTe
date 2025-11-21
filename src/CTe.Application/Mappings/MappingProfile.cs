using AutoMapper;
using CTe.Application.Features.Users;
using CTe.Application.Features.Users.Create;
using CTe.Domain.Entities;

namespace CTe.Application.Mappings
{
    public class MappingProfile : Profile
    {
        public MappingProfile()
        {
            CreateMap<User, UserResponse>();
            CreateMap<CreateUserCommand, User>()
                .ForMember(dest => dest.PasswordHash, opt => opt.Ignore())
                .ForMember(dest => dest.Id, opt => opt.Ignore());
        }
    }
}
