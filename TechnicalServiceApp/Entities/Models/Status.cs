using System.ComponentModel.DataAnnotations;

namespace TechnicalServiceApp.Entities.Models
{
    public class Status
    {
        public int StatusId { get; set; }

        [Required(ErrorMessage = "Durum adı gereklidir")]
        [Display(Name = "Durum Adı")]
        public string StatusName { get; set; } = string.Empty;

        [Display(Name = "Açıklama")]
        public string? Description { get; set; }

        [Display(Name = "Renk Kodu")]
        public string ColorCode { get; set; } = "#6c757d"; // Default gray

        [Display(Name = "İkon")]
        public string IconClass { get; set; } = "fas fa-clock"; // Default clock icon

        [Display(Name = "Sıralama")]
        public int SortOrder { get; set; } = 0;

        [Display(Name = "Aktif Durum")]
        public bool IsActive { get; set; } = true;

        [Display(Name = "Başlangıç Durumu")]
        public bool IsInitialStatus { get; set; } = false;

        [Display(Name = "Tamamlanma Durumu")]
        public bool IsCompletedStatus { get; set; } = false;

        [Display(Name = "İptal Durumu")]
        public bool IsCancelledStatus { get; set; } = false;

        [Display(Name = "Müşteri Bildirimi")]
        public bool NotifyCustomer { get; set; } = true;

        [Display(Name = "Bildiri Şablonu")]
        public string? NotificationTemplate { get; set; }

        // Navigation Properties
        public ICollection<ServiceRequest> ServiceRequests { get; set; } = new List<ServiceRequest>();
    }
} 