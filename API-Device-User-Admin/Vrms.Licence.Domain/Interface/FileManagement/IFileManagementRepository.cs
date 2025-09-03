using MongoDB.Driver;
using Vrms.Common.Entity.Identity.FileManager;
using Vrms.Common.Error.Result;
using Vrms.Licence.Domain.Models.Request;

namespace Vrms.Licence.Domain.Interface.FileManagement;

public interface IFileManagementRepository
{
    Task<Result> Create(FileEntity fileEntity, IClientSessionHandle session,
        CancellationToken cancellationToken);
    Task<Result> Update(FileEntity fileEntity, IClientSessionHandle session,
        CancellationToken cancellationToken);
    
    Task<Result> TableDetail(AppFileRequest appFileRequest,
        CancellationToken cancellationToken);
    Task<Result> EditFileDetail(EditFileRequest fileEntity, 
        CancellationToken cancellationToken);
}