using AutoMapper;
using Avinyacrm.Common.Entity.Identity.Organization;
using Avinyacrm.Common.Models.Identity.Organization;
using Avinyacrm.Identity.Application.Features.License.Query;
using Avinyacrm.Identity.Application.Features.Organization.Commands;

namespace Avinyacrm.Identity.Application.Features.Organization.mapping;

public class OrganizationIdentityProfile : Profile
{
    public OrganizationIdentityProfile()
    {
        CreateMap<OrganizationIdentityRequestCommands, OrganizationIdentityEntity>().ReverseMap();
        CreateMap<OrganizationQuery, OrganizationIdentityRequest>().ReverseMap();
    }
}