using AutoMapper;
using Vrms.Common.Entity.Identity.License;
using Vrms.Common.Models.Identity.License;
using Vrms.Licence.Application.Features.License.Commands;

namespace Vrms.Licence.Application.Features.License.mapping;

public class LicenseIdentityProfile : Profile
{
    public LicenseIdentityProfile()
    {
        CreateMap<LicenseRequestCommands, LicenceIdentityEntity>().ReverseMap();
    }
}