using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Identity;

namespace TechnicalServiceApp.Entities.Models
{
    public class ServiceRequest
    {
        public int ServiceRequestId { get; set; }

        [Required(ErrorMessage = "Başlık gereklidir")]
        [Display(Name = "Talep Başlığı")]
        public string Title { get; set; } = string.Empty;

        [Required(ErrorMessage = "Açıklama gereklidir")]
        [Display(Name = "Sorun Açıklaması")]
        public string Description { get; set; } = string.Empty;

        [Display(Name = "Ürün/Hizmet")]
        public string? ProductService { get; set; }

        [Display(Name = "Görsel Ekleri")]
        public string? ImageUrls { get; set; } // JSON array olarak saklanacak

        // Foreign Keys
        public int CategoryId { get; set; }
        public int PriorityId { get; set; }
        public int StatusId { get; set; }
        public string CustomerId { get; set; } = string.Empty;
        public string? AssignedToId { get; set; } // ServicePersonnel ID

        // Navigation Properties
        public Category Category { get; set; } = null!;
        public Priority Priority { get; set; } = null!;
        public Status Status { get; set; } = null!;
        public IdentityUser Customer { get; set; } = null!;
        public IdentityUser? AssignedTo { get; set; }

        // AI Enhanced Fields
        [Display(Name = "AI Kategori Tahmini")]
        public string? AiCategoryPrediction { get; set; }

        [Display(Name = "AI Öncelik Skoru")]
        [Range(1, 10)]
        public int AiPriorityScore { get; set; } = 5;

        [Display(Name = "Tahmini Çözüm Süresi (saat)")]
        public int EstimatedResolutionHours { get; set; }

        [Display(Name = "AI Çözüm Önerileri")]
        public string? AiSolutionSuggestions { get; set; }

        // Timestamps
        [Display(Name = "Oluşturulma Tarihi")]
        public DateTime CreatedAt { get; set; } = DateTime.Now;

        [Display(Name = "Güncellenme Tarihi")]
        public DateTime UpdatedAt { get; set; } = DateTime.Now;

        [Display(Name = "Hedef Tamamlanma Tarihi")]
        public DateTime? TargetCompletionDate { get; set; }

        [Display(Name = "Gerçek Tamamlanma Tarihi")]
        public DateTime? ActualCompletionDate { get; set; }

        // Additional Fields
        [Display(Name = "Müşteri Telefonu")]
        public string? CustomerPhone { get; set; }

        [Display(Name = "Müşteri Adresi")]
        public string? CustomerAddress { get; set; }

        [Display(Name = "Acil Durum")]
        public bool IsEmergency { get; set; } = false;

        [Display(Name = "Müşteri Notu")]
        public string? CustomerNotes { get; set; }

        [Display(Name = "Teknisyen Notu")]
        public string? TechnicianNotes { get; set; }

        // Relations
        public ICollection<TaskAssignment> TaskAssignments { get; set; } = new List<TaskAssignment>();
        public ICollection<CommunicationLog> CommunicationLogs { get; set; } = new List<CommunicationLog>();
    }
} 