using AutoMapper;
using Avinyacrm.GlobalData.Domain.Models.File;
using Vrms.GlobalData.Application.Features.File.Query.Autocomplete;

namespace Vrms.GlobalData.Application.Features.File.mapping;

public class DocumentTypeProfile : Profile
{
    public DocumentTypeProfile()
    {
        CreateMap<AutoCompleteDocumentTypeQuery, AutoCompleteDocumentTypeRequest>().ReverseMap();
    }
}