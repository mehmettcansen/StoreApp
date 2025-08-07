using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using TechnicalServiceApp.Entities.Models;

namespace TechnicalServiceApp.Repositories.Config
{
    public class CommunicationLogConfig : IEntityTypeConfiguration<CommunicationLog>
    {
        public void Configure(EntityTypeBuilder<CommunicationLog> builder)
        {
            builder.HasKey(cl => cl.CommunicationLogId);

            // Configure relationships to avoid multiple cascade paths
            builder.HasOne(cl => cl.ServiceRequest)
                .WithMany(sr => sr.CommunicationLogs)
                .HasForeignKey(cl => cl.ServiceRequestId)
                .OnDelete(DeleteBehavior.Cascade);

            builder.HasOne(cl => cl.User)
                .WithMany()
                .HasForeignKey(cl => cl.UserId)
                .OnDelete(DeleteBehavior.SetNull); // Set null instead of cascade

            // Property configurations
            builder.Property(cl => cl.Recipient).IsRequired();
            builder.Property(cl => cl.Message).IsRequired();
            builder.Property(cl => cl.RetryCount).HasDefaultValue(0);

            // Index for performance
            builder.HasIndex(cl => cl.ServiceRequestId);
            builder.HasIndex(cl => cl.Type);
            builder.HasIndex(cl => cl.Status);
            builder.HasIndex(cl => cl.SentAt);
        }
    }
} 