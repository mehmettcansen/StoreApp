using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using TechnicalServiceApp.Entities.Models;

namespace TechnicalServiceApp.Repositories.Config
{
    public class TaskAssignmentConfig : IEntityTypeConfiguration<TaskAssignment>
    {
        public void Configure(EntityTypeBuilder<TaskAssignment> builder)
        {
            builder.HasKey(ta => ta.TaskAssignmentId);

            // Configure relationships to avoid multiple cascade paths
            builder.HasOne(ta => ta.ServiceRequest)
                .WithMany(sr => sr.TaskAssignments)
                .HasForeignKey(ta => ta.ServiceRequestId)
                .OnDelete(DeleteBehavior.Cascade);

            builder.HasOne(ta => ta.AssignedTo)
                .WithMany()
                .HasForeignKey(ta => ta.AssignedToId)
                .OnDelete(DeleteBehavior.NoAction); // No cascade to avoid multiple paths

            builder.HasOne(ta => ta.AssignedBy)
                .WithMany()
                .HasForeignKey(ta => ta.AssignedById)
                .OnDelete(DeleteBehavior.NoAction); // No cascade to avoid multiple paths

            // Property configurations
            builder.Property(ta => ta.AssignedToId).IsRequired();
            builder.Property(ta => ta.AssignedById).IsRequired();
            builder.Property(ta => ta.ProgressPercentage).HasDefaultValue(0);
            builder.Property(ta => ta.TimeSpentMinutes).HasDefaultValue(0);
            builder.Property(ta => ta.AiConfidenceScore).HasDefaultValue(0);

            // Index for performance
            builder.HasIndex(ta => ta.ServiceRequestId);
            builder.HasIndex(ta => ta.AssignedToId);
            builder.HasIndex(ta => ta.Status);
        }
    }
} 