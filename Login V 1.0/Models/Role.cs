// Models/Role.cs
using System.Collections.Generic;

namespace Login_V_1._0.Models;

public class Role
{
    public int Id { get; set; }

    public string Name { get; set; } = string.Empty;

    public ICollection<User> Users { get; set; } = new List<User>();
}
