using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace TechnicalServiceApp.Models
{
    public class CreateServiceRequestModel
    {
        [Required(ErrorMessage = "Talep başlığı gereklidir")]
        [Display(Name = "Talep Başlığı")]
        [StringLength(200, ErrorMessage = "Başlık en fazla 200 karakter olabilir")]
        public string Title { get; set; } = string.Empty;

        [Required(ErrorMessage = "Sorun açıklaması gereklidir")]
        [Display(Name = "Sorun Açıklaması")]
        [StringLength(2000, ErrorMessage = "Açıklama en fazla 2000 karakter olabilir")]
        public string Description { get; set; } = string.Empty;

        [Display(Name = "Ürün/Hizmet")]
        [StringLength(100)]
        public string? ProductService { get; set; }

        [Required(ErrorMessage = "Kategori seçimi gereklidir")]
        [Display(Name = "Kategori")]
        public int CategoryId { get; set; }

        [Required(ErrorMessage = "Öncelik seçimi gereklidir")]
        [Display(Name = "Öncelik")]
        public int PriorityId { get; set; }

        [Phone(ErrorMessage = "Geçerli bir telefon numarası giriniz")]
        [Display(Name = "İletişim Telefonu")]
        public string? CustomerPhone { get; set; }

        [Display(Name = "Adres")]
        [StringLength(500)]
        public string? CustomerAddress { get; set; }

        [Display(Name = "Acil Durum")]
        public bool IsEmergency { get; set; }

        [Display(Name = "Ek Notlar")]
        [StringLength(1000)]
        public string? CustomerNotes { get; set; }

        [Display(Name = "Dosya Ekleri")]
        public List<IFormFile>? Files { get; set; }

        // Navigation properties for dropdowns
        public SelectList? Categories { get; set; }
        public SelectList? Priorities { get; set; }
    }

    public class UpdateServiceRequestModel
    {
        public int ServiceRequestId { get; set; }

        [Required(ErrorMessage = "Talep başlığı gereklidir")]
        [Display(Name = "Talep Başlığı")]
        [StringLength(200)]
        public string Title { get; set; } = string.Empty;

        [Required(ErrorMessage = "Sorun açıklaması gereklidir")]
        [Display(Name = "Sorun Açıklaması")]
        [StringLength(2000)]
        public string Description { get; set; } = string.Empty;

        [Display(Name = "Ürün/Hizmet")]
        [StringLength(100)]
        public string? ProductService { get; set; }

        [Required]
        [Display(Name = "Kategori")]
        public int CategoryId { get; set; }

        [Required]
        [Display(Name = "Öncelik")]
        public int PriorityId { get; set; }

        [Required]
        [Display(Name = "Durum")]
        public int StatusId { get; set; }

        [Display(Name = "İletişim Telefonu")]
        public string? CustomerPhone { get; set; }

        [Display(Name = "Adres")]
        public string? CustomerAddress { get; set; }

        [Display(Name = "Acil Durum")]
        public bool IsEmergency { get; set; }

        [Display(Name = "Müşteri Notu")]
        public string? CustomerNotes { get; set; }

        [Display(Name = "Teknisyen Notu")]
        public string? TechnicianNotes { get; set; }

        [Display(Name = "Atanacak Personel")]
        public string? AssignedToId { get; set; }

        [Display(Name = "Hedef Tamamlanma Tarihi")]
        [DataType(DataType.DateTime)]
        public DateTime? TargetCompletionDate { get; set; }

        // Navigation properties for dropdowns
        public SelectList? Categories { get; set; }
        public SelectList? Priorities { get; set; }
        public SelectList? Statuses { get; set; }
        public SelectList? ServicePersonnel { get; set; }
    }

    public class ServiceRequestSearchModel
    {
        [Display(Name = "Arama Terimi")]
        public string? SearchTerm { get; set; }

        [Display(Name = "Kategori")]
        public int? CategoryId { get; set; }

        [Display(Name = "Öncelik")]
        public int? PriorityId { get; set; }

        [Display(Name = "Durum")]
        public int? StatusId { get; set; }

        [Display(Name = "Atanan Personel")]
        public string? AssignedToId { get; set; }

        [Display(Name = "Müşteri")]
        public string? CustomerId { get; set; }

        [Display(Name = "Başlangıç Tarihi")]
        [DataType(DataType.Date)]
        public DateTime? StartDate { get; set; }

        [Display(Name = "Bitiş Tarihi")]
        [DataType(DataType.Date)]
        public DateTime? EndDate { get; set; }

        [Display(Name = "Sadece Acil Durumlar")]
        public bool OnlyEmergency { get; set; }

        [Display(Name = "Sadece Geciken Talepler")]
        public bool OnlyOverdue { get; set; }

        [Display(Name = "Sadece Benim Taleplerim")]
        public bool OnlyMyRequests { get; set; }

        // Results
        public IEnumerable<TechnicalServiceApp.Entities.Models.ServiceRequest> ServiceRequests { get; set; } = new List<TechnicalServiceApp.Entities.Models.ServiceRequest>();

        // Navigation properties for dropdowns
        public SelectList? Categories { get; set; }
        public SelectList? Priorities { get; set; }
        public SelectList? Statuses { get; set; }
        public SelectList? ServicePersonnel { get; set; }
        public SelectList? Customers { get; set; }
    }

    public class ServiceRequestDetailsViewModel
    {
        public int ServiceRequestId { get; set; }
        public string Title { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public string? ProductService { get; set; }
        public List<string> ImageUrls { get; set; } = new List<string>();

        // Customer Info
        public string CustomerEmail { get; set; } = string.Empty;
        public string? CustomerPhone { get; set; }
        public string? CustomerAddress { get; set; }

        // Category, Priority, Status
        public string CategoryName { get; set; } = string.Empty;
        public string CategoryColorCode { get; set; } = string.Empty;
        public string CategoryIconClass { get; set; } = string.Empty;

        public string PriorityName { get; set; } = string.Empty;
        public string PriorityColorCode { get; set; } = string.Empty;
        public int PriorityLevel { get; set; }

        public string StatusName { get; set; } = string.Empty;
        public string StatusColorCode { get; set; } = string.Empty;
        public string StatusIconClass { get; set; } = string.Empty;

        // Assignment
        public string? AssignedToEmail { get; set; }

        // AI Fields
        public string? AiCategoryPrediction { get; set; }
        public int AiPriorityScore { get; set; }
        public int EstimatedResolutionHours { get; set; }
        public string? AiSolutionSuggestions { get; set; }

        // Timestamps
        public DateTime CreatedAt { get; set; }
        public DateTime UpdatedAt { get; set; }
        public DateTime? TargetCompletionDate { get; set; }
        public DateTime? ActualCompletionDate { get; set; }

        // Flags
        public bool IsEmergency { get; set; }
        public bool IsOverdue => TargetCompletionDate.HasValue && 
                                TargetCompletionDate < DateTime.Now && 
                                ActualCompletionDate == null;

        // Notes
        public string? CustomerNotes { get; set; }
        public string? TechnicianNotes { get; set; }

        // Related Data
        public List<TaskAssignmentViewModel> TaskAssignments { get; set; } = new List<TaskAssignmentViewModel>();
        public List<CommunicationLogViewModel> CommunicationLogs { get; set; } = new List<CommunicationLogViewModel>();
    }

    public class TaskAssignmentViewModel
    {
        public int TaskAssignmentId { get; set; }
        public string AssignedToEmail { get; set; } = string.Empty;
        public string AssignedByEmail { get; set; } = string.Empty;
        public DateTime AssignedAt { get; set; }
        public DateTime? StartedAt { get; set; }
        public DateTime? CompletedAt { get; set; }
        public string Status { get; set; } = string.Empty;
        public int ProgressPercentage { get; set; }
        public string? AssignmentNotes { get; set; }
        public string? CompletionNotes { get; set; }
    }

    public class CommunicationLogViewModel
    {
        public int CommunicationLogId { get; set; }
        public string Type { get; set; } = string.Empty;
        public string Recipient { get; set; } = string.Empty;
        public string? Subject { get; set; }
        public string Message { get; set; } = string.Empty;
        public DateTime SentAt { get; set; }
        public string Status { get; set; } = string.Empty;
        public bool IsAutoGenerated { get; set; }
    }

    public class ServiceRequestStatsModel
    {
        public int TotalRequests { get; set; }
        public int PendingRequests { get; set; }
        public int InProgressRequests { get; set; }
        public int CompletedRequests { get; set; }
        public int CancelledRequests { get; set; }
        public int EmergencyRequests { get; set; }
        public int OverdueRequests { get; set; }

        public double CompletionRate => TotalRequests > 0 ? (double)CompletedRequests / TotalRequests * 100 : 0;
        public double OverdueRate => TotalRequests > 0 ? (double)OverdueRequests / TotalRequests * 100 : 0;

        public List<CategoryStatsViewModel> CategoryStats { get; set; } = new List<CategoryStatsViewModel>();
        public List<PriorityStatsViewModel> PriorityStats { get; set; } = new List<PriorityStatsViewModel>();
    }
} 