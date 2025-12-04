namespace Avalonia.PermissionWrapper.Permissions;

/// <summary>
/// 权限服务接口
/// </summary>
public interface IPermissionService
{
    /// <summary>
    /// 根据权限代码判断是否有权限
    /// </summary>
    /// <param name="permissionCode">权限代码</param>
    /// <returns>是否有权限</returns>
    bool HasPermission(string permissionCode);
}

