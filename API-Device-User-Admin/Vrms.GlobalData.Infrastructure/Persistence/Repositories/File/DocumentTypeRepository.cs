using Avinyacrm.GlobalData.Domain.DTO_s.File;
using Avinyacrm.GlobalData.Domain.Interface;
using Avinyacrm.GlobalData.Domain.Models.File;
using MongoDB.Driver;
using MongoDB.Driver.Linq;
using Vrms.Common.Error.Result;
using Vrms.GlobalData.Domain.Interface.File;

namespace Vrms.GlobalData.Infrastructure.Persistence.Repositories.File;

public class DocumentTypeRepository(IGlobalDbContext context) : IDocumentTypeRepository
{
    public Task<Result> Autocomplete(AutoCompleteDocumentTypeRequest request,
        CancellationToken cancellationToken)
    {
        try
        {
            var brandQuery = context.DocumentTypeEntity
                .AsQueryable()
                .Where(x =>
                    string.IsNullOrEmpty(request.DocumentType) ||
                    (!string.IsNullOrEmpty(x.DocumentType) &&
                     x.DocumentType.ToLower().Contains(request.DocumentType.ToLower())))
                .Select(x => new AutocompleteDtoDocumentType
                {
                    DocumentType = x.DocumentType,
                    DocumentTypeCode = x.DocumentCode
                })
                .Take(10)
                .ToList();
            return Task.FromResult<Result>(new Result<List<AutocompleteDtoDocumentType>>(brandQuery,
                "SUCCESS",
                "Category created successfully"));
        }
        catch (Exception e)
        {
            Console.WriteLine(e);
            throw;
        }
    }
}