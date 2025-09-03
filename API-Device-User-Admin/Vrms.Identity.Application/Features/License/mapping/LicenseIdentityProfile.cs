using AutoMapper;
using Avinyacrm.Common.Models.Identity.License;
using Avinyacrm.Identity.Application.Features.License.Commands;

namespace Avinyacrm.Identity.Application.Features.License.mapping;

public class LicenseIdentityProfile : Profile
{
    public LicenseIdentityProfile()
    {
        CreateMap<LicenseRequestCommands, LicenceIdentityGenrateRequest>().ReverseMap();
    }
}