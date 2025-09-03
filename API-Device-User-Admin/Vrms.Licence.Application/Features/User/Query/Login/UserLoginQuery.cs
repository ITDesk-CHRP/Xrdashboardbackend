using AutoMapper;
using Avinyacrm.Common.Entity.Models.User;
using Avinyacrm.Common.Error.Result;
using Avinyacrm.Identity.Application.Interface;
using Avinyacrm.Identity.Domain.Interface;
using Avinyacrm.Identity.Domain.Interface.User;
using MediatR;

namespace Avinyacrm.Identity.Application.Features.User.Query.Login;

public class UserLoginQuery : IRequest<Result>
{
    public string? EmailId { get; init; }
    public string? MobileNumber { get; init; }
    public string? Password { get; init; }
    public string? CompanyCode { get; init; }
    public string? LocationCode { get; init; }
    public string? BranchCode { get; init; }
    public string? NodeCode { get; init; }
    public string? FinancialYear { get; init; }
    public string? IpAddress { get; init; }
    public string? Longitude { get; init; }
    public string? Latitude { get; init; }
    public string? DeviceInfo { get; init; }
    public string? LocationInfo { get; init; }
    public string? Accuracy { get; set; }

    internal class UserLoginQueryHandler(
        IRegistrationRepository registrationRepository,
        IPasswordService passwordService,
        IMapper mapper,
        IHub sentryHub,
        IMongoIdentityDbSessionService mongoDbSessionService
    )
        : IRequestHandler<UserLoginQuery, Result>
    {
        private readonly IMapper _mapper = mapper;

        public async Task<Result> Handle(UserLoginQuery request, CancellationToken cancellationToken)
        {
            var session = await mongoDbSessionService.StartDatabaseSession(cancellationToken);

            var loginRequest = mapper.Map<LoginRequest>(request);
            var result = registrationRepository.LoginAsync(loginRequest, session, cancellationToken);
            return await result;
        }
    }
}