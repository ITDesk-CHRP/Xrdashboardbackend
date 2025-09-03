using AutoMapper;
using Avinyacrm.Common.Entity.Models.User;
using Avinyacrm.Identity.Application.Features.User.Query.Login;

namespace Avinyacrm.Identity.Application.Features.User.Mapping;

public class UserMappingProfile : Profile
{
    public UserMappingProfile()
    {
        CreateMap<UserLoginQuery, LoginRequest>().ReverseMap();
    }
}