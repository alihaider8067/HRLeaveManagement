using HRLeaveManagementDomain;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Text;

namespace HR.LeaveManagement.Persistence.Configurations.Entities;

public class LeaveTypeConfiguration : IEntityTypeConfiguration<LeaveType>
{
    public void Configure(EntityTypeBuilder<LeaveType> builder)
    {
        builder.Property(x => x.Name)
                .IsRequired()
                .HasMaxLength(100);
        builder.HasData(
            new LeaveType
            {
                Id = 1,
                DefaultDays = 10,
                Name = "Vacation"
            },
            new LeaveType
            {
                Id = 2,
                DefaultDays = 12,
                Name = "Sick"
            }
        );
    }
}
