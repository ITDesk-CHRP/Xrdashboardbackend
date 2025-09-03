using Avinyacrm.GlobalData.Domain.Interface;
using MongoDB.Driver;
using Vrms.Common.Error.Result;
using Vrms.GlobalData.Domain.DTO_s.Area;
using Vrms.GlobalData.Domain.Interface.Area.PanNo;
using Vrms.GlobalData.Domain.Models.Area;

namespace Vrms.GlobalData.Infrastructure.Persistence.Repositories.Area.PanNo;

public class PincodeRepository(IGlobalDbContext context) : IPincodeRepository
{
    public Task<Result> Autocomplete(AutoCompleteGlobalPincodeRequest request,
        CancellationToken cancellationToken)
    {
        try
        {
            // var pincodeEntities = context.PincodeEntity.Find(_ => true) .Limit(100).ToList();
            // var pincodeEntities = context.PincodeEntity
            //     .Find(_ => true)
            //     .ToList()
            //     .Select(p => new PincodeEntity
            //     {
            //         Id = p.Id,
            //         //  Pincode = p.Pincode, // Convert to string
            //         Circlename = p.Circlename
            //     })
            //     .ToList();
            var brandQuery = context.PincodeEntity
                .AsQueryable()
                .Where(x =>
                    string.IsNullOrEmpty(request.PinCode) ||
                    (!string.IsNullOrEmpty(x.Pincode) && x.Pincode.ToLower().Contains(request.PinCode.ToLower())))
                .Select(x => new AutocompleteDtoPincode
                {
                    Pincode = x.Pincode,
                    Circlename = x.Circlename,
                    Latitude = x.Latitude.ToString(),
                    Longitude = x.Longitude.ToString(),
                    Delivery = x.Delivery,
                    Officename = x.Officename,
                    Officetype = x.Officetype,
                    District = x.District,
                    Divisionname = x.Divisionname,
                    Regionname = x.Regionname,
                    Statename = x.Statename
                })
                .Take(10)
                .ToList();
            // Return the result as a success response
            return Task.FromResult<Result>(new Result<List<AutocompleteDtoPincode>>(brandQuery,
                "SUCCESS",
                "Category created successfully"));
            // return null;
        }
        catch (Exception e)
        {
            Console.WriteLine(e);
            throw;
        }
    }

    public Task<Result> AutocompleteState(CancellationToken cancellationToken)
    {
        try
        {
            // var pincodeEntities = context.PincodeEntity.Find(_ => true) .Limit(100).ToList();
            // var pincodeEntities = context.PincodeEntity
            //     .Find(_ => true)
            //     .ToList()
            //     .Select(p => new PincodeEntity
            //     {
            //         Id = p.Id,
            //         //  Pincode = p.Pincode, // Convert to string
            //         Circlename = p.Circlename
            //     })
            //     .ToList();
            var brandQuery = context.PincodeEntity
                .AsQueryable()
                .Where(x=>x.Statename != null && x.Statename != "")
                .Select(x => new AutocompleteDtoState
                {
                    StateName = x.Statename,
                })
                .Distinct()
                .OrderBy(x => x.StateName)
                .ToList();
            // Return the result as a success response
            return Task.FromResult<Result>(new Result<List<AutocompleteDtoState>>(brandQuery,
                "SUCCESS",
                "Category created successfully"));
            // return null;
        }
        catch (Exception e)
        {
            Console.WriteLine(e);
            throw;
        }
    }
    public Task<Result> AutocompleteCity(AutoCompleteCityRequest autoCompleteGlobalPincodeRequest, CancellationToken cancellationToken)
    {
        try
        {
            // var pincodeEntities = context.PincodeEntity.Find(_ => true) .Limit(100).ToList();
            // var pincodeEntities = context.PincodeEntity
            //     .Find(_ => true)
            //     .ToList()
            //     .Select(p => new PincodeEntity
            //     {
            //         Id = p.Id,
            //         //  Pincode = p.Pincode, // Convert to string
            //         Circlename = p.Circlename
            //     })
            //     .ToList();
            var brandQuery = context.PincodeEntity
                .AsQueryable()
                .Where(x=>x.Statename == autoCompleteGlobalPincodeRequest.StateName)
                .Select(x => new AutocompleteDtoCity()
                {
                    CityName = x.District,
                })
                .Distinct()
                .OrderBy(x => x.CityName)
                .ToList();
            // Return the result as a success response
            return Task.FromResult<Result>(new Result<List<AutocompleteDtoCity>>(brandQuery,
                "SUCCESS",
                "Category created successfully"));
            // return null;
        }
        catch (Exception e)
        {
            Console.WriteLine(e);
            throw;
        }
    }
    public Task<Result> OfflinePincode(CancellationToken cancellationToken)
    {
        try
        {
           
            var brandQuery = context.PincodeEntity
                .AsQueryable()
                .Select(x => new AutocompleteDtoPincode()
                {
                    Pincode = x.Pincode,
                    Circlename = x.Circlename,
                    Latitude = x.Latitude.ToString(),
                    Longitude = x.Longitude.ToString(),
                    Delivery = x.Delivery,
                    Officename = x.Officename,
                    Officetype = x.Officetype,
                    District = x.District,
                    Divisionname = x.Divisionname,
                    Regionname = x.Regionname,
                    Statename = x.Statename
                }).ToList();
            // Return the result as a success response
            return Task.FromResult<Result>(new Result<List<AutocompleteDtoPincode>>(brandQuery,
                "SUCCESS",
                "Category created successfully"));
            // return null;
        }
        catch (Exception e)
        {
            Console.WriteLine(e);
            throw;
        }
    }
}