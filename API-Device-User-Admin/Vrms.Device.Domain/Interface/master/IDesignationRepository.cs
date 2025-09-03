using MongoDB.Driver;
using Vrms.Common.Entity.Master;
using Vrms.Common.Error.Result;
using Vrms.Device.Domain.Models.master;

namespace Vrms.Device.Domain.Interface.master;

public interface IDesignationRepository
{
    Task<Result> CreateAsync(DesignationEntity designationEntityRequest, IClientSessionHandle session,
        CancellationToken cancellationToken);

    Task<Result> Autocomplete(AutoCompleteDesignationRequest autoCompleteDesignationRequest,
        CancellationToken cancellationToken);

    Task<Result> TableDetail(TableDesignationRequest tableDesignationRequest,
        CancellationToken cancellationToken);

    Task<Result> UpdateAsync(UpdateDesignationRequest updateDesignationRequest,
        IClientSessionHandle session,
        CancellationToken cancellationToken);

    Task<Result> DeleteAsync(DeleteDesignationRequest deleteDesignationRequest,
        IClientSessionHandle session,
        CancellationToken cancellationToken);
}