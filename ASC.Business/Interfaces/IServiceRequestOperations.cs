using ASC.Model.Models;

namespace ASC.Business.Interfaces;

public interface IServiceRequestOperations
{
    Task<bool> CreateAsync(ServiceRequest serviceRequest);
    Task<List<ServiceRequest>> GetDashboardRequestsAsync(string userEmail, IList<string> roles);
    Task<bool> UpdateAsync(ServiceRequest serviceRequest);
}
