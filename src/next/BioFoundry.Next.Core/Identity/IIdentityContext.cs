namespace BioFoundry.Next.Core.Identity;

/// <summary>登录的人。</summary>
/// <param name="Id">稳定标识。<b>审计记录引用它，不引用显示名</b>——名字会改，记录不能因此断链。</param>
/// <param name="DisplayName">界面上显示的名字。</param>
/// <param name="Role">角色。</param>
public sealed record LabUser(string Id, string DisplayName, LabRole Role);

/// <summary>
/// 当前是谁。
/// </summary>
/// <remarks>
/// 审计、权限、签名三件事共用这一个来源。分开做等于把"当前是谁"写三遍，
/// 迟早出现三处不一致——而不一致的审计记录比没有审计记录更糟，
/// 因为它看起来可信。
/// </remarks>
public interface IIdentityContext
{
    /// <summary>当前登录的人。未登录为 null。</summary>
    LabUser? Current { get; }

    /// <summary>当前的人是否有这项权限。未登录一律为 false。</summary>
    bool Can(LabPermission permission);

    event EventHandler? Changed;
}

/// <summary>会话内的身份。</summary>
public sealed class IdentityContext : IIdentityContext
{
    private LabUser? _current;

    public LabUser? Current
    {
        get => _current;
        set
        {
            if (_current == value)
            {
                return;
            }

            _current = value;
            Changed?.Invoke(this, EventArgs.Empty);
        }
    }

    /// <remarks>
    /// 未登录时一律 false，而不是"默认放行"。
    /// 黑灯实验室里没人盯着，默认放行等于没有权限系统。
    /// </remarks>
    public bool Can(LabPermission permission)
        => _current is { } user && RolePermissions.Has(user.Role, permission);

    public event EventHandler? Changed;
}
