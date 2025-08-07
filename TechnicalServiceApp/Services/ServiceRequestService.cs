using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Identity;
using TechnicalServiceApp.Entities.Models;
using TechnicalServiceApp.Models;
using TechnicalServiceApp.Repositories.Contracts;
using TechnicalServiceApp.Services.Contracts;
using System.Text.Json;

namespace TechnicalServiceApp.Services
{
    public class ServiceRequestService : IServiceRequestService
    {
        private readonly IRepositoryManager _repositoryManager;
        private readonly UserManager<IdentityUser> _userManager;
        private readonly IWebHostEnvironment _environment;
        private readonly IAiService _aiService;

        public ServiceRequestService(
            IRepositoryManager repositoryManager, 
            UserManager<IdentityUser> userManager,
            IWebHostEnvironment environment,
            IAiService aiService)
        {
            _repositoryManager = repositoryManager;
            _userManager = userManager;
            _environment = environment;
            _aiService = aiService;
        }

        public async Task<ServiceRequest?> GetServiceRequestByIdAsync(int id)
        {
            return await Task.FromResult(_repositoryManager.ServiceRequest.GetServiceRequestById(id, false));
        }

        public async Task<ServiceRequest?> GetServiceRequestWithDetailsAsync(int id)
        {
            return await Task.FromResult(_repositoryManager.ServiceRequest.GetServiceRequestWithDetails(id, false));
        }

        public async Task<IEnumerable<ServiceRequest>> GetAllServiceRequestsAsync()
        {
            return await Task.FromResult(_repositoryManager.ServiceRequest.GetAllServiceRequests(false).ToList());
        }

        public async Task<IEnumerable<ServiceRequest>> GetServiceRequestsWithDetailsAsync()
        {
            return await Task.FromResult(_repositoryManager.ServiceRequest.GetServiceRequestsWithDetails(false).ToList());
        }

        public async Task<IEnumerable<ServiceRequest>> GetServiceRequestsByCustomerAsync(string customerId)
        {
            return await Task.FromResult(_repositoryManager.ServiceRequest.GetServiceRequestsByCustomer(customerId, false).ToList());
        }

        public async Task<IEnumerable<ServiceRequest>> GetServiceRequestsByAssigneeAsync(string assigneeId)
        {
            return await Task.FromResult(_repositoryManager.ServiceRequest.GetServiceRequestsByAssignee(assigneeId, false).ToList());
        }

        public async Task<IEnumerable<ServiceRequest>> GetServiceRequestsByStatusAsync(int statusId)
        {
            return await Task.FromResult(_repositoryManager.ServiceRequest.GetServiceRequestsByStatus(statusId, false).ToList());
        }

        public async Task<IEnumerable<ServiceRequest>> GetServiceRequestsByPriorityAsync(int priorityId)
        {
            return await Task.FromResult(_repositoryManager.ServiceRequest.GetServiceRequestsByPriority(priorityId, false).ToList());
        }

        public async Task<IEnumerable<ServiceRequest>> GetServiceRequestsByCategoryAsync(int categoryId)
        {
            return await Task.FromResult(_repositoryManager.ServiceRequest.GetServiceRequestsByCategory(categoryId, false).ToList());
        }

        public async Task<IEnumerable<ServiceRequest>> GetEmergencyRequestsAsync()
        {
            return await Task.FromResult(_repositoryManager.ServiceRequest.GetEmergencyRequests(false).ToList());
        }

        public async Task<IEnumerable<ServiceRequest>> GetOverdueRequestsAsync()
        {
            return await Task.FromResult(_repositoryManager.ServiceRequest.GetOverdueRequests(false).ToList());
        }

        public async Task<IEnumerable<ServiceRequest>> SearchServiceRequestsAsync(ServiceRequestSearchModel searchModel)
        {
            var query = _repositoryManager.ServiceRequest.GetServiceRequestsWithDetails(false);

            // Apply filters
            if (!string.IsNullOrEmpty(searchModel.SearchTerm))
            {
                query = query.Where(sr => sr.Title.Contains(searchModel.SearchTerm) ||
                                        sr.Description.Contains(searchModel.SearchTerm) ||
                                        sr.Customer.Email!.Contains(searchModel.SearchTerm));
            }

            if (searchModel.CategoryId.HasValue)
            {
                query = query.Where(sr => sr.CategoryId == searchModel.CategoryId.Value);
            }

            if (searchModel.PriorityId.HasValue)
            {
                query = query.Where(sr => sr.PriorityId == searchModel.PriorityId.Value);
            }

            if (searchModel.StatusId.HasValue)
            {
                query = query.Where(sr => sr.StatusId == searchModel.StatusId.Value);
            }

            if (!string.IsNullOrEmpty(searchModel.AssignedToId))
            {
                query = query.Where(sr => sr.AssignedToId == searchModel.AssignedToId);
            }

            if (!string.IsNullOrEmpty(searchModel.CustomerId))
            {
                query = query.Where(sr => sr.CustomerId == searchModel.CustomerId);
            }

            if (searchModel.StartDate.HasValue)
            {
                query = query.Where(sr => sr.CreatedAt.Date >= searchModel.StartDate.Value.Date);
            }

            if (searchModel.EndDate.HasValue)
            {
                query = query.Where(sr => sr.CreatedAt.Date <= searchModel.EndDate.Value.Date);
            }

            if (searchModel.OnlyEmergency)
            {
                query = query.Where(sr => sr.IsEmergency || sr.Priority.Level >= 8);
            }

            if (searchModel.OnlyOverdue)
            {
                var now = DateTime.Now;
                query = query.Where(sr => sr.TargetCompletionDate.HasValue &&
                                        sr.TargetCompletionDate < now &&
                                        !sr.Status.IsCompletedStatus);
            }

            return await Task.FromResult(query.ToList());
        }

        public async Task<ServiceRequestStatsModel> GetServiceRequestStatsAsync()
        {
            var stats = new ServiceRequestStatsModel
            {
                TotalRequests = _repositoryManager.ServiceRequest.GetTotalRequestsCount(),
                PendingRequests = _repositoryManager.ServiceRequest.GetPendingRequestsCount(),
                CompletedRequests = _repositoryManager.ServiceRequest.GetCompletedRequestsCount()
            };

            // Add more detailed statistics here
            return await Task.FromResult(stats);
        }

        public async Task<ServiceRequest> CreateServiceRequestAsync(CreateServiceRequestModel model, string customerId)
        {
            var serviceRequest = new ServiceRequest
            {
                Title = model.Title,
                Description = model.Description,
                ProductService = model.ProductService,
                CategoryId = model.CategoryId,
                PriorityId = model.PriorityId,
                StatusId = 1, // "Yeni" status
                CustomerId = customerId,
                CustomerPhone = model.CustomerPhone,
                CustomerAddress = model.CustomerAddress,
                IsEmergency = model.IsEmergency,
                CustomerNotes = model.CustomerNotes,
                CreatedAt = DateTime.Now,
                UpdatedAt = DateTime.Now
            };

            // Handle file uploads
            if (model.Files != null && model.Files.Any())
            {
                var imageUrls = await SaveUploadedFilesAsync(model.Files);
                serviceRequest.ImageUrls = JsonSerializer.Serialize(imageUrls);
            }

            // AI Enhancement with Gemini
            try
            {
                var aiAnalysis = await _aiService.AnalyzeServiceRequestAsync(model.Title, model.Description, model.ProductService);
                
                // Use AI predictions if confidence is high enough
                if (aiAnalysis.CategoryConfidence > 70)
                {
                    serviceRequest.CategoryId = aiAnalysis.PredictedCategoryId;
                }
                
                if (aiAnalysis.PriorityConfidence > 70)
                {
                    serviceRequest.PriorityId = aiAnalysis.PredictedPriorityId;
                }
                
                serviceRequest.AiCategoryPrediction = aiAnalysis.Summary;
                serviceRequest.AiPriorityScore = aiAnalysis.PriorityConfidence;
                serviceRequest.EstimatedResolutionHours = aiAnalysis.EstimatedResolutionHours;
                serviceRequest.AiSolutionSuggestions = JsonSerializer.Serialize(aiAnalysis.SolutionSuggestions);
                serviceRequest.IsEmergency = aiAnalysis.IsEmergency || model.IsEmergency;
            }
            catch
            {
                // Fallback to original logic
                serviceRequest.AiPriorityScore = await PredictPriorityAsync(model.Description);
                serviceRequest.EstimatedResolutionHours = CalculateEstimatedResolutionTime(model.CategoryId, model.PriorityId);
            }

            _repositoryManager.ServiceRequest.CreateServiceRequest(serviceRequest);
            _repositoryManager.Save();

            return serviceRequest;
        }

        public async Task<ServiceRequest> UpdateServiceRequestAsync(int id, UpdateServiceRequestModel model)
        {
            var serviceRequest = _repositoryManager.ServiceRequest.GetServiceRequestById(id, true);
            if (serviceRequest == null)
                throw new ArgumentException("Service request not found");

            serviceRequest.Title = model.Title;
            serviceRequest.Description = model.Description;
            serviceRequest.ProductService = model.ProductService;
            serviceRequest.CategoryId = model.CategoryId;
            serviceRequest.PriorityId = model.PriorityId;
            serviceRequest.StatusId = model.StatusId;
            serviceRequest.CustomerPhone = model.CustomerPhone;
            serviceRequest.CustomerAddress = model.CustomerAddress;
            serviceRequest.IsEmergency = model.IsEmergency;
            serviceRequest.CustomerNotes = model.CustomerNotes;
            serviceRequest.TechnicianNotes = model.TechnicianNotes;
            serviceRequest.AssignedToId = model.AssignedToId;
            serviceRequest.TargetCompletionDate = model.TargetCompletionDate;
            serviceRequest.UpdatedAt = DateTime.Now;

            _repositoryManager.ServiceRequest.UpdateServiceRequest(serviceRequest);
            _repositoryManager.Save();

            return await Task.FromResult(serviceRequest);
        }

        public async Task<bool> DeleteServiceRequestAsync(int id)
        {
            var serviceRequest = _repositoryManager.ServiceRequest.GetServiceRequestById(id, false);
            if (serviceRequest == null)
                return false;

            _repositoryManager.ServiceRequest.DeleteServiceRequest(serviceRequest);
            _repositoryManager.Save();

            return await Task.FromResult(true);
        }

        public async Task<bool> UpdateServiceRequestStatusAsync(int id, int statusId, string? notes = null)
        {
            var serviceRequest = _repositoryManager.ServiceRequest.GetServiceRequestById(id, true);
            if (serviceRequest == null)
                return false;

            serviceRequest.StatusId = statusId;
            serviceRequest.UpdatedAt = DateTime.Now;

            if (!string.IsNullOrEmpty(notes))
            {
                serviceRequest.TechnicianNotes = notes;
            }

            _repositoryManager.ServiceRequest.UpdateServiceRequest(serviceRequest);
            _repositoryManager.Save();

            return await Task.FromResult(true);
        }

        public async Task<bool> AssignServiceRequestAsync(int id, string assigneeId, string assignedById)
        {
            var serviceRequest = _repositoryManager.ServiceRequest.GetServiceRequestById(id, true);
            if (serviceRequest == null)
                return false;

            serviceRequest.AssignedToId = assigneeId;
            serviceRequest.UpdatedAt = DateTime.Now;

            // Update status to "Atandı" if currently "Yeni" or "İnceleniyor"
            if (serviceRequest.StatusId <= 2)
            {
                serviceRequest.StatusId = 3; // "Atandı"
            }

            _repositoryManager.ServiceRequest.UpdateServiceRequest(serviceRequest);
            _repositoryManager.Save();

            return await Task.FromResult(true);
        }

        public async Task<bool> CompleteServiceRequestAsync(int id, string completionNotes)
        {
            var serviceRequest = _repositoryManager.ServiceRequest.GetServiceRequestById(id, true);
            if (serviceRequest == null)
                return false;

            serviceRequest.StatusId = 7; // "Tamamlandı"
            serviceRequest.ActualCompletionDate = DateTime.Now;
            serviceRequest.TechnicianNotes = completionNotes;
            serviceRequest.UpdatedAt = DateTime.Now;

            _repositoryManager.ServiceRequest.UpdateServiceRequest(serviceRequest);
            _repositoryManager.Save();

            return await Task.FromResult(true);
        }

        // AI enhanced methods using Gemini
        public async Task<string> AnalyzeServiceRequestAsync(string description)
        {
            try
            {
                var analysis = await _aiService.AnalyzeServiceRequestAsync("", description);
                return analysis.Summary;
            }
            catch
            {
                return "AI analizi: Teknik destek talebi olarak değerlendirildi.";
            }
        }

        public async Task<int> PredictPriorityAsync(string description)
        {
            try
            {
                return await _aiService.PredictPriorityAsync("", description);
            }
            catch
            {
                // Fallback to keyword-based prediction
                var urgentKeywords = new[] { "acil", "çalışmıyor", "kritik", "sistem çöktü", "hata", "bozuk" };
                var normalKeywords = new[] { "yavaş", "sorun", "problem", "güncelleme" };

                var lowerDescription = description.ToLowerInvariant();

                if (urgentKeywords.Any(keyword => lowerDescription.Contains(keyword)))
                    return 8; // High priority
                
                if (normalKeywords.Any(keyword => lowerDescription.Contains(keyword)))
                    return 5; // Normal priority

                return 3; // Low priority
            }
        }

        public async Task<List<string>> GetSolutionSuggestionsAsync(string description, int categoryId)
        {
            try
            {
                return await _aiService.GetSolutionSuggestionsAsync("", description, categoryId);
            }
            catch
            {
                return new List<string>
                {
                    "Sistem yeniden başlatmayı deneyin",
                    "Güncellemeleri kontrol edin",
                    "Antivirus taraması yapın",
                    "Teknik destek ile iletişime geçin"
                };
            }
        }

        private async Task<List<string>> SaveUploadedFilesAsync(List<IFormFile> files)
        {
            var imageUrls = new List<string>();
            var uploadPath = Path.Combine(_environment.WebRootPath, "uploads");

            if (!Directory.Exists(uploadPath))
            {
                Directory.CreateDirectory(uploadPath);
            }

            foreach (var file in files)
            {
                if (file.Length > 0)
                {
                    var fileName = $"{Guid.NewGuid()}{Path.GetExtension(file.FileName)}";
                    var filePath = Path.Combine(uploadPath, fileName);

                    using (var stream = new FileStream(filePath, FileMode.Create))
                    {
                        await file.CopyToAsync(stream);
                    }

                    imageUrls.Add($"/uploads/{fileName}");
                }
            }

            return imageUrls;
        }

        private int CalculateEstimatedResolutionTime(int categoryId, int priorityId)
        {
            // Simple estimation based on category and priority
            var baseHours = categoryId switch
            {
                1 => 4,  // Bilgisayar Arızaları
                2 => 2,  // Yazıcı Problemleri
                3 => 1,  // Ağ Bağlantısı
                4 => 3,  // Yazılım Kurulumu
                5 => 6,  // Donanım Arızası
                _ => 4
            };

            var priorityMultiplier = priorityId switch
            {
                1 => 1.5,  // Düşük
                2 => 1.0,  // Normal
                3 => 0.7,  // Yüksek
                4 => 0.4,  // Acil
                5 => 0.2,  // Kritik
                _ => 1.0
            };

            return (int)(baseHours * priorityMultiplier);
        }
    }
} 