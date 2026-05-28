using System;
using System.Collections.Generic;

namespace CRUD1.DbModels;

public partial class SysLogin
{
    public Guid SysLoginId { get; set; }

    public Guid SysId { get; set; }

    public string UserId { get; set; } = null!;

    public string Email { get; set; } = null!;

    public string HashPassword { get; set; } = null!;

    public virtual SysUser Sys { get; set; } = null!;
}
