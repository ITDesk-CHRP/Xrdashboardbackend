using AutoMapper;
using Vrms.Common.Models.Identity.User;
using Vrms.Device.Application.Features.User.Query.Login;

namespace Vrms.Device.Application.Features.User.Mapping;

public class UserMappingProfile : Profile
{
    public UserMappingProfile()
    {
        CreateMap<UserLoginQuery, LoginRequest>().ReverseMap();
    }
}