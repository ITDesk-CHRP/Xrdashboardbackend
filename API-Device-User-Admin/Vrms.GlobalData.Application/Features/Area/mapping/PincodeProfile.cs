using AutoMapper;
using Vrms.GlobalData.Application.Features.Area.Query.Autocomplete;
using Vrms.GlobalData.Domain.Models.Area;

namespace Vrms.GlobalData.Application.Features.Area.mapping;

public class PincodeProfile : Profile
{
    public PincodeProfile()
    {
        CreateMap<AutoCompletePincodeQuery, AutoCompleteGlobalPincodeRequest>().ReverseMap();
        CreateMap<AutoCompleteCityQuery, AutoCompleteCityRequest>().ReverseMap();
    }
}