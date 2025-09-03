using AutoMapper;
using Vrms.Common.Models.Identity.User;
using Vrms.Identity.Application.Features.User.Query.Login;

namespace Vrms.Identity.Application.Features.User.Mapping;

public class UserMappingProfile : Profile
{
    public UserMappingProfile()
    {
        CreateMap<UserLoginQuery, LoginRequest>().ReverseMap();
    }
}