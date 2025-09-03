using AutoMapper;
using Vrms.Common.Models.Identity.User;
using Vrms.Customer.Application.Features.User.Query.Login;

namespace Vrms.Customer.Application.Features.User.Mapping;

public class UserMappingProfile : Profile
{
    public UserMappingProfile()
    {
        CreateMap<UserLoginQuery, LoginRequest>().ReverseMap();
    }
}