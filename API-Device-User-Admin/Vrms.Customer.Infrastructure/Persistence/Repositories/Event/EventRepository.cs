using System.Text.Json;
using MongoDB.Bson;
using MongoDB.Driver;
using Vrms.Common.Entity.Customer;
using Vrms.Common.Entity.Event;
using Vrms.Common.Error.Result;
using Vrms.Common.Models.Common;
using Vrms.Customer.Domain.DTO_s.Employee;
using Vrms.Customer.Domain.DTO_s.Event;
using Vrms.Customer.Domain.Interface;
using Vrms.Customer.Domain.Interface.Employee;
using Vrms.Customer.Domain.Interface.Event;
using Vrms.Customer.Domain.Models.Event;
using Vrms.Customer.Domain.Models.master;

namespace Vrms.Customer.Infrastructure.Persistence.Repositories.Event;

public class EventRepository(ICustomerDbContext context) : IEventRepository
{
    public async Task<Result> CreateAsync(EventEntity request,
        IClientSessionHandle session,
        CancellationToken cancellationToken)
    {
        try
        {
            await context.EventEntity.InsertOneAsync(request, cancellationToken: cancellationToken);
            var typeDto = new SuccessDtoEvent
            {
                EventId = request.EventId,
                EventTitle = request.EventTitle
            };
            return new Result<SuccessDtoEvent>(typeDto, "SUCCESS", "Event created successfully");
        }
        catch (Exception e)
        {
            Console.WriteLine(e);
            throw;
        }
       
    }

    public async Task<Result> InviteAsync(IEnumerable<EventInviteEntity> eventInviteEntity,
        IClientSessionHandle session,
        CancellationToken cancellationToken)
    {
        try
        {
            var eventInviteEntities = eventInviteEntity as EventInviteEntity[] ?? eventInviteEntity.ToArray();
            await context.EventInviteEntity.InsertManyAsync(eventInviteEntities, cancellationToken: cancellationToken); 
            var typeDto = new SuccessDtoEvent
            {
                EventId = eventInviteEntities.ToList().First().EventUniqId,
                EventTitle = "Invite Successfully"
            };
            return new Result<SuccessDtoEvent>(typeDto, "SUCCESS", "Event created successfully");
        }
        catch (Exception e)
        {
            Console.WriteLine(e);
            throw;
        }
    }

    public Task<Result> EventDetailCalander(
        CancellationToken cancellationToken)
    {
        try
        {
            
            var eventList = context.EventEntity.AsQueryable().ToList();
            var inviteList = context.EventInviteEntity.AsQueryable().ToList();

            List<EventDetailDto> eventQuery = new List<EventDetailDto>();

            foreach (var eventItem in eventList)
            {
                int totalParticipants = inviteList
                    .Where(invite => invite.EventUniqId == eventItem.EventUniqId) // Filter by event ID
                    .Select(invite => invite.EventUniqId) // Select EventOnlineId
                    .Distinct() // Get unique IDs
                    .Count(); // Count them

                eventQuery.Add(new EventDetailDto
                {
                    endDate = eventItem.EventEndDate,
                    starteDate = eventItem.EventStartDate,
                    eventTitle = eventItem.EventTitle,
                    totalParticipates = totalParticipants,
                    description = eventItem.EventDescription,
                    eventId = eventItem.EventId
                });
            }
            // Return the result as a success response
            return Task.FromResult<Result>(new Result<List<EventDetailDto>>(eventQuery,
                "SUCCESS",
                "Designation created successfully"));
        }
        catch (Exception e)
        {
            Console.WriteLine(e);
            throw;
        }
    }
    
    
    public Task<Result> EventDetailAccordingEventId(EventDetailRequest EventDetailRequest,
        CancellationToken cancellationToken)
    {
        try
        {
            
            var eventList = context.EventEntity.AsQueryable().ToList();
            var inviteList = context.EventInviteEntity.AsQueryable().ToList();

            List<EventDetailDto> eventQuery = new List<EventDetailDto>();

            foreach (var eventItem in eventList)
            {
                int totalParticipants = inviteList
                    .Where(invite => invite.EventUniqId == eventItem.EventId) // Filter by event ID
                    .Select(invite => invite.EventUniqId) // Select EventOnlineId
                    .Distinct() // Get unique IDs
                    .Count(); // Count them

                eventQuery.Add(new EventDetailDto
                {
                    endDate = eventItem.EventEndDate,
                    starteDate = eventItem.EventStartDate,
                    eventTitle = eventItem.EventTitle,
                    totalParticipates = totalParticipants,
                    description = eventItem.EventDescription,
                    eventId = eventItem.EventId
                });
            }
            // Return the result as a success response
            return Task.FromResult<Result>(new Result<List<EventDetailDto>>(eventQuery,
                "SUCCESS",
                "Designation created successfully"));
        }
        catch (Exception e)
        {
            Console.WriteLine(e);
            throw;
        }
    }

    public async Task<Result> StartEventAsync(EventLogEntity eventLog, IClientSessionHandle session, CancellationToken cancellationToken)
    {
        try
        {
            await context.EventLogEntity.InsertOneAsync(eventLog, cancellationToken: cancellationToken);
            var typeDto = new SuccessDtoEvent
            {
                EventId = eventLog.EventLogId,
                EventTitle = "Event Started"
            };
            return new Result<SuccessDtoEvent>(typeDto, "SUCCESS", "Event created successfully");
        }
        catch (Exception e)
        {
            Console.WriteLine(e);
            throw;
        }
    }


    // public Task<Result> Autocomplete(AutoCompleteDepartmentRequest request,
    //     CancellationToken cancellationToken)
    // {
    //    
    // }
    //
    // public async Task<Result> UpdateAsync(UpdateDepartmentRequest request, IClientSessionHandle session,
    //     CancellationToken cancellationToken)
    // {
    //     try
    //     {
    //         var existingDepartment = await context.DepartmentEntity
    //             .Find(x => x.DepartmentName == request.DepartmentName)
    //             .SingleOrDefaultAsync(cancellationToken);
    //         if (existingDepartment != null)
    //             return new Result(
    //                 ErrorTypeConstant.VALIDATION_ERROR,
    //                 "WARNING",
    //                 [
    //                     new ResponseDetails
    //                         { Code = ErrorTypeConstant.VALIDATION_ERROR, Message = "Department already exists" }
    //                 ]
    //             );
    //         var filter =
    //             Builders<DepartmentEntity>.Filter.Eq(x => x.DepartmentId,
    //                 request.DepartmentId);
    //         var oldCategory = await context.DepartmentEntity.Find(filter)
    //             .FirstOrDefaultAsync(cancellationToken);
    //         if (oldCategory == null)
    //             return new Result(
    //                 ErrorTypeConstant.VALIDATION_ERROR,
    //                 "WARNING",
    //                 [new ResponseDetails { Code = ErrorTypeConstant.VALIDATION_ERROR, Message = "Trade Not Found" }]
    //             );
    //         var update = Builders<DepartmentEntity>.Update
    //             .Set(x => x.DepartmentName, request.DepartmentName)
    //             .Set(x => x.IsActive, request.IsActive)
    //             .Set(x => x.LastModifiedBy, request.ModifiedBy)
    //             .Set(x => x.SessionId, request.SessionId);
    //         await context.DepartmentEntity.UpdateOneAsync(session, filter, update,
    //             cancellationToken: cancellationToken);
    //         var departmentDto = new SucessDtoDepartment
    //         {
    //             DepartmentId = request.DepartmentId,
    //             DepartmentName = request.DepartmentName
    //         };
    //         return new Result<SucessDtoDepartment>(departmentDto, "SUCCESS", "Type update successfully");
    //     }
    //     catch (Exception e)
    //     {
    //         Console.WriteLine(e);
    //         throw;
    //     }
    // }
    //
    // public async Task<Result> DeleteAsync(DeleteDepartmentRequest request, IClientSessionHandle session,
    //     CancellationToken cancellationToken)
    // {
    //     try
    //     {
    //         var deleteFilter =
    //             Builders<DepartmentEntity>.Filter.Eq(x => x.DepartmentId,
    //                 request.DepartmentId);
    //         if (deleteFilter == null)
    //             return new Result(
    //                 ErrorTypeConstant.VALIDATION_ERROR,
    //                 "WARNING",
    //                 [new ResponseDetails { Code = ErrorTypeConstant.VALIDATION_ERROR, Message = "Trade Not Found" }]
    //             );
    //         var deleteResult = context.DepartmentEntity
    //             .DeleteOne(session, deleteFilter, cancellationToken: cancellationToken);
    //         var departmentDto = new SucessDtoDepartment
    //         {
    //             DepartmentId = request.DepartmentId,
    //             DepartmentName = ""
    //         };
    //         return new Result<SucessDtoDepartment>(departmentDto, "SUCCESS", "Trade deleted successfully");
    //     }
    //     catch (Exception e)
    //     {
    //         Console.WriteLine(e);
    //         throw;
    //     }
    // }
    //
   
}