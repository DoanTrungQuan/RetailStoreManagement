using System;
using System.Collections.Generic;

namespace RetailStore.Models;

public partial class Employee
{
    public int EmployeeId { get; set; }

    public string FullName { get; set; } = null!;

    public string? Phone { get; set; }

    public string? Email { get; set; }

    public string? Role { get; set; }

    public DateTime? HiredAt { get; set; }
}
