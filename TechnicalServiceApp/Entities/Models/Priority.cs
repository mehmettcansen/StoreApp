using System.ComponentModel.DataAnnotations;

namespace TechnicalServiceApp.Entities.Models
{
    public class Priority
    {
        public int PriorityId { get; set; }

        [Required(ErrorMessage = "Öncelik adı gereklidir")]
        [Display(Name = "Öncelik Adı")]
        public string PriorityName { get; set; } = string.Empty;

        [Display(Name = "Açıklama")]
        public string? Description { get; set; }

        [Display(Name = "Renk Kodu")]
        public string ColorCode { get; set; } = "#28a745"; // Default green

        [Display(Name = "Seviye")]
        [Range(1, 10, ErrorMessage = "Seviye 1-10 arasında olmalıdır")]
        public int Level { get; set; } = 1; // 1=Düşük, 5=Orta, 10=Kritik

        [Display(Name = "SLA Süresi (Saat)")]
        public int SlaHours { get; set; } = 72; // Default 72 saat

        [Display(Name = "Otomatik Escalation (Saat)")]
        public int AutoEscalationHours { get; set; } = 24;

        [Display(Name = "SMS Bildirimi")]
        public bool RequiresSmsNotification { get; set; } = false;

        [Display(Name = "Email Bildirimi")]
        public bool RequiresEmailNotification { get; set; } = true;

        [Display(Name = "Aktif")]
        public bool IsActive { get; set; } = true;

        // Navigation Properties
        public ICollection<ServiceRequest> ServiceRequests { get; set; } = new List<ServiceRequest>();
    }
} 