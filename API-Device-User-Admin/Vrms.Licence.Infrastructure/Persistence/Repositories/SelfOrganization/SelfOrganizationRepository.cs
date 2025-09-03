using MongoDB.Driver;
using Vrms.Common.Entity.Identity.Organization;
using Vrms.Licence.Domain.Interface;

namespace Vrms.Licence.Infrastructure.Persistence.Repositories.SelfOrganization;

public class SelfOrganizationRepository(IIdentityDbContext context)
{
    private readonly IMongoCollection<SelfOrganizationIdentityEntity> _selfOrganizationEntity;

    /// <summary>
    ///     Creates an organization entry asynchronously based on the provided license GUID.
    /// </summary>
    /// <param name="licenseGuid">
    ///     The unique identifier for the license used to find associated details for creating an
    ///     organization.
    /// </param>
    /// <returns>A string representing the result of the operation, or null if the process could not proceed.</returns>
    public string CreateAsync(string licenseGuid)
    {
        // var LicenceDetail = context.LicenceIdentityEntity.AsQueryable()
        //     .FirstOrDefault(x => x.LicenseGuid == licenseGuid);
        //
        // if (LicenceDetail != null)
        // {
        //     OrganizationIdentityEntity? OrganizationDetail;
        //     OrganizationDetail = context.OrganizationIdentityEntity.AsQueryable()
        //         .AsQueryable().FirstOrDefault(x => x.OrganizationGuid == LicenceDetail.OrganizationGuid);
        //     if (string.IsNullOrEmpty(LicenceDetail.ConnectionString))
        //     {
        //         var client = new MongoClient(context.ConnectionStrings);
        //         var database = client.GetDatabase(LicenceDetail.DataBaseName);
        //         var selfOrganizationEntity = new SelfOrganizationEntity
        //         {
        //             OrganizationGuid = LicenceDetail.OrganizationGuid,
        //             OrganizationCode = OrganizationDetail.OrganizationCode,
        //             OrganizationType = OrganizationDetail.OrganizationType,
        //             OrganizationSystemType = OrganizationDetail.OrganizationSystemType,
        //             OrganizationSystemId = OrganizationDetail.OrganizationSystemId,
        //             PrimaryUserId = OrganizationDetail.PrimaryUserId,
        //             PrimaryUserGuid = OrganizationDetail.PrimaryUserGuid,
        //             PrimaryLicenceId = OrganizationDetail.PrimaryLicenceId,
        //             PrimaryLicenceGuid = OrganizationDetail.PrimaryLicenceGuid,
        //             SecondaryLicenceId = OrganizationDetail.SecondaryLicenceId,
        //             SecondaryLicenceGuid = OrganizationDetail.SecondaryLicenceGuid,
        //             OrganizationEmailId = OrganizationDetail.OrganizationEmailId,
        //             OrganizationContactNo = OrganizationDetail.OrganizationContactNo,
        //             NameOffClientBusiness = OrganizationDetail.NameOffClientBusiness,
        //             BusinessLegalName = OrganizationDetail.BusinessLegalName,
        //             BusinessNameAlias = OrganizationDetail.BusinessNameAlias,
        //             IndustryTypeCode = OrganizationDetail.IndustryTypeCode,
        //             OrganizationTypeSystemCode = OrganizationDetail.OrganizationTypeSystemCode,
        //             OrganizationTypeCategoryCode = OrganizationDetail.OrganizationTypeCategoryCode,
        //             OrganizationTypeGroupCode = OrganizationDetail.OrganizationTypeGroupCode,
        //             FirstName = OrganizationDetail.FirstName,
        //             LastName = OrganizationDetail.LastName,
        //             MiddleName = OrganizationDetail.MiddleName,
        //             PinCode = OrganizationDetail.PinCode,
        //             StateName = OrganizationDetail.StateCode,
        //             CityName = OrganizationDetail.CityName,
        //             PanNo = OrganizationDetail.PanNo,
        //             GstNo = OrganizationDetail.GstNo,
        //             TanNo = OrganizationDetail.TanNo,
        //             CinNo = OrganizationDetail.CinNo,
        //             DateOfFormation = OrganizationDetail.DateOfFormation,
        //             Address = OrganizationDetail.Address
        //         };
        //         _selfOrganizationEntity.InsertOne(selfOrganizationEntity);
        //         return "SUCCESS";
        //     }
        // }

        try
        {
            var LicenceDetail = context.LicenceIdentityEntity.AsQueryable()
                .FirstOrDefault(x => x.LicenseGuid == licenseGuid);

            if (LicenceDetail != null)
            {
                OrganizationIdentityEntity? OrganizationDetail;
                OrganizationDetail = context.OrganizationIdentityEntity.AsQueryable()
                    .FirstOrDefault(x => x.OrganizationGuid == LicenceDetail.OrganizationGuid);

                if (OrganizationDetail == null) return "ORGANIZATION_NOT_FOUND";

                if (string.IsNullOrEmpty(LicenceDetail.ConnectionString))
                {
                    if (string.IsNullOrEmpty(context.ConnectionStrings)) return "CONNECTION_STRING_NOT_FOUND";

                    if (string.IsNullOrEmpty(LicenceDetail.DataBaseName)) return "DATABASE_NAME_NOT_FOUND";

                    try
                    {
                        var client = new MongoClient(context.ConnectionStrings);
                        var database = client.GetDatabase(LicenceDetail.DataBaseName);
                        var _selfOrganizationEntity =
                            database.GetCollection<SelfOrganizationIdentityEntity>("SelfOrganizationEntity");

                        var selfOrganizationEntity = new SelfOrganizationIdentityEntity
                        {
                            OrganizationGuid = LicenceDetail.OrganizationGuid,
                            OrganizationCode = OrganizationDetail.OrganizationCode,
                            OrganizationType = OrganizationDetail.OrganizationType,
                            OrganizationSystemType = OrganizationDetail.OrganizationSystemType,
                            OrganizationSystemId = OrganizationDetail.OrganizationSystemId,
                            PrimaryUserId = OrganizationDetail.PrimaryUserId,
                            PrimaryUserGuid = OrganizationDetail.PrimaryUserGuid,
                            PrimaryLicenceGuid = OrganizationDetail.PrimaryLicenceGuid,
                            SecondaryLicenceId = OrganizationDetail.SecondaryLicenceGuid,
                            OrganizationEmail = OrganizationDetail.OrganizationEmail,
                            OrganizationContactNo = OrganizationDetail.OrganizationContactNo,
                            OrganizationName = OrganizationDetail.OrganizationName,
                            OrganizationLegalName = OrganizationDetail.OrganizationLegalName,
                            OrganizationAlias = OrganizationDetail.OrganizationAlias,
                            IndustryId = OrganizationDetail.IndustryId,
                            OrganizationTypeSystemCode = OrganizationDetail.OrganizationTypeSystemCode,
                            OrganizationTypeCategoryCode = OrganizationDetail.OrganizationTypeCategoryCode,
                            OrganizationTypeGroupCode = OrganizationDetail.OrganizationTypeGroupCode,
                            FirstName = OrganizationDetail.FirstName,
                            LastName = OrganizationDetail.LastName,
                            MiddleName = OrganizationDetail.MiddleName,
                            PinCode = OrganizationDetail.PinCode,
                            GstStateCode = OrganizationDetail.GstStateCode,
                            PanNo = OrganizationDetail.PanNo,
                            GstNo = OrganizationDetail.GstNo,
                            TanNo = OrganizationDetail.TanNo,
                            CinNo = OrganizationDetail.CinNo,
                        };

                        _selfOrganizationEntity.InsertOne(selfOrganizationEntity);
                        return "SUCCESS";
                    }
                    catch (Exception ex)
                    {
                        return $"ERROR: {ex.Message}";
                    }
                }
            }

            return "LICENSE_NOT_FOUND";
        }
        catch (Exception e)
        {
            Console.WriteLine(e);
            throw;
        }
    }
}