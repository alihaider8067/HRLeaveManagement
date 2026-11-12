using Microsoft.AspNetCore.Mvc;

namespace HR.LeaveManagement.API;

public class TestAController : Controller
{
    
    public TestAController()
    {
        
    }
    private readonly string? _test;
    public TestAController(string? test)
    {
        _test = test;
    }
}
