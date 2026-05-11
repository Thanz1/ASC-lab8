using ASC.Business.Interfaces;
using ASC.DataAccess.Interfaces;
using ASC.Model.Models;

namespace ASC.Business;

public class ServiceRequestOperations : IServiceRequestOperations
{
    private readonly IUnitOfWork _unitOfWork;

    public ServiceRequestOperations(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }

    public async Task<bool> CreateAsync(ServiceRequest serviceRequest)
    {
        await _unitOfWork.Repository<ServiceRequest>().AddAsync(serviceRequest);
        return _unitOfWork.CommitTransaction() > 0;
    }

    public async Task<List<ServiceRequest>> GetDashboardRequestsAsync(string userEmail, IList<string> roles)
    {
        var predicate = Queries.BuildDashboardFilter(userEmail, roles);
        var data = await _unitOfWork.Repository<ServiceRequest>().FindAllByAsync(predicate);
        return data.OrderByDescending(x => x.RequestedDate ?? x.CreatedDate).ToList();
    }
    public async Task<bool> UpdateAsync(ServiceRequest serviceRequest)
    {
        // Cập nhật thực thể vào Repository dựa trên PartitionKey và RowKey
        await _unitOfWork.Repository<ServiceRequest>().UpdateAsync(serviceRequest, serviceRequest.PartitionKey, serviceRequest.RowKey);

        // Trả về true nếu có ít nhất 1 dòng trong DB bị ảnh hưởng
        return _unitOfWork.CommitTransaction() > 0;
    }
}
