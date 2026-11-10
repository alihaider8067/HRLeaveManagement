
using AutoMapper;
using Xunit;
using HRLeaveManagementDomain;
using HR.LeaveManagement.Application.Features.LeaveTypes.Commands.CreateLeaveType;
using HR.LeaveManagement.Application.Profiles;

namespace HR.LeaveManagement.Application.Tests.Features.LeaveTypes.Commands.CreateLeaveType;

public class CreateLeaveTypeMappingTests
{
    private readonly IMapper _mapper;

    public CreateLeaveTypeMappingTests()
    {
        var configuration = new MapperConfiguration(cfg =>
        {
            cfg.AddProfile<MappingProfiles>();
        });

        _mapper = configuration.CreateMapper();
    }

    [Fact]
    public void CreateLeaveTypeDto_ShouldMapToLeaveType()
    {
        // Arrange
        var dto = new CreateLeaveTypeDto
        {
            Name = "Annual Leave",
            DefaultDays = 20
        };

        // Act
        var result = _mapper.Map<LeaveType>(dto);

        // Assert
        Assert.NotNull(result);
        Assert.Equal(dto.Name, result.Name);
        Assert.Equal(dto.DefaultDays, result.DefaultDays);
    }
}
