using ASC.Model.Models;

namespace ASC.Web.Areas.ServiceRequests.Models;

public class DashboardViewModel
{
    public List<ServiceRequest> Requests { get; set; } = new();
}
