using System;
using System.Collections.Generic;
using System.Text;

// Models/User.cs

namespace Login_V_1._0.Models;

public class User
{
    public int Id { get; set; }

    public string Username { get; set; } = string.Empty;

    public string PasswordHash { get; set; } = string.Empty;

    public string FullName { get; set; } = string.Empty;

    public bool IsActive { get; set; } = true;

    public DateTime CreatedAt { get; set; } = DateTime.Now;

    // Relación con Role
    public int RoleId { get; set; }

    public Role? Role { get; set; }
}
