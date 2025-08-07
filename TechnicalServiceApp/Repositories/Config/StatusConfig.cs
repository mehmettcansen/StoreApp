using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using TechnicalServiceApp.Entities.Models;

namespace TechnicalServiceApp.Repositories.Config
{
    public class StatusConfig : IEntityTypeConfiguration<Status>
    {
        public void Configure(EntityTypeBuilder<Status> builder)
        {
            builder.HasKey(s => s.StatusId);
            builder.Property(s => s.StatusName).IsRequired().HasMaxLength(50);
            builder.Property(s => s.Description).HasMaxLength(200);
            builder.Property(s => s.ColorCode).HasMaxLength(7).HasDefaultValue("#6c757d");
            builder.Property(s => s.IconClass).HasMaxLength(50).HasDefaultValue("fas fa-clock");

            builder.HasIndex(s => s.StatusName).IsUnique();
            builder.HasIndex(s => s.SortOrder);

            // Seed Data
            builder.HasData(
                new Status 
                { 
                    StatusId = 1, 
                    StatusName = "Yeni", 
                    Description = "Yeni oluşturulan talep",
                    ColorCode = "#17a2b8", // Info blue
                    IconClass = "fas fa-plus-circle",
                    SortOrder = 1,
                    IsInitialStatus = true,
                    NotifyCustomer = true,
                    NotificationTemplate = "Servis talebiniz alındı. Talep No: {RequestId}"
                },
                new Status 
                { 
                    StatusId = 2, 
                    StatusName = "İnceleniyor", 
                    Description = "Talep inceleme aşamasında",
                    ColorCode = "#ffc107", // Warning yellow
                    IconClass = "fas fa-search",
                    SortOrder = 2,
                    NotifyCustomer = true,
                    NotificationTemplate = "Talebiniz inceleme aşamasına alındı."
                },
                new Status 
                { 
                    StatusId = 3, 
                    StatusName = "Atandı", 
                    Description = "Teknik ekibe atandı",
                    ColorCode = "#fd7e14", // Orange
                    IconClass = "fas fa-user-check",
                    SortOrder = 3,
                    NotifyCustomer = true,
                    NotificationTemplate = "Talebiniz teknik ekibimize atanmıştır."
                },
                new Status 
                { 
                    StatusId = 4, 
                    StatusName = "İşlemde", 
                    Description = "Aktif olarak üzerinde çalışılıyor",
                    ColorCode = "#007bff", // Primary blue
                    IconClass = "fas fa-cogs",
                    SortOrder = 4,
                    NotifyCustomer = true,
                    NotificationTemplate = "Talebiniz üzerinde çalışmaya başlanmıştır."
                },
                new Status 
                { 
                    StatusId = 5, 
                    StatusName = "Beklemede", 
                    Description = "Müşteri veya ek bilgi bekleniyor",
                    ColorCode = "#6c757d", // Secondary gray
                    IconClass = "fas fa-pause-circle",
                    SortOrder = 5,
                    NotifyCustomer = true,
                    NotificationTemplate = "Talebiniz için ek bilgi bekleniyor."
                },
                new Status 
                { 
                    StatusId = 6, 
                    StatusName = "Test Edildi", 
                    Description = "Çözüm test edildi, onay bekleniyor",
                    ColorCode = "#20c997", // Teal
                    IconClass = "fas fa-vial",
                    SortOrder = 6,
                    NotifyCustomer = true,
                    NotificationTemplate = "Çözümünüz test edildi. Onayınızı bekliyoruz."
                },
                new Status 
                { 
                    StatusId = 7, 
                    StatusName = "Tamamlandı", 
                    Description = "Talep başarıyla tamamlandı",
                    ColorCode = "#28a745", // Success green
                    IconClass = "fas fa-check-circle",
                    SortOrder = 7,
                    IsCompletedStatus = true,
                    NotifyCustomer = true,
                    NotificationTemplate = "Talebiniz başarıyla tamamlanmıştır."
                },
                new Status 
                { 
                    StatusId = 8, 
                    StatusName = "İptal Edildi", 
                    Description = "Talep iptal edildi",
                    ColorCode = "#dc3545", // Danger red
                    IconClass = "fas fa-times-circle",
                    SortOrder = 8,
                    IsCancelledStatus = true,
                    NotifyCustomer = true,
                    NotificationTemplate = "Talebiniz iptal edilmiştir."
                }
            );
        }
    }
} 