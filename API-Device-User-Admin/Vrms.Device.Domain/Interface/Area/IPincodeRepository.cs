using Vrms.Common.Error.Result;

namespace Vrms.Device.Domain.Interface.Area;

public interface IPincodeRepository
{
    Task<Result> PinCode(
        CancellationToken cancellationToken);
  
}