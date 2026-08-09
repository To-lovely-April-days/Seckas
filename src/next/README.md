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

## 方法文件格式

沿用 `.pro` 扩展名，但内容是 **JSON**，与老版本 `XmlSerializer` 的产物不通用。
打开老文件时会明确提示"这不是本版本的方法文件"，而不是崩溃或读出半个方法。

现在没有客户在用，这是唯一能自由定格式的窗口，所以趁早换掉：
老格式把 CLR 类名直接当 XML 元素名，重命名任何一个类都会让历史文件读不出来。

```jsonc
{
  "schemaVersion": 1,
  "kind": "biofoundry.program",
  "name": "示例方法",
  "deck": {
    "widthInMillimeters": 3000,
    "depthInMillimeters": 1800,
    "instruments": [
      {
        "id": "8f1c...",          // 稳定 GUID，所有引用都走它，不许用名字
        "definitionId": "beckman.biomek-i5",
        "instanceName": "Biomek i5",
        "leftInMillimeters": 900,
        "topInMillimeters": 500,
        "rotationInDegrees": 0
      }
    ]
  },
  "processes": [
    {
      "id": "...",
      "name": "工作站流程 1",
      "startup":  { "id": "...", "name": "启动流程", "labware": "Default", "steps": [] },
      "shutdown": { "id": "...", "name": "收尾流程", "labware": "Default", "steps": [] },
      "plateProcesses": [
        {
          "id": "...",
          "name": "384 MTP",
          "labware": "Default",
          "steps": [
            {
              "id": "...",
              "operationId": "storage.get-from-hotel",
              "instrumentId": "8f1c...",   // 指向台面上那台仪器的 GUID
              "displayName": "Get From Hotel"
            }
          ]
        }
      ]
    }
  ]
}
```

`processes` 是在 `schemaVersion` 1 上**追加**的字段，没有升版本：
早于它的文件里没有这一项，读出来是空列表，语义正确（那时候还没有流程）。
升版本要留给"读不出来或会读错"的改动，追加可选字段不算。

磁盘格式（`ProgramDocument`）和运行时模型（`WorkcellProgram`）是两套类型，刻意分开：
运行时模型可以随便重构，磁盘格式改动必须过 `schemaVersion`。
读到比自己新的 `schemaVersion` 会拒绝打开并说明原因，不会读一半。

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

**确认按钮写后果，不写"下一步"。** `继续` / `确定` 这类文案让用户在最该停顿的地方
读不到信息。写成 `不保存并继续`、`覆盖并保存`——用户该读到的是<b>这一下会发生什么</b>。
会丢数据的按钮走 `Button.std.danger`（红描边），安全的那个保持默认灰底。

**每条校验都要给出处置办法。** `LayoutIssue` 有 `Message` 和 `Remedy` 两段：
第一行说哪儿不对，第二行说怎么办。只说前者，用户知道错了却不知道下一步做什么——
我们的目标用户是客户的工程师，不是天天用这个软件的人。
想不出处置办法的检查，本身就该重新考虑要不要做。

**时间只有一个来源。** 全系统只能通过 `IClock` 取当前时间。散落的 `DateTime.Now`
会让仿真跑不了（时间不能冻结也不能快进，而黑灯运行动辄十几小时）、
审计时间戳来源不唯一、测试没法构造"恰好超时"这类场景。

**模型只描述"改了什么"，不知道"谁改的""什么时候"。** 模型事件带
`ModelChange`（对象 / 属性 / 旧值 / 新值），身份和时间由 `IChangeJournal`
落账时补上。这样领域类不用背身份和时钟两个依赖，测试里造一次变更
也不需要先造一个登录用户。

**模型事件必须带旧值。** 不用 `INotifyPropertyChanged`——它只说"某个属性变了"，
补不出"从 900 改成了 1200"，审计就是空的。两套通知机制并存迟早不一致，
所以模型层只保留带载荷的 `Changed`，界面层自己适配。

**电子签名必须绑内容哈希。** 只记"某人批准了配方 v4"是没用的：
之后有人改了 v4，那条签名仍显示已批准，而它批准的东西已经不存在了。
`ApprovalSignature.ContentHash` 一变签名立刻失效，这才叫签名。

**职责分离靠代码拒绝，不靠流程约束。** 批准人不能是作者——
`Signing.Sign` 直接抛 `SigningRefusedException`。靠流程约束的意思是
"总有一天会有人为了赶工绕过它"。

**权限边界与数据结构边界重合。** 操作员能改的范围恰好是配方里标了
「批次可覆盖」的那些变量。权限检查退化成一次属性查询，不需要另建
一张权限表，也就没有"表和数据漂移"的问题。

**异常不许静默吞掉。** 至少走一次 `AppLog`。老代码全仓 136 处空 `catch`，
最集中的是驱动层——硬件通讯失败被静默丢弃，在机械臂场景下会让故障静默传播。

**长任务命令用 `AsyncRelayCommand`。** 它执行期间自动禁用自己。
老代码 `RunViewModel.Run` 因反编译遗留的 `goto` 落穿，一次点击触发两条启动路径。

**标脏从模型往外冒，不靠调用点自觉。** 改动 `Deck`（尺寸、增删仪器、改某台仪器的
名称/位置/角度）会触发 `Deck.Changed`，`WorkcellProgram` 订阅它并自己 `MarkDirty()`。
不要在 ViewModel 里手动调 `MarkDirty()`——那样每加一条修改路径都得记得补一次，
漏一条用户就会在关窗口时被无声吞掉改动。加新的子模型时照 `Deck` 的样子把事件接上去。

**区分 `IWorkcellSession.Changed` 和 `ProgramChanged`。** 前者连"内容变脏了"都会触发，
后者只在**换了方法**时触发。重建列表这类操作只能订阅后者——
订阅前者会导致拖动仪器的第一下就把整个画布清空重建，拖动对象半路消失。

**台面是示意图，不是物理模型。** 官方手册（GBG 2015 用户手册第 8、11 页）写得很明确：
「no measurements are used; **distances between instruments do not need to be to scale**」、
「**instrument locations do not have to reflect actual positions** ... distances between
instruments are not used except for visual effect」。板子怎么在仪器间流转由 Process 页
的声明式流程定义，跟台面坐标无关；"Zone" 指的是**某台仪器内部的分区**（比如转盘的哪几个
stack），在仪器配置窗口里设，也不是台面上的东西。

同一份手册又写了「**Hardware dimensions are to scale**」——仪器**尺寸**是真的，
只有**相对位置**是示意的。这条线划分了我们做什么、不做什么：

- 只依赖尺寸的检查照做：占地重叠、超出台面。它们说的是"这张图画错了"。
- 依赖相对位置的检查一律不做：机械臂够不够得着、走位距离。用户按示意随手摆是被允许的，
  这类检查只会一直响，最后连真问题也一起被无视。

**校验的严重程度要对得起判据。** 只有几何上确定的事实才报**错误**。
判据本身依赖估算值的检查（将来如果有）只能报**警告**。

**几何口径三处必须一致。** `Deck.Clamp`、`DeckSnapper`、`LayoutValidator` 都按
**未旋转**的占地矩形算。不一致会立刻表现为"吸到边缘又被推回来"或者
"刚吸附贴边就报重叠"这类抖动。重叠判定还留了 0.5mm 容差，因为吸附贴边后
两个坐标在浮点上并不严格相等。

**容差、阈值这类"手感"参数定在像素，不要定在毫米。** 用户感知的是屏幕距离。
吸附容差如果定成毫米，放大到 400% 会大得满台面乱吸，缩小到 25% 又几乎吸不上。
换算成毫米是在用的那一刻做（`像素 / Scale`）。

**视图模型订阅模型事件时要能断开。** 模型比视图模型活得久（模型属于方法，
视图模型属于当前这次渲染）。重建前对旧的每一个调 `Detach()`，
否则每来回切一次页面就在每台仪器上多挂一个处理器。

## 界面推进顺序

| # | 视图 | 状态 |
|---|---|---|
| 1 | Start | ✅ 已完成（含新建/打开/保存/另存为，Ctrl+N/O/S/Shift+S） |
| 2 | Layout | 🚧 台面布局可用：仪器库拖放、台面内拖动、旋转、缩放、属性编辑、随方法存盘、吸附对齐、键盘微调、重叠/超界校验 |
| 3 | Process | 🚧 三层模型可用：工作站流程 / 板流程列 / 步骤，按台面仪器列出可用操作、点击追加、选中、上下移动、删除、随方法存盘。<br>待做：拖拽、步骤参数、启动/收尾流程展开 |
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
