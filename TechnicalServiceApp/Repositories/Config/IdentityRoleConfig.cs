using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace TechnicalServiceApp.Repositories.Config
{
    public class IdentityRoleConfig : IEntityTypeConfiguration<IdentityRole>
    {
        public void Configure(EntityTypeBuilder<IdentityRole> builder)
        {
            builder.HasData(
                new IdentityRole() 
                { 
                    Id = "1",
                    Name = "Customer", 
                    NormalizedName = "CUSTOMER" 
                },
                new IdentityRole() 
                { 
                    Id = "2",
                    Name = "Operator", 
                    NormalizedName = "OPERATOR" 
                },
                new IdentityRole() 
                { 
                    Id = "3",
                    Name = "ServicePersonnel", 
                    NormalizedName = "SERVICEPERSONNEL" 
                },
                new IdentityRole() 
                { 
                    Id = "4",
                    Name = "Manager", 
                    NormalizedName = "MANAGER" 
                },
                new IdentityRole() 
                { 
                    Id = "5",
                    Name = "Admin", 
                    NormalizedName = "ADMIN" 
                }
            );
        }
    }
} 