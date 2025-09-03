using AutoMapper;
using MediatR;
using Vrms.Common.Error.Result;
using Vrms.Common.Models.Identity.User;
using Vrms.Customer.Application.Interface;
using Vrms.Customer.Domain.Interface;
using Vrms.Customer.Domain.Interface.User;

namespace Vrms.Customer.Application.Features.User.Query.Login;

public class UserLoginQuery : IRequest<Result>
{
    
    public string? UserLoginId { get; init; }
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
        IMongoDbSessionService mongoDbSessionService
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