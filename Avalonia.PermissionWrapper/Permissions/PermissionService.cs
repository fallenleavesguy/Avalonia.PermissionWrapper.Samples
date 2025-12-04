using System;
using System.Collections.Generic;

namespace Avalonia.PermissionWrapper.Permissions;

/// <summary>
/// 权限服务实现（测试用，写死权限数据）
/// </summary>
public class PermissionService : IPermissionService
{
    // 模拟用户拥有的权限列表
    private readonly HashSet<string> _userPermissions = new(StringComparer.OrdinalIgnoreCase)
    {
        "user.view",
        "user.add",
        "order.view",
        // "order.delete" 没有删除权限 - 用于测试
        // "report.export"
    };

    /// <inheritdoc />
    public bool HasPermission(string permissionCode)
    {
        if (string.IsNullOrWhiteSpace(permissionCode))
            return true; // 没有设置权限代码时默认显示

        return _userPermissions.Contains(permissionCode);
    }
}

