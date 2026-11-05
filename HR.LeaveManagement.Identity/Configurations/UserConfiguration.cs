using HR.LeaveManagement.Identity.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace HR.LeaveManagement.Identity.Configurations
{
    public class UserConfiguration : IEntityTypeConfiguration<ApplicationUser>
    {
        public void Configure(EntityTypeBuilder<ApplicationUser> builder)
        {
            builder.HasData(
                 new ApplicationUser
                 {
                     Id = "8e445865-a24d-4543-a6c6-9443d048cdb9",
                     Email = "admin@localhost.com",
                     NormalizedEmail = "ADMIN@LOCALHOST.COM",
                     FirstName = "System",
                     LastName = "Admin",
                     UserName = "admin@localhost.com",
                     NormalizedUserName = "ADMIN@LOCALHOST.COM",
                      PasswordHash = "AQAAAAIAAYagAAAAECyFQhKs29pvZ0QtviqGxTZe4Z5YwlVxzcRyCNSBWa68ZpBm8ZgBQ4sf6TvaMdQ00A==",
                      SecurityStamp = "8a79ecbb-2197-4651-87de-e07ae300da63",
                      ConcurrencyStamp = "70998145-cfff-4839-ba97-3f09fedace1c",
                     EmailConfirmed = true
                 },
                 new ApplicationUser
                 {
                     Id = "9e224968-33e4-4652-b7b7-8574d048cdb9",
                     Email = "user@localhost.com",
                     NormalizedEmail = "USER@LOCALHOST.COM",
                     FirstName = "System",
                     LastName = "User",
                     UserName = "user@localhost.com",
                     NormalizedUserName = "USER@LOCALHOST.COM",
                      PasswordHash = "AQAAAAIAAYagAAAAEO9v57UlmNN/OrjkDahIgOY+tdMlZlIrh9vTu68GDQqaIvT7Me0Ti6C87cMnmeSrLQ==",
                      SecurityStamp = "736ef5d5-1740-4b95-8772-6ecd35ab919b",
                      ConcurrencyStamp = "50ed1513-92f7-498a-a56c-77a61dea0f13",
                     EmailConfirmed = true
                 }
            );

        }

    }
}
