using Avalonia.Controls;

namespace Avalonia.PermissionWrapper.Permissions;

/// <summary>
/// 权限控制 Attached Property
/// </summary>
public class PermissionExtension : AvaloniaObject
{
    /// <summary>
    /// 权限服务实例（可以替换为 DI 注入）
    /// </summary>
    private static IPermissionService? _permissionService;

    /// <summary>
    /// 获取权限服务
    /// </summary>
    public static IPermissionService PermissionService
    {
        get => _permissionService ??= new PermissionService();
        set => _permissionService = value;
    }

    /// <summary>
    /// 权限代码 Attached Property
    /// </summary>
    public static readonly AttachedProperty<string?> PermissionCodeProperty =
        AvaloniaProperty.RegisterAttached<PermissionExtension, Control, string?>(
            "PermissionCode",
            defaultValue: null);

    /// <summary>
    /// 获取控件的权限代码
    /// </summary>
    public static string? GetPermissionCode(Control control)
    {
        return control.GetValue(PermissionCodeProperty);
    }

    /// <summary>
    /// 设置控件的权限代码
    /// </summary>
    public static void SetPermissionCode(Control control, string? value)
    {
        control.SetValue(PermissionCodeProperty, value);
    }

    /// <summary>
    /// 静态构造函数，注册属性变更处理
    /// </summary>
    static PermissionExtension()
    {
        PermissionCodeProperty.Changed.AddClassHandler<Control>(OnPermissionCodeChanged);
    }

    /// <summary>
    /// 权限代码变更时的处理
    /// </summary>
    private static void OnPermissionCodeChanged(Control control, AvaloniaPropertyChangedEventArgs e)
    {
        var permissionCode = e.NewValue as string;
        
        if (string.IsNullOrWhiteSpace(permissionCode))
        {
            // 没有设置权限代码，保持可见
            control.IsVisible = true;
            return;
        }

        // 检查权限
        var hasPermission = PermissionService.HasPermission(permissionCode);
        control.IsVisible = hasPermission;
    }
}

