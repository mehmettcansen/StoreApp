using System.ComponentModel.DataAnnotations;

namespace TechnicalServiceApp.Entities.Models
{
    public class Category
    {
        public int CategoryId { get; set; }

        [Required(ErrorMessage = "Kategori adı gereklidir")]
        [Display(Name = "Kategori Adı")]
        public string CategoryName { get; set; } = string.Empty;

        [Display(Name = "Açıklama")]
        public string? Description { get; set; }

        [Display(Name = "Renk Kodu")]
        public string? ColorCode { get; set; } = "#007bff"; // Default bootstrap primary

        [Display(Name = "İkon")]
        public string? IconClass { get; set; } = "fas fa-tools"; // Default FontAwesome icon

        [Display(Name = "Aktif")]
        public bool IsActive { get; set; } = true;

        [Display(Name = "Sıralama")]
        public int SortOrder { get; set; } = 0;

        [Display(Name = "Ortalama Çözüm Süresi (Saat)")]
        public int AverageResolutionHours { get; set; } = 24;

        [Display(Name = "Uzmanlık Gerektiren")]
        public bool RequiresSpecialization { get; set; } = false;

        // Navigation Properties
        public ICollection<ServiceRequest> ServiceRequests { get; set; } = new List<ServiceRequest>();
    }
} 