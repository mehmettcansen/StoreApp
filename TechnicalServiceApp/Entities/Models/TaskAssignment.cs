using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Identity;

namespace TechnicalServiceApp.Entities.Models
{
    public class TaskAssignment
    {
        public int TaskAssignmentId { get; set; }

        // Foreign Keys
        public int ServiceRequestId { get; set; }
        public string AssignedToId { get; set; } = string.Empty; // IdentityUser ID
        public string AssignedById { get; set; } = string.Empty; // IdentityUser ID (Kim atadı)

        // Assignment Details
        [Display(Name = "Atama Tarihi")]
        public DateTime AssignedAt { get; set; } = DateTime.Now;

        [Display(Name = "Başlangıç Tarihi")]
        public DateTime? StartedAt { get; set; }

        [Display(Name = "Tamamlanma Tarihi")]
        public DateTime? CompletedAt { get; set; }

        [Display(Name = "Planlanan Başlangıç")]
        public DateTime PlannedStartDate { get; set; }

        [Display(Name = "Planlanan Bitiş")]
        public DateTime PlannedEndDate { get; set; }

        [Display(Name = "Atama Notu")]
        public string? AssignmentNotes { get; set; }

        [Display(Name = "Tamamlanma Notu")]
        public string? CompletionNotes { get; set; }

        [Display(Name = "Durum")]
        public AssignmentStatus Status { get; set; } = AssignmentStatus.Assigned;

        [Display(Name = "İlerleme Yüzdesi")]
        [Range(0, 100)]
        public int ProgressPercentage { get; set; } = 0;

        [Display(Name = "Harcanan Süre (Dakika)")]
        public int TimeSpentMinutes { get; set; } = 0;

        [Display(Name = "AI Tahmini")]
        public bool IsAiAssigned { get; set; } = false;

        [Display(Name = "AI Güven Skoru")]
        [Range(0, 100)]
        public int AiConfidenceScore { get; set; } = 0;

        // Navigation Properties
        public ServiceRequest ServiceRequest { get; set; } = null!;
        public IdentityUser AssignedTo { get; set; } = null!;
        public IdentityUser AssignedBy { get; set; } = null!;
    }

    public enum AssignmentStatus
    {
        [Display(Name = "Atandı")]
        Assigned = 1,
        [Display(Name = "Başladı")]
        InProgress = 2,
        [Display(Name = "Beklemede")]
        OnHold = 3,
        [Display(Name = "Tamamlandı")]
        Completed = 4,
        [Display(Name = "İptal Edildi")]
        Cancelled = 5,
        [Display(Name = "Yeniden Atandı")]
        Reassigned = 6
    }
} 