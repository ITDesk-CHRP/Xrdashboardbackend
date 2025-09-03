using AutoMapper;
using Vrms.Common.Entity.Identity.Organization;
using Vrms.Common.Models.Identity.Organization;
using Vrms.Licence.Application.Features.Organization.Commands;
using Vrms.Licence.Application.Features.Organization.Query;
using Vrms.Licence.Domain.Models.Request;

namespace Vrms.Licence.Application.Features.Organization.mapping;

public class OrganizationIdentityProfile : Profile
{
    public OrganizationIdentityProfile()
    {
        CreateMap<OrganizationIdentityRequestCommands, OrganizationIdentityEntity>().ReverseMap();
        CreateMap<OrganizationIdentityQuery, OrganizationIdentityRequest>().ReverseMap();
        CreateMap<OrganizationIdentityRequestCommands, OrganizationRequest>()
            .ForAllMembers(opts => opts.Condition((src, dest, srcMember) => srcMember != null));
    }
}