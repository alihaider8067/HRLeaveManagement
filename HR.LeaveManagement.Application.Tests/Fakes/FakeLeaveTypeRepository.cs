
namespace HR.LeaveManagement.Application.Tests.Fakes;

using HR.LeaveManagement.Application.Contracts.Persistance;
using HRLeaveManagementDomain;



public class FakeLeaveTypeRepository : ILeaveTypeRepository
{
    private readonly List<LeaveType> _leaveTypes = new();

    private int _nextId = 1;

    public Task<LeaveType> AddAsync(LeaveType entity)
    {
        entity.Id = _nextId++;

        _leaveTypes.Add(entity);

        return Task.FromResult(entity);
    }

    public Task<LeaveType> GetAsyncById(int id)
    {
        var leaveType = _leaveTypes.FirstOrDefault(x => x.Id == id);

        return Task.FromResult(leaveType!);
    }

    public Task<IReadOnlyList<LeaveType>> GetAllAsync()
    {
        IReadOnlyList<LeaveType> result = _leaveTypes.ToList();

        return Task.FromResult(result);
    }

    public Task<bool> Exists(int id)
    {
        return Task.FromResult(
            _leaveTypes.Any(x => x.Id == id));
    }

    public Task UpdateAsync(LeaveType entity)
    {
        return Task.CompletedTask;
    }

    public Task DeleteAsync(LeaveType entity)
    {
        _leaveTypes.Remove(entity);

        return Task.CompletedTask;
    }
}

