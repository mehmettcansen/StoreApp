using TechnicalServiceApp.Entities.Models;

namespace TechnicalServiceApp.Repositories.Contracts
{
    public interface IServiceRequestRepository : IRepositoryBase<ServiceRequest>
    {
        IQueryable<ServiceRequest> GetAllServiceRequests(bool trackChanges);
        IQueryable<ServiceRequest> GetServiceRequestsWithDetails(bool trackChanges);
        ServiceRequest? GetServiceRequestById(int id, bool trackChanges);
        ServiceRequest? GetServiceRequestWithDetails(int id, bool trackChanges);
        
        // Customer specific
        IQueryable<ServiceRequest> GetServiceRequestsByCustomer(string customerId, bool trackChanges);
        
        // Service Personnel specific  
        IQueryable<ServiceRequest> GetServiceRequestsByAssignee(string assigneeId, bool trackChanges);
        
        // Status and Priority filtering
        IQueryable<ServiceRequest> GetServiceRequestsByStatus(int statusId, bool trackChanges);
        IQueryable<ServiceRequest> GetServiceRequestsByPriority(int priorityId, bool trackChanges);
        IQueryable<ServiceRequest> GetServiceRequestsByCategory(int categoryId, bool trackChanges);
        
        // Emergency and overdue
        IQueryable<ServiceRequest> GetEmergencyRequests(bool trackChanges);
        IQueryable<ServiceRequest> GetOverdueRequests(bool trackChanges);
        
        // Statistics
        int GetTotalRequestsCount();
        int GetPendingRequestsCount();
        int GetCompletedRequestsCount();
        int GetRequestsCountByCategory(int categoryId);
        
        // CRUD operations
        void CreateServiceRequest(ServiceRequest serviceRequest);
        void UpdateServiceRequest(ServiceRequest serviceRequest);
        void DeleteServiceRequest(ServiceRequest serviceRequest);
    }
} 