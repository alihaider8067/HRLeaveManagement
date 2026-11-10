
using AutoMapper;
using HR.LeaveManagement.Application.Exceptions;
using HR.LeaveManagement.Application.Features.LeaveTypes.Commands.CreateLeaveType;
using HR.LeaveManagement.Application.Profiles;
using HR.LeaveManagement.Application.Tests.Fakes;
using Xunit;
namespace HR.LeaveManagement.Application.Tests.Features.LeaveTypes.Commands.CreateLeaveType;

public class CreateLeaveTypeHandlerTests
{
    [Fact]
    public async Task Handle_NullDto_ShouldThrowValidationException()
    {
        // Arrange
        var handler = new CreateLeaveTypeCommandHandler(
            null!,
            null!
        );

        var command = new CreateLeaveTypeCommand
        {
            LeaveTypeDto = null
        };

        // Act & Assert
        await Assert.ThrowsAsync<ValidationException>(
            () => handler.Handle(command, CancellationToken.None)
        );
    }

    [Fact]
    public async Task Handle_ValidDto_ShouldCreateLeaveTypeAndReturnId()
    {
        // Arrange
        var configuration = new MapperConfiguration(cfg =>
        {
            cfg.AddProfile<MappingProfiles>();
        });

        var mapper = configuration.CreateMapper();

        var repository = new FakeLeaveTypeRepository();

        var handler = new CreateLeaveTypeCommandHandler(
            mapper,
            repository
        );

        var command = new CreateLeaveTypeCommand
        {
            LeaveTypeDto = new CreateLeaveTypeDto
            {
                Name = "Annual Leave",
                DefaultDays = 20
            }
        };

        // Act
        var result = await handler.Handle(
            command,
            CancellationToken.None
        );

        // Assert
        Assert.Equal(1, result);

        var savedLeaveType = await repository.GetAsyncById(result);

        Assert.NotNull(savedLeaveType);
        Assert.Equal("Annual Leave", savedLeaveType.Name);
        Assert.Equal(20, savedLeaveType.DefaultDays);
    }

    [Fact]
    public async Task Handle_InvalidDto_ShouldThrowValidationException()
    {
        // Arrange
        var handler = new CreateLeaveTypeCommandHandler(
            null!,
            null!
        );

        var command = new CreateLeaveTypeCommand
        {
            LeaveTypeDto = new CreateLeaveTypeDto
            {
                Name = "",
                DefaultDays = 0
            }
        };

        // Act & Assert
        await Assert.ThrowsAsync<ValidationException>(
            () => handler.Handle(command, CancellationToken.None)
        );
    }
}

