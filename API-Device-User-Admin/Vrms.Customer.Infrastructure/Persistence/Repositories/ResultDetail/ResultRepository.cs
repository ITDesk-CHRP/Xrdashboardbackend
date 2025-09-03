using MongoDB.Driver;
using Vrms.Common.Entity.Event;
using Vrms.Common.Entity.ResultDetail;
using Vrms.Common.Error.Result;
using Vrms.Customer.Application.Models.ResultDetail;
using Vrms.Customer.Domain.DTO_s.Event;
using Vrms.Customer.Domain.Interface;
using Vrms.Customer.Domain.Interface.Event;
using Vrms.Customer.Domain.Interface.ResultDetail;
using Vrms.Customer.Domain.Models.ResultDetail;

namespace Vrms.Customer.Infrastructure.Persistence.Repositories.ResultDetail;

public class ResultRepository(ICustomerDbContext context) : IResultRepository
{
    public async Task<Result> CreateAsync(ResultDetailEntity request,
        IClientSessionHandle session,
        CancellationToken cancellationToken)
    {
        try
        {
            await context.ResultDetailEntity.InsertOneAsync(request, cancellationToken: cancellationToken);
            var typeDto = new SuccessResult
            {
                ResultId = request.ResultId,
                Score = request.Score
            };
            return new Result<SuccessResult>(typeDto, "SUCCESS", "Event created successfully");
        }
        catch (Exception e)
        {
            Console.WriteLine(e);
            throw;
        }
       
    }

    public async Task<Result> ResultDetail(ResultRequest resultRequest, CancellationToken cancellationToken)
    {
        try
        {
            var resultDetail=context.ResultDetailEntity.Find(x => x.EmployeeUniqId == resultRequest.EmployeeUniqId).FirstOrDefault();
            ResultDetailResponse employeeDetailsDto = new ResultDetailResponse
            {
                employeeUniqId = resultDetail.EmployeeUniqId,
                moduleUniqId = resultDetail.ModuleUniqId,
                passFailStatus = resultDetail.PassFailStatus,
                score = resultDetail.Score,
                ResultDetailLog = resultDetail.ResultDetailLog,
            };
            return new Result<ResultDetailResponse>(employeeDetailsDto, "SUCCESS", "Contact created successfully");
            // return new Result<EmployeeDetailsDto>(employeeDetailsDto, "SUCCESS", "Employee created successfully");
        }
        catch (Exception e)
        {
            Console.WriteLine(e);
            throw;
        }
    }
}