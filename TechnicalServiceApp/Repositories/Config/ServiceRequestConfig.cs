using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using TechnicalServiceApp.Entities.Models;

namespace TechnicalServiceApp.Repositories.Config
{
    public class ServiceRequestConfig : IEntityTypeConfiguration<ServiceRequest>
    {
        public void Configure(EntityTypeBuilder<ServiceRequest> builder)
        {
            builder.HasKey(sr => sr.ServiceRequestId);

            // Property configurations
            builder.Property(sr => sr.Title).IsRequired().HasMaxLength(200);
            builder.Property(sr => sr.Description).IsRequired();
            builder.Property(sr => sr.CustomerId).IsRequired();

            // Configure relationships to avoid multiple cascade paths
            builder.HasOne(sr => sr.Customer)
                .WithMany()
                .HasForeignKey(sr => sr.CustomerId)
                .OnDelete(DeleteBehavior.Restrict); // Restrict to avoid cascade

            builder.HasOne(sr => sr.AssignedTo)
                .WithMany()
                .HasForeignKey(sr => sr.AssignedToId)
                .OnDelete(DeleteBehavior.SetNull); // Set null instead of cascade

            builder.HasOne(sr => sr.Category)
                .WithMany(c => c.ServiceRequests)
                .HasForeignKey(sr => sr.CategoryId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(sr => sr.Priority)
                .WithMany(p => p.ServiceRequests)
                .HasForeignKey(sr => sr.PriorityId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(sr => sr.Status)
                .WithMany(s => s.ServiceRequests)
                .HasForeignKey(sr => sr.StatusId)
                .OnDelete(DeleteBehavior.Restrict);

            // Default values
            builder.Property(sr => sr.AiPriorityScore).HasDefaultValue(5);
            builder.Property(sr => sr.EstimatedResolutionHours).HasDefaultValue(24);
            builder.Property(sr => sr.IsEmergency).HasDefaultValue(false);

            // Indexes for performance
            builder.HasIndex(sr => sr.CustomerId);
            builder.HasIndex(sr => sr.AssignedToId);
            builder.HasIndex(sr => sr.CategoryId);
            builder.HasIndex(sr => sr.PriorityId);
            builder.HasIndex(sr => sr.StatusId);
            builder.HasIndex(sr => sr.CreatedAt);
            builder.HasIndex(sr => sr.IsEmergency);
        }
    }
} 