using MongoDB.Driver;
using Vrms.Common.Entity.Customer;
using Vrms.Common.Entity.Event;
using Vrms.Common.Error.Result;
using Vrms.Customer.Domain.Models.Event;
using Vrms.Customer.Domain.Models.master;

namespace Vrms.Customer.Domain.Interface.Event;

public interface IEventRepository
{
    Task<Result> CreateAsync(EventEntity eventEntity, IClientSessionHandle session,
        CancellationToken cancellationToken);
    Task<Result> InviteAsync(IEnumerable<EventInviteEntity> eventInviteEntity, IClientSessionHandle session,
        CancellationToken cancellationToken);

    Task<Result> EventDetailCalander( 
        CancellationToken cancellationToken);
    Task<Result> StartEventAsync(EventLogEntity eventLog, IClientSessionHandle session,
        CancellationToken cancellationToken);
    // Task<Result> EventDetailAccordingEventId(EventDetailRequest eventDetailRequest, IClientSessionHandle session,
    //     CancellationToken cancellationToken);
    
    // Task<Result> TableDetail(TableEmployeeRequest tableEmployeeRequest,
    //     CancellationToken cancellationToken);
    
    // Task<Result> UpdateAsync(UpdateDepartmentRequest updateDepartmentRequest,
    //     IClientSessionHandle session,
    //     CancellationToken cancellationToken);
    //
    // Task<Result> DeleteAsync(DeleteDepartmentRequest deleteDepartmentRequest,
    //     IClientSessionHandle session,
    //     CancellationToken cancellationToken);
}