using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using TechnicalServiceApp.Entities.Models;

namespace TechnicalServiceApp.Repositories.Config
{
    public class PriorityConfig : IEntityTypeConfiguration<Priority>
    {
        public void Configure(EntityTypeBuilder<Priority> builder)
        {
            builder.HasKey(p => p.PriorityId);
            builder.Property(p => p.PriorityName).IsRequired().HasMaxLength(50);
            builder.Property(p => p.Description).HasMaxLength(200);
            builder.Property(p => p.ColorCode).HasMaxLength(7).HasDefaultValue("#28a745");

            builder.HasIndex(p => p.PriorityName).IsUnique();
            builder.HasIndex(p => p.Level);

            // Seed Data
            builder.HasData(
                new Priority 
                { 
                    PriorityId = 1, 
                    PriorityName = "Düşük", 
                    Description = "Rutin bakım ve basit problemler",
                    ColorCode = "#28a745", // Green
                    Level = 1,
                    SlaHours = 72,
                    AutoEscalationHours = 48,
                    RequiresSmsNotification = false,
                    RequiresEmailNotification = true
                },
                new Priority 
                { 
                    PriorityId = 2, 
                    PriorityName = "Normal", 
                    Description = "Standart iş akışını etkileyen problemler",
                    ColorCode = "#ffc107", // Yellow
                    Level = 3,
                    SlaHours = 48,
                    AutoEscalationHours = 24,
                    RequiresSmsNotification = false,
                    RequiresEmailNotification = true
                },
                new Priority 
                { 
                    PriorityId = 3, 
                    PriorityName = "Yüksek", 
                    Description = "İş akışını ciddi şekilde etkileyen problemler",
                    ColorCode = "#fd7e14", // Orange
                    Level = 6,
                    SlaHours = 24,
                    AutoEscalationHours = 12,
                    RequiresSmsNotification = true,
                    RequiresEmailNotification = true
                },
                new Priority 
                { 
                    PriorityId = 4, 
                    PriorityName = "Acil", 
                    Description = "İş akışını durduran kritik problemler",
                    ColorCode = "#dc3545", // Red
                    Level = 8,
                    SlaHours = 8,
                    AutoEscalationHours = 4,
                    RequiresSmsNotification = true,
                    RequiresEmailNotification = true
                },
                new Priority 
                { 
                    PriorityId = 5, 
                    PriorityName = "Kritik", 
                    Description = "Sistem çökmesi, güvenlik açığı gibi kritik durumlar",
                    ColorCode = "#6f42c1", // Purple
                    Level = 10,
                    SlaHours = 2,
                    AutoEscalationHours = 1,
                    RequiresSmsNotification = true,
                    RequiresEmailNotification = true
                }
            );
        }
    }
} 