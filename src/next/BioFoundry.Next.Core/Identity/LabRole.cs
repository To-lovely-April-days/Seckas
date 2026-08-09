namespace BioFoundry.Next.Core.Identity;

/// <summary>
/// 角色。
/// </summary>
/// <remarks>
/// 四个角色的划分依据是**能力与风险的分界**，不是职级：
///
/// 写化学和配硬件是两种能力、两种风险——改配方错了毁一批，
/// 改台面标定错了毁设备甚至伤人，所以方法工程师与系统工程师分开。
///
/// 主管只批准不编写。这一条是整个合规的支点：
/// 系统必须**拒绝**同一个人既当作者又当批准人，靠代码拒绝，不靠流程约束。
/// </remarks>
public enum LabRole
{
    /// <summary>操作员。跑批次、填批次变量、响应报警。</summary>
    Operator,

    /// <summary>方法工程师。写配方、定义变量、决定哪些变量允许批次覆盖。</summary>
    MethodEngineer,

    /// <summary>系统工程师。台面布局、可寻址位、驱动装配、标定、用户管理。</summary>
    SystemEngineer,

    /// <summary>主管。批准配方放行、批准无人值守运行、越过联锁。不编写。</summary>
    Supervisor
}

/// <summary>可授予的权限。</summary>
public enum LabPermission
{
    /// <summary>启动、暂停、停止批次，响应报警。</summary>
    RunBatch,

    /// <summary>
    /// 修改批次网格里的值。
    /// </summary>
    /// <remarks>
    /// 范围恰好是配方里标了「批次可覆盖」的那些变量。
    /// <b>权限边界与数据结构边界完全重合</b>——检查退化成一次属性查询，
    /// 不需要另建一张权限表，也就没有"表和数据漂移"的问题。
    /// </remarks>
    EditBatchValues,

    /// <summary>修改配方步骤，以及不允许批次覆盖的变量。</summary>
    EditRecipe,

    /// <summary>电子签名批准配方放行。</summary>
    ApproveRecipe,

    /// <summary>台面布局、可寻址位、驱动装配、标定。</summary>
    ConfigureHardware,

    /// <summary>
    /// 批准无人值守运行。
    /// </summary>
    /// <remarks>
    /// 有人守着跑和没人守着跑是两个风险等级，不能共用一个「开始」按钮。
    /// 黑灯实验室里这是最需要单独把关的一道。
    /// </remarks>
    ApproveUnattendedRun,

    /// <summary>
    /// 越过安全联锁。
    /// </summary>
    /// <remarks>
    /// 必须带理由并签名。<b>不提供"静默忽略"这个选项</b>——
    /// 那是老代码 136 处空 catch 的同一种病，只是在化学场景下后果更严重。
    /// </remarks>
    OverrideInterlock,

    /// <summary>用户与角色管理、审计导出。</summary>
    ManageUsers
}

/// <summary>角色到权限的映射。</summary>
/// <remarks>
/// 写成静态矩阵而不是可配置的表：四个角色的边界是安全设计的一部分，
/// 现场随手改角色权限等于绕过设计。要调整就改这里、走版本发布。
/// </remarks>
public static class RolePermissions
{
    private static readonly Dictionary<LabRole, LabPermission[]> Matrix = new()
    {
        [LabRole.Operator] =
        [
            LabPermission.RunBatch,
            LabPermission.EditBatchValues
        ],

        [LabRole.MethodEngineer] =
        [
            LabPermission.RunBatch,
            LabPermission.EditBatchValues,
            LabPermission.EditRecipe
        ],

        [LabRole.SystemEngineer] =
        [
            LabPermission.ConfigureHardware,
            LabPermission.ManageUsers
        ],

        [LabRole.Supervisor] =
        [
            LabPermission.RunBatch,
            LabPermission.EditBatchValues,
            LabPermission.ApproveRecipe,
            LabPermission.ApproveUnattendedRun,
            LabPermission.OverrideInterlock
        ]
    };

    public static bool Has(LabRole role, LabPermission permission)
        => Matrix.TryGetValue(role, out var granted) && granted.Contains(permission);

    public static IReadOnlyList<LabPermission> Of(LabRole role)
        => Matrix.TryGetValue(role, out var granted) ? granted : [];
}
