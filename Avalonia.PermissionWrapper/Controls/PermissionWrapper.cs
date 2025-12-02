using Avalonia.Controls;
using Avalonia.Controls.Templates;
using Avalonia.Metadata;
using Avalonia.PermissionWrapper.Services;

namespace Avalonia.PermissionWrapper.Controls;

/// <summary>
/// 权限包装控件，根据角色控制内容的显示
/// 使用 DataTemplate 延迟实例化，无权限时不会调用子控件的构造函数
/// </summary>
public class PermissionWrapper : Control
{
    /// <summary>
    /// 允许的角色列表属性（逗号分隔）
    /// </summary>
    public static readonly StyledProperty<string?> RolesProperty =
        AvaloniaProperty.Register<PermissionWrapper, string?>(nameof(Roles));

    /// <summary>
    /// 内容模板属性
    /// </summary>
    public static readonly StyledProperty<IDataTemplate?> TemplateProperty =
        AvaloniaProperty.Register<PermissionWrapper, IDataTemplate?>(nameof(Template));

    /// <summary>
    /// 允许访问的角色列表，以逗号分隔（如 "admin,developer"）
    /// </summary>
    public string? Roles
    {
        get => GetValue(RolesProperty);
        set => SetValue(RolesProperty, value);
    }

    /// <summary>
    /// 内容模板 - 只有在有权限时才会调用 Build()
    /// </summary>
    [Content]
    public IDataTemplate? Template
    {
        get => GetValue(TemplateProperty);
        set => SetValue(TemplateProperty, value);
    }

    private Control? _builtContent;

    static PermissionWrapper()
    {
        RolesProperty.Changed.AddClassHandler<PermissionWrapper>((wrapper, _) =>
        {
            wrapper.UpdateContent();
        });

        // TemplateProperty.Changed.AddClassHandler<PermissionWrapper>((wrapper, _) =>
        // {
        //     wrapper.UpdateContent();
        // });
    }

    protected override void OnAttachedToVisualTree(VisualTreeAttachmentEventArgs e)
    {
        base.OnAttachedToVisualTree(e);
        UpdateContent();
    }

    private void UpdateContent()
    {
        // 先移除旧内容
        if (_builtContent != null)
        {
            LogicalChildren.Remove(_builtContent);
            VisualChildren.Remove(_builtContent);
            _builtContent = null;
        }

        // 检查权限
        if (!PermissionService.HasPermission(Roles))
        {
            // 无权限，隐藏控件（不占位置，不产生 Spacing）
            IsVisible = false;
            return;
        }

        // 有权限，显示控件并从模板构建内容
        IsVisible = true;
        if (Template != null)
        {
            _builtContent = Template.Build(null);
            if (_builtContent != null)
            {
                LogicalChildren.Add(_builtContent);
                VisualChildren.Add(_builtContent);
            }
        }
    }

    // protected override Size MeasureOverride(Size availableSize)
    // {
    //     if (_builtContent != null)
    //     {
    //         _builtContent.Measure(availableSize);
    //         return _builtContent.DesiredSize;
    //     }
    //     return default;
    // }
    //
    // protected override Size ArrangeOverride(Size finalSize)
    // {
    //     if (_builtContent != null)
    //     {
    //         _builtContent.Arrange(new Rect(finalSize));
    //         return finalSize;
    //     }
    //     return default;
    // }
}
