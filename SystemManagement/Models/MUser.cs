using System;
using System.Collections.Generic;

namespace SystemManagement.Models;

public partial class MUser
{
    public int UserId { get; set; }

    public string Username { get; set; } = null!;

    public string PasswordHash { get; set; } = null!;

    public string FullName { get; set; } = null!;

    public bool IsActive { get; set; }

    public DateTime CreatedAt { get; set; }

    public string Role { get; set; } = null!;
}
