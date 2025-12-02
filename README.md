# Avalonia.PermissionWrapper

一个基于角色的权限控制组件，用于 Avalonia UI 应用程序。通过 `DataTemplate` 实现延迟实例化，无权限时不会创建子控件实例，也不占用布局空间。

## 特性

- ✅ **延迟实例化** - 使用 `DataTemplate`，只有在有权限时才调用子控件的构造函数
- ✅ **零占位** - 无权限时控件完全隐藏，不占用布局空间，不产生多余的 Spacing
- ✅ **简单易用** - 通过 `Roles` 属性声明式配置允许的角色
- ✅ **多角色支持** - 支持逗号分隔的多角色配置

## 安装

将 `Controls/PermissionWrapper.cs` 和 `Services/PermissionService.cs` 复制到你的项目中。

## 使用方法

### 1. 添加命名空间

```xml
xmlns:controls="using:Avalonia.PermissionWrapper.Controls"
```

### 2. 包裹需要权限控制的内容

```xml
<!-- 单角色 -->
<controls:PermissionWrapper Roles="admin">
    <DataTemplate>
        <Button Content="仅管理员可见" />
    </DataTemplate>
</controls:PermissionWrapper>

<!-- 多角色（逗号分隔） -->
<controls:PermissionWrapper Roles="admin,developer">
    <DataTemplate>
        <Button Content="管理员和开发者可见" />
    </DataTemplate>
</controls:PermissionWrapper>

<!-- 包裹自定义 UserControl -->
<controls:PermissionWrapper Roles="admin">
    <DataTemplate>
        <views:AdminPanel />
    </DataTemplate>
</controls:PermissionWrapper>
```

### 3. 设置当前用户角色

在 `PermissionService.cs` 中修改当前角色：

```csharp
// 设置当前用户角色
PermissionService.CurrentRole = "admin";    // 或 "developer", "guest" 等
```

实际项目中，你可以在用户登录后动态设置：

```csharp
public void OnUserLogin(User user)
{
    PermissionService.CurrentRole = user.Role;
}
```

## API 说明

### PermissionWrapper

| 属性 | 类型 | 说明 |
|------|------|------|
| `Roles` | `string?` | 允许访问的角色列表，多个角色用逗号分隔（如 `"admin,developer"`） |
| `Template` | `IDataTemplate?` | 内容模板（`[Content]` 属性，XAML 中直接写 `<DataTemplate>`） |

### PermissionService

| 成员 | 类型 | 说明 |
|------|------|------|
| `CurrentRole` | `string` | 当前用户角色（静态属性） |
| `HasPermission(roles)` | `bool` | 检查当前用户是否拥有指定角色之一 |

## 工作原理

```
┌─────────────────────────────────────────────────────────┐
│                   PermissionWrapper                      │
├─────────────────────────────────────────────────────────┤
│  1. 检查 PermissionService.HasPermission(Roles)         │
│                                                          │
│  2. 无权限:                                              │
│     - IsVisible = false (不占位，不产生 Spacing)         │
│     - 不调用 DataTemplate.Build() (不实例化子控件)       │
│                                                          │
│  3. 有权限:                                              │
│     - IsVisible = true                                   │
│     - 调用 DataTemplate.Build() 实例化子控件             │
│     - 将子控件添加到 VisualTree                          │
└─────────────────────────────────────────────────────────┘
```

## 示例

运行项目后，修改 `PermissionService.CurrentRole` 的值来测试不同角色的显示效果：

| 角色 | 可见按钮 |
|------|---------|
| `developer` | 绿色（admin,developer）、蓝色（developer） |
| `admin` | 绿色（admin,developer）、TestUserControl（admin） |
| `guest` | 橙色（guest） |

## 项目结构

```
Avalonia.PermissionWrapper/
├── Controls/
│   └── PermissionWrapper.cs    # 权限包装控件
├── Services/
│   └── PermissionService.cs    # 权限服务（当前角色管理）
├── Views/
│   └── MainWindow.axaml        # 使用示例
└── ...
```

## License

MIT

