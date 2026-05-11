using ASC.Model.Models;
using ASC.Web.Areas.ServiceRequests.Models;
using ASC.Web.Areas.Configuration.Models;
using AutoMapper;

namespace ASC.Web;

public class MappingProfile : Profile
{
    public MappingProfile()
    {
        CreateMap<MasterDataKey, MasterDataKeyViewModel>().ReverseMap();
        CreateMap<MasterDataValue, MasterDataValueViewModel>().ReverseMap();
        CreateMap<NewServiceRequestViewModel, ServiceRequest>();
    }
}
