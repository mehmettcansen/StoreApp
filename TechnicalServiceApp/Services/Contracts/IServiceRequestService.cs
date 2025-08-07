using TechnicalServiceApp.Entities.Models;
using TechnicalServiceApp.Models;

namespace TechnicalServiceApp.Services.Contracts
{
    public interface IServiceRequestService
    {
        // Basic CRUD
        Task<ServiceRequest?> GetServiceRequestByIdAsync(int id);
        Task<ServiceRequest?> GetServiceRequestWithDetailsAsync(int id);
        Task<IEnumerable<ServiceRequest>> GetAllServiceRequestsAsync();
        Task<IEnumerable<ServiceRequest>> GetServiceRequestsWithDetailsAsync();
        
        // Customer specific
        Task<IEnumerable<ServiceRequest>> GetServiceRequestsByCustomerAsync(string customerId);
        
        // Service Personnel specific
        Task<IEnumerable<ServiceRequest>> GetServiceRequestsByAssigneeAsync(string assigneeId);
        
        // Filtering methods
        Task<IEnumerable<ServiceRequest>> GetServiceRequestsByStatusAsync(int statusId);
        Task<IEnumerable<ServiceRequest>> GetServiceRequestsByPriorityAsync(int priorityId);
        Task<IEnumerable<ServiceRequest>> GetServiceRequestsByCategoryAsync(int categoryId);
        Task<IEnumerable<ServiceRequest>> GetEmergencyRequestsAsync();
        Task<IEnumerable<ServiceRequest>> GetOverdueRequestsAsync();
        
        // Search and filter
        Task<IEnumerable<ServiceRequest>> SearchServiceRequestsAsync(ServiceRequestSearchModel searchModel);
        
        // Statistics
        Task<ServiceRequestStatsModel> GetServiceRequestStatsAsync();
        
        // CRUD operations
        Task<ServiceRequest> CreateServiceRequestAsync(CreateServiceRequestModel model, string customerId);
        Task<ServiceRequest> UpdateServiceRequestAsync(int id, UpdateServiceRequestModel model);
        Task<bool> DeleteServiceRequestAsync(int id);
        
        // Status management
        Task<bool> UpdateServiceRequestStatusAsync(int id, int statusId, string? notes = null);
        Task<bool> AssignServiceRequestAsync(int id, string assigneeId, string assignedById);
        Task<bool> CompleteServiceRequestAsync(int id, string completionNotes);
        
        // AI Enhancement methods (to be implemented later)
        Task<string> AnalyzeServiceRequestAsync(string description);
        Task<int> PredictPriorityAsync(string description);
        Task<List<string>> GetSolutionSuggestionsAsync(string description, int categoryId);
    }
} 