using HRLeaveManagementDomain;
using HRLeaveManagementDomain.Common;
using Microsoft.EntityFrameworkCore;

namespace HR.LeaveManagement.Persistence;

public class HrLeaveManagementDbContext : DbContext
{
    public HrLeaveManagementDbContext(DbContextOptions<HrLeaveManagementDbContext> options): base(options)
    {

    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.ApplyConfigurationsFromAssembly(
            typeof(HrLeaveManagementDbContext).Assembly);
    }


    public DbSet<LeaveAllocation> LeaveAllocations { get; set; }
    public DbSet<LeaveRequest> LeaveRequests { get; set; }
    public DbSet<LeaveType> LeaveTypes { get; set; }
}
