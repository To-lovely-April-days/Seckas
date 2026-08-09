# BioFoundry Next（Avalonia 重构）

老的 WPF 版本（`src/BioFoundry.sln`）冻结，只作行为参照。新功能一律在这里做。

## 为什么另起一套

老代码的核心（`BioFoundry.ApplicationManager`）是从 BioSero Green Button Go 反编译改名而来，
留下大量机器生成的痕迹（`XxxPrivate` 字段名、冗余临时变量、`IL_` 残留标签、零注释）。
目标是把功能**还原成可维护的自有实现**，而不是把反编译产物搬进新文件。

选 Avalonia 而不是继续 WPF，一个重要原因就是它**在物理上阻止"假还原"**——
每个视图都必须重新表达，团队才会真正拥有它。

## 工程结构

```
BioFoundry.Next.Core/       领域层。禁止引用任何 UI 框架
BioFoundry.Next.Desktop/    Avalonia 界面层
```

**`Core` 不得引用 Avalonia / WPF / WinForms。** 这条是硬约束。
老代码把 `System.Windows.Media.Brush` 和 `System.Windows.Visibility` 直接放进领域模型
（`Instrument.ColorBrush`、`Process.IsInPoolVisibility`），正是那些类型让跨平台变得困难。
新代码里颜色一律 `string`(hex) 或语义枚举，可见性一律 `bool`。

## 跑起来

```bash
cd src/next
dotnet restore
dotnet run --project BioFoundry.Next.Desktop
```

方法目录：Windows 下 `C:\BioHandler\Programs`，其他平台 `~/.biofoundry/Programs`。
可用环境变量 `BIOFOUNDRY_ROOT` 覆盖：

```bash
BIOFOUNDRY_ROOT=/tmp/bf dotnet run --project BioFoundry.Next.Desktop
```

首次运行会自动建目录。往里放几个 `.pro` 文件，Start 页就会列出来。

## 约定

**颜色。** 视图里禁止出现颜色字面量。所有颜色进 `Themes/Tokens.axaml`，
分 `Palette.*`（原始色值）和语义名两层，视图只用语义名。
老代码有 212 处 hex 字面量绕过令牌层、4 个互相冲突的"主色"，不要重蹈。

**状态到颜色的映射。** 走 `ResourceLookupConverter`，映射规则只存在于 `Tokens.axaml` 一处。
不要在 ViewModel 里返回 `IBrush`——那是 `Instrument.ColorBrush` 那个问题的开端。

**不要假数据。** 没有真实来源的字段显示 `—` 或空状态说明，不要为了截图好看而编。
老版本运行页顶部那个"当前时间"是 `{x:Static sys:DateTime.Now}` 在 XAML 解析时求值一次的，
时钟永远停在页面加载那一刻——这类假数据会让操作员不信任整个界面。

**不要空壳按钮。** 功能没接通的控件要么不放，要么明确禁用并在 ToolTip 里说明原因
（见 `MenuBarView` 的运行控制条）。

**异常不许静默吞掉。** 至少走一次 `AppLog`。老代码全仓 136 处空 `catch`，
最集中的是驱动层——硬件通讯失败被静默丢弃，在机械臂场景下会让故障静默传播。

**长任务命令用 `AsyncRelayCommand`。** 它执行期间自动禁用自己。
老代码 `RunViewModel.Run` 因反编译遗留的 `goto` 落穿，一次点击触发两条启动路径。

## 界面推进顺序

| # | 视图 | 状态 |
|---|---|---|
| 1 | Start | ✅ 已完成 |
| 2 | Layout | 待开始 |
| 3 | Process | 待开始 |
| 4 | Advanced | 待开始 |
| 5 | Run | 待开始 |
| 6 | Schedule | 待开始（需自研甘特控件） |

顺序理由：Start 是全新代码，建它就必须先立起外壳、导航、令牌、真实数据绑定——
这是走通架构的最小骨架。Schedule 排最后是因为要自研甘特图（Avalonia 生态没有现成的调度甘特），
让它有前面五个视图的经验垫底。

## 与设计稿的有意偏离

设计稿 `gbgscheduler.html` 里品牌名是 "Green Button Go"——那是 BioSero 的产品名和商标，
不能出现在发布的软件里。这里统一用 "BioFoundry Scheduler"。

## 注意

- `AvaloniaVersion` 定义在 `Directory.Build.props`，当前锁 `11.2.3`。开工前确认一下有没有更新的 11.x。
- 编译期绑定（`AvaloniaUseCompiledBindingsByDefault`）暂时关着。等界面稳定后再开，
  开的时候需要给每个 `DataTemplate` 补 `x:DataType`。开了之后绑定写错是编译错误而不是运行时静默失败。
