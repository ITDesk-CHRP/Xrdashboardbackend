using AutoMapper;
using Avinyacrm.GlobalData.Domain.Models.File;
using MediatR;
using Vrms.Common.Error.Result;
using Vrms.GlobalData.Domain.Interface.File;

namespace Vrms.GlobalData.Application.Features.File.Query.Autocomplete;

public class AutoCompleteDocumentTypeQuery : IRequest<Result>
{
    public string? DocumentType { get; init; } = "";

    internal class AutoCompleteDocumentTypeQueryHandler(
        IDocumentTypeRepository documentTypeRepository,
        IMapper mapper,
        IHub sentryHub
    )
        : IRequestHandler<AutoCompleteDocumentTypeQuery, Result>
    {
        private readonly IMapper _mapper = mapper;

        public async Task<Result> Handle(AutoCompleteDocumentTypeQuery request, CancellationToken cancellationToken)
        {
            var autoCompleteDocumentRequest = mapper.Map<AutoCompleteDocumentTypeRequest>(request);
            var result = await documentTypeRepository.Autocomplete(autoCompleteDocumentRequest, cancellationToken);
            return result;
        }
    }
}