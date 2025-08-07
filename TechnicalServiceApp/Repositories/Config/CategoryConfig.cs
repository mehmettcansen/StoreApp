using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using TechnicalServiceApp.Entities.Models;

namespace TechnicalServiceApp.Repositories.Config
{
    public class CategoryConfig : IEntityTypeConfiguration<Category>
    {
        public void Configure(EntityTypeBuilder<Category> builder)
        {
            builder.HasKey(c => c.CategoryId);
            builder.Property(c => c.CategoryName).IsRequired().HasMaxLength(100);
            builder.Property(c => c.Description).HasMaxLength(500);
            builder.Property(c => c.ColorCode).HasMaxLength(7).HasDefaultValue("#007bff");
            builder.Property(c => c.IconClass).HasMaxLength(50).HasDefaultValue("fas fa-tools");

            builder.HasIndex(c => c.CategoryName).IsUnique();

            // Seed Data
            builder.HasData(
                new Category 
                { 
                    CategoryId = 1, 
                    CategoryName = "Bilgisayar Arızaları", 
                    Description = "Masaüstü ve laptop bilgisayar arızaları",
                    ColorCode = "#007bff",
                    IconClass = "fas fa-desktop",
                    AverageResolutionHours = 4,
                    RequiresSpecialization = true,
                    SortOrder = 1
                },
                new Category 
                { 
                    CategoryId = 2, 
                    CategoryName = "Yazıcı Problemleri", 
                    Description = "Yazıcı, tarayıcı ve çok fonksiyonlu cihaz sorunları",
                    ColorCode = "#28a745",
                    IconClass = "fas fa-print",
                    AverageResolutionHours = 2,
                    RequiresSpecialization = false,
                    SortOrder = 2
                },
                new Category 
                { 
                    CategoryId = 3, 
                    CategoryName = "Ağ Bağlantısı", 
                    Description = "İnternet, WiFi ve ağ bağlantı sorunları",
                    ColorCode = "#ffc107",
                    IconClass = "fas fa-wifi",
                    AverageResolutionHours = 1,
                    RequiresSpecialization = true,
                    SortOrder = 3
                },
                new Category 
                { 
                    CategoryId = 4, 
                    CategoryName = "Yazılım Kurulumu", 
                    Description = "Program kurulumu, güncelleme ve lisans sorunları",
                    ColorCode = "#17a2b8",
                    IconClass = "fas fa-download",
                    AverageResolutionHours = 3,
                    RequiresSpecialization = false,
                    SortOrder = 4
                },
                new Category 
                { 
                    CategoryId = 5, 
                    CategoryName = "Donanım Arızası", 
                    Description = "Ekran, klavye, mouse ve diğer donanım sorunları",
                    ColorCode = "#dc3545",
                    IconClass = "fas fa-tools",
                    AverageResolutionHours = 6,
                    RequiresSpecialization = true,
                    SortOrder = 5
                }
            );
        }
    }
} 