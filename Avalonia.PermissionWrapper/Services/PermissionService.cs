using System;
using System.Linq;

namespace Avalonia.PermissionWrapper.Services;

/// <summary>
/// 权限服务，用于获取当前用户角色
/// </summary>
public static class PermissionService
{
    /// <summary>
    /// 当前用户角色（暂时写死为 developer）
    /// 可以修改为 "admin" 或 "developer" 来测试不同角色
    /// </summary>
    public static string CurrentRole { get; set; } = "admin";

    /// <summary>
    /// 检查当前用户是否拥有指定角色之一
    /// </summary>
    /// <param name="roles">允许的角色列表，以逗号分隔</param>
    /// <returns>是否有权限</returns>
    public static bool HasPermission(string? roles)
    {
        if (string.IsNullOrWhiteSpace(roles))
            return true;

        var allowedRoles = roles.Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);
        return allowedRoles.Contains(CurrentRole, StringComparer.OrdinalIgnoreCase);
    }
}

