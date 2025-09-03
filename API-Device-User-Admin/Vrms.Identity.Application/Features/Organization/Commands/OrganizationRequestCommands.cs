using AutoMapper;
using Avinyacrm.Common.Entity.Identity.Organization;
using Avinyacrm.Common.Error.Result;
using Avinyacrm.Identity.Application.Interface;
using Avinyacrm.Identity.Domain.Interface;
using Avinyacrm.Identity.Domain.Interface.Organization;
using MediatR;

namespace Avinyacrm.Identity.Application.Features.Organization.Commands;

public class OrganizationIdentityRequestCommands : IRequest<Result>
{
    private string? OrganizationId { get; set; }
    private string? OrganizationGuid { get; set; }
    public string? OrganizationSystemId { get; set; }
    public string? OrganizationCode { get; set; }
    public string? OrganizationType { get; set; }
    public string? OrganizationSystemType { get; set; }
    public string? PrimaryUserId { get; set; }
    public string? PrimaryUserGuid { get; set; }
    public string? PrimaryLicenceId { get; set; }
    public string? PrimaryLicenceGuid { get; set; }
    public string? SecondaryLicenceId { get; set; }
    public string? SecondaryLicenceGuid { get; set; }
    public string? OrganizationEmailId { get; set; }
    public string? OrganizationContactNo { get; set; }
    public string? FirstName { get; set; }
    public string? MiddleName { get; set; }
    public string? LastName { get; set; }
    public string? NameOffClientBusiness { get; set; }
    public string? BusinessLegalName { get; set; }
    public string? BusinessNameAlias { get; set; }
    public string? IndustryTypeCode { get; set; }
    public string? CityName { get; set; }
    public string? PanNo { get; set; }
    public string? GstNo { get; set; }
    public string? TanNo { get; set; }
    public string? CinNo { get; set; }
    public DateTime? DateOfFormation { get; set; }
    public string? Address { get; set; }
    public string? OrganizationSystemCode { get; set; }
    public string? OrganizationCategoryCode { get; set; }
    public string? SessionId { get; set; }
    public string? PinCode { get; set; }
    public string? StateCode { get; set; }
    public string? OrganizationTypeSystemCode { get; set; }
    private DateTime? CreatedOn { get; set; } = DateTime.Now;
    private DateTime? LastActivityDateTime { get; set; } = DateTime.Now;

    internal class OrganizationIdentityRequestCommandsHandler(
        IOrganizatioIdentityRepository organizatioIdentityRepository,
        IPasswordService passwordService,
        IMapper mapper,
        IHub sentryHub,
        IMongoIdentityDbSessionService mongoDbSessionService)
        : IRequestHandler<OrganizationIdentityRequestCommands, Result>
    {
        private readonly IHub _sentryHub = sentryHub ?? throw new ArgumentNullException(nameof(sentryHub));

        public async Task<Result> Handle(OrganizationIdentityRequestCommands request,
            CancellationToken cancellationToken)
        {
            if (request == null)
                return new Result<string>("INVALID_REQUEST", "ERROR",
                    [new ResponseDetails { Code = "INVALID_REQUEST", Message = "Request cannot be null" }]);

            var session = await mongoDbSessionService.StartDatabaseSession(cancellationToken);
            var childSpan = _sentryHub.GetSpan()?.StartChild("CREATE_CONTACT_CATEGORY");

            try
            {
                request.OrganizationSystemId = Guid.NewGuid().ToString();
                var organizationIdentity = mapper.Map<OrganizationIdentityEntity>(request);
                var result =
                    await organizatioIdentityRepository.CreateOrganization(organizationIdentity, session,
                        cancellationToken);

                if (result == null) await session.AbortTransactionAsync(cancellationToken);

                await session.CommitTransactionAsync(cancellationToken);
                return result;
            }
            catch (Exception ex)
            {
                await session.AbortTransactionAsync(cancellationToken);
                childSpan?.Finish(ex);
                return new Result(ErrorTypeConstant.VALIDATION_ERROR, "High",
                    new List<ResponseDetails> { new() { Code = "EXCEPTION_ERROR", Message = ex.Message } });
            }
        }
    }
}