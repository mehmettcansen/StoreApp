using Microsoft.EntityFrameworkCore;
using TechnicalServiceApp.Entities.Models;
using TechnicalServiceApp.Repositories.Contracts;

namespace TechnicalServiceApp.Repositories
{
    public class ServiceRequestRepository : RepositoryBase<ServiceRequest>, IServiceRequestRepository
    {
        public ServiceRequestRepository(RepositoryContext context) : base(context)
        {
        }

        public IQueryable<ServiceRequest> GetAllServiceRequests(bool trackChanges)
        {
            return FindAll(trackChanges)
                .OrderByDescending(sr => sr.CreatedAt);
        }

        public IQueryable<ServiceRequest> GetServiceRequestsWithDetails(bool trackChanges)
        {
            var query = trackChanges ? _context.ServiceRequests : _context.ServiceRequests.AsNoTracking();
            
            return query
                .Include(sr => sr.Customer)
                .Include(sr => sr.AssignedTo)
                .Include(sr => sr.Category)
                .Include(sr => sr.Priority)
                .Include(sr => sr.Status)
                .Include(sr => sr.TaskAssignments)
                .Include(sr => sr.CommunicationLogs)
                .OrderByDescending(sr => sr.CreatedAt);
        }

        public ServiceRequest? GetServiceRequestById(int id, bool trackChanges)
        {
            return FindByCondition(sr => sr.ServiceRequestId == id, trackChanges);
        }

        public ServiceRequest? GetServiceRequestWithDetails(int id, bool trackChanges)
        {
            var query = trackChanges ? _context.ServiceRequests : _context.ServiceRequests.AsNoTracking();
            
            return query
                .Include(sr => sr.Customer)
                .Include(sr => sr.AssignedTo)
                .Include(sr => sr.Category)
                .Include(sr => sr.Priority)
                .Include(sr => sr.Status)
                .Include(sr => sr.TaskAssignments)
                    .ThenInclude(ta => ta.AssignedTo)
                .Include(sr => sr.TaskAssignments)
                    .ThenInclude(ta => ta.AssignedBy)
                .Include(sr => sr.CommunicationLogs)
                    .ThenInclude(cl => cl.User)
                .FirstOrDefault(sr => sr.ServiceRequestId == id);
        }

        public IQueryable<ServiceRequest> GetServiceRequestsByCustomer(string customerId, bool trackChanges)
        {
            return GetServiceRequestsWithDetails(trackChanges)
                .Where(sr => sr.CustomerId == customerId);
        }

        public IQueryable<ServiceRequest> GetServiceRequestsByAssignee(string assigneeId, bool trackChanges)
        {
            return GetServiceRequestsWithDetails(trackChanges)
                .Where(sr => sr.AssignedToId == assigneeId);
        }

        public IQueryable<ServiceRequest> GetServiceRequestsByStatus(int statusId, bool trackChanges)
        {
            return GetServiceRequestsWithDetails(trackChanges)
                .Where(sr => sr.StatusId == statusId);
        }

        public IQueryable<ServiceRequest> GetServiceRequestsByPriority(int priorityId, bool trackChanges)
        {
            return GetServiceRequestsWithDetails(trackChanges)
                .Where(sr => sr.PriorityId == priorityId);
        }

        public IQueryable<ServiceRequest> GetServiceRequestsByCategory(int categoryId, bool trackChanges)
        {
            return GetServiceRequestsWithDetails(trackChanges)
                .Where(sr => sr.CategoryId == categoryId);
        }

        public IQueryable<ServiceRequest> GetEmergencyRequests(bool trackChanges)
        {
            return GetServiceRequestsWithDetails(trackChanges)
                .Where(sr => sr.IsEmergency || sr.Priority.Level >= 8);
        }

        public IQueryable<ServiceRequest> GetOverdueRequests(bool trackChanges)
        {
            var now = DateTime.Now;
            return GetServiceRequestsWithDetails(trackChanges)
                .Where(sr => sr.TargetCompletionDate.HasValue && 
                           sr.TargetCompletionDate < now &&
                           !sr.Status.IsCompletedStatus);
        }

        public int GetTotalRequestsCount()
        {
            return _context.ServiceRequests.Count();
        }

        public int GetPendingRequestsCount()
        {
            return _context.ServiceRequests
                .Count(sr => !sr.Status.IsCompletedStatus && !sr.Status.IsCancelledStatus);
        }

        public int GetCompletedRequestsCount()
        {
            return _context.ServiceRequests
                .Count(sr => sr.Status.IsCompletedStatus);
        }

        public int GetRequestsCountByCategory(int categoryId)
        {
            return _context.ServiceRequests
                .Count(sr => sr.CategoryId == categoryId);
        }

        public void CreateServiceRequest(ServiceRequest serviceRequest)
        {
            Create(serviceRequest);
        }

        public void UpdateServiceRequest(ServiceRequest serviceRequest)
        {
            Update(serviceRequest);
        }

        public void DeleteServiceRequest(ServiceRequest serviceRequest)
        {
            Remove(serviceRequest);
        }
    }
} 