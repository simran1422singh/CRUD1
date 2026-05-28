using System;
using System.Collections.Generic;

namespace CRUD1.DbModels;

public partial class SysUser
{
    public Guid SysId { get; set; }

    public string UserId { get; set; } = null!;

    public string FullName { get; set; } = null!;

    public string Email { get; set; } = null!;

    public string Mobile { get; set; } = null!;

    public int Age { get; set; }

    public string Address { get; set; } = null!;

    public string? Gender { get; set; }

    public string? PhotoUrl { get; set; }

    public string? Hobbies { get; set; }

    public virtual ICollection<SysLogin> SysLogins { get; set; } = new List<SysLogin>();
}
