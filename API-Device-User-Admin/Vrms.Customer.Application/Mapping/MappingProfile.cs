using AutoMapper;
using Vrms.Customer.Application.Features.Employee.Query.Edit;
using Vrms.Customer.Application.Features.Master.Department.Query.Autocomplete;
using Vrms.Customer.Application.Features.Master.Designation.Query.Autocomplete;
using Vrms.Customer.Application.Features.ResultDetail.Query.ResultDetail;
using Vrms.Customer.Domain.Models.master;
using Vrms.Customer.Domain.Models.ResultDetail;

namespace Vrms.Customer.Application.Mapping;

public class MappingProfile:Profile
{
    public MappingProfile()
    {
        CreateMap<AutoCompleteDepartmentQuery, AutoCompleteDepartmentRequest>().ReverseMap();
        CreateMap<AutoCompleteDesignationQuery, AutoCompleteDesignationRequest>().ReverseMap();
        CreateMap<EditEmployeeQuery, EditEmployeeRequest>().ReverseMap();
        CreateMap<ResultDetailQuery, ResultRequest>().ReverseMap();
    }

}