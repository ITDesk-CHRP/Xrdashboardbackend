using Avinyacrm.GlobalData.Domain.Models.File;
using Vrms.Common.Error.Result;

namespace Vrms.GlobalData.Domain.Interface.File;

public interface IDocumentTypeRepository
{
    Task<Result> Autocomplete(AutoCompleteDocumentTypeRequest autoCompleteDocumentTypeRequest,
        CancellationToken cancellationToken);
}