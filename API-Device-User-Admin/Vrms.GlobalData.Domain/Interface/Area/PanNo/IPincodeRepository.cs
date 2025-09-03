using Vrms.Common.Error.Result;
using Vrms.GlobalData.Domain.Models.Area;

namespace Vrms.GlobalData.Domain.Interface.Area.PanNo;

public interface IPincodeRepository
{
    Task<Result> Autocomplete(AutoCompleteGlobalPincodeRequest autoCompleteGlobalPincodeRequest,
        CancellationToken cancellationToken);
    Task<Result> AutocompleteState(
        CancellationToken cancellationToken);
    Task<Result> AutocompleteCity(AutoCompleteCityRequest autoCompleteGlobalPincodeRequest,
        CancellationToken cancellationToken);
    Task<Result> OfflinePincode(
        CancellationToken cancellationToken);
}