using HR.LeaveManagement.Application.Features.LeaveTypes.Commands.CreateLeaveType;
using HR.LeaveManagement.Application.Features.LeaveTypes.Commands.CreateLeaveType.Validator;
using Xunit;
namespace HR.LeaveManagement.Application.Tests.Features.LeaveTypes.Commands.CreateLeaveType;

public class CreateLeaveTypeValidatorTests
{
    private readonly CreateLeaveTypeDtoValidator _validator;

    public CreateLeaveTypeValidatorTests()
    {
        _validator = new CreateLeaveTypeDtoValidator();
    }

    [Fact]
    public async Task Validate_ValidDto_ShouldPass()
    {
        // Arrange
        var dto = new CreateLeaveTypeDto
        {
            Name = "Annual Leave",
            DefaultDays = 20
        };

        // Act
        var result = await _validator.ValidateAsync(dto);

        // Assert
        Assert.True(result.IsValid);
        Assert.Empty(result.Errors);
    }

    [Fact]
    public async Task Validate_EmptyName_ShouldFail()
    {
        // Arrange
        var dto = new CreateLeaveTypeDto
        {
            Name = "",
            DefaultDays = 20
        };

        // Act
        var result = await _validator.ValidateAsync(dto);

        // Assert
        Assert.False(result.IsValid);
        Assert.Contains(result.Errors,
            error => error.PropertyName == nameof(dto.Name));
    }

    [Fact]
    public async Task Validate_NameExceeding50Characters_ShouldFail()
    {
        // Arrange
        var dto = new CreateLeaveTypeDto
        {
            Name = new string('A', 51),
            DefaultDays = 20
        };

        // Act
        var result = await _validator.ValidateAsync(dto);

        // Assert
        Assert.False(result.IsValid);
        Assert.Contains(result.Errors,
            error => error.PropertyName == nameof(dto.Name));
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-1)]
    [InlineData(100)]
    [InlineData(150)]
    public async Task Validate_InvalidDefaultDays_ShouldFail(int days)
    {
        // Arrange
        var dto = new CreateLeaveTypeDto
        {
            Name = "Annual Leave",
            DefaultDays = days
        };

        // Act
        var result = await _validator.ValidateAsync(dto);

        // Assert
        Assert.False(result.IsValid);
        Assert.Contains(result.Errors,
            error => error.PropertyName == nameof(dto.DefaultDays));
    }
}

