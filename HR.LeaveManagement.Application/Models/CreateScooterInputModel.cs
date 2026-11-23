using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;
using System.Text;

namespace HR.LeaveManagement.Application.Models;

public class CreateScooterInputModel
{
    public string? Name { get; set; } 
    public string? Slug { get; set; } 
    public IFormFile? ImageUrl { get; set; }
}
