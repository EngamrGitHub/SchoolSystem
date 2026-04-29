using System.Collections.Generic;

namespace SchoolSystem.Core.Entities;

public class Permission
{
    public int Id { get; set; }
    public string PermissionName { get; set; } = string.Empty;

    public ICollection<RolePermission> RolePermissions { get; set; } = new List<RolePermission>();
}
