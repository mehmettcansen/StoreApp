using System.ComponentModel.DataAnnotations;

namespace TechnicalServiceApp.Models
{
    public class DashboardViewModel
    {
        // Genel İstatistikler
        [Display(Name = "Toplam Talep")]
        public int TotalServiceRequests { get; set; }

        [Display(Name = "Bekleyen Talepler")]
        public int PendingRequests { get; set; }

        [Display(Name = "İşlemdeki Talepler")]
        public int InProgressRequests { get; set; }

        [Display(Name = "Tamamlanan Talepler")]
        public int CompletedRequests { get; set; }

        [Display(Name = "Bu Ayki Talepler")]
        public int RequestsThisMonth { get; set; }

        [Display(Name = "Kritik Talepler")]
        public int CriticalRequests { get; set; }

        // Kullanıcı İstatistikleri
        [Display(Name = "Toplam Kullanıcı")]
        public int TotalUsers { get; set; }

        [Display(Name = "Müşteri Sayısı")]
        public int TotalCustomers { get; set; }

        [Display(Name = "Teknik Personel")]
        public int TotalServicePersonnel { get; set; }

        [Display(Name = "Operatör Sayısı")]
        public int TotalOperators { get; set; }

        // Listeler
        public List<RecentRequestViewModel> RecentRequests { get; set; } = new List<RecentRequestViewModel>();
        public List<CategoryStatsViewModel> CategoryStats { get; set; } = new List<CategoryStatsViewModel>();
        public List<PriorityStatsViewModel> PriorityStats { get; set; } = new List<PriorityStatsViewModel>();
        public List<RequestTrendViewModel> RequestTrend { get; set; } = new List<RequestTrendViewModel>();

        // Hesaplanan Özellikler
        public double CompletionRate => TotalServiceRequests > 0 ? (double)CompletedRequests / TotalServiceRequests * 100 : 0;
        public double PendingRate => TotalServiceRequests > 0 ? (double)PendingRequests / TotalServiceRequests * 100 : 0;
        public double InProgressRate => TotalServiceRequests > 0 ? (double)InProgressRequests / TotalServiceRequests * 100 : 0;
    }

    public class RecentRequestViewModel
    {
        public int Id { get; set; }
        
        [Display(Name = "Başlık")]
        public string Title { get; set; } = string.Empty;
        
        [Display(Name = "Müşteri")]
        public string CustomerEmail { get; set; } = string.Empty;
        
        [Display(Name = "Kategori")]
        public string CategoryName { get; set; } = string.Empty;
        
        [Display(Name = "Öncelik")]
        public string PriorityName { get; set; } = string.Empty;
        
        [Display(Name = "Durum")]
        public string StatusName { get; set; } = string.Empty;
        
        [Display(Name = "Oluşturulma")]
        public DateTime CreatedAt { get; set; }
        
        [Display(Name = "Acil")]
        public bool IsEmergency { get; set; }

        public string TimeAgo
        {
            get
            {
                var timeSpan = DateTime.Now - CreatedAt;
                if (timeSpan.TotalDays >= 1)
                    return $"{(int)timeSpan.TotalDays} gün önce";
                if (timeSpan.TotalHours >= 1)
                    return $"{(int)timeSpan.TotalHours} saat önce";
                if (timeSpan.TotalMinutes >= 1)
                    return $"{(int)timeSpan.TotalMinutes} dakika önce";
                return "Az önce";
            }
        }
    }

    public class CategoryStatsViewModel
    {
        [Display(Name = "Kategori")]
        public string CategoryName { get; set; } = string.Empty;
        
        [Display(Name = "Toplam")]
        public int Count { get; set; }
        
        [Display(Name = "Tamamlanan")]
        public int CompletedCount { get; set; }
        
        public double CompletionRate => Count > 0 ? (double)CompletedCount / Count * 100 : 0;
    }

    public class PriorityStatsViewModel
    {
        [Display(Name = "Öncelik")]
        public string PriorityName { get; set; } = string.Empty;
        
        [Display(Name = "Adet")]
        public int Count { get; set; }
        
        [Display(Name = "Seviye")]
        public int Level { get; set; }
    }

    public class RequestTrendViewModel
    {
        [Display(Name = "Tarih")]
        public DateTime Date { get; set; }
        
        [Display(Name = "Adet")]
        public int Count { get; set; }
        
        public string FormattedDate => Date.ToString("dd/MM");
    }
} 