using System;
using System.Collections.Generic;
using System.Text;

namespace HR.LeaveManagement.Application.Models;

public class EmailSetting
{
    public string? ApiKey { get; set; }

    public string? FromName { get; set; }
    public string? FromAddress { get; set; }
}
