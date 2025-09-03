using AutoMapper;
using MediatR;
using Vrms.Common.Error.Result;
using Vrms.Licence.Application.Interface;
using Vrms.Licence.Domain.Interface;
using Vrms.Licence.Domain.Interface.Organization;
using Vrms.Licence.Domain.Models.Request;

namespace Vrms.Licence.Application.Features.Organization.Query;

public class AutoCompleteOrganizationQuery : IRequest<Result>
{
    public string? SearchKey { get; init; } 

    internal class AutoCompleteOrganizationQueryHandler(
        IOrganizationIdentityRepository organizationRepository,
        IMapper mapper,
        IHub sentryHub
      //  IMongoIdentityDbSessionService mongoDbSessionService,
       // ISystemSessionService systemSessionService
    )
        : IRequestHandler<AutoCompleteOrganizationQuery, Result>
    {
        private readonly IMapper _mapper = mapper;

        public Task<Result> Handle(AutoCompleteOrganizationQuery request, CancellationToken cancellationToken)
        {
            AutoCompleteOrganizationRequest autoCompleteOrganizationRequest = new AutoCompleteOrganizationRequest()
            {
                SearchKey = request.SearchKey
            };
            var result = organizationRepository.AutoCompleteOrganizationQuery(autoCompleteOrganizationRequest, cancellationToken);
            return result;
        }
    }
}