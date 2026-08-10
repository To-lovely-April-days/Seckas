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
  "recipes": [                       // 配方 = 模板。方法工程师的领域
    {
      "id": "...",                   // 这个**版本**的 Id。批次钉的是它
      "familyId": "...",             // 跨版本不变，用来串起 v1 v2 v3
      "version": 2,
      "name": "格氏加成通法",
      "subject": "Vessel",           // Vessel 批式 / FlowPath 流动
      "status": "Approved",
      "variables": [
        {
          "key": "滴加温度",          // 步骤里写 {滴加温度} 引用它
          "displayName": "滴加温度",
          "kind": "Number",
          "unit": "°C",
          "defaultValue": "-10",
          "minimum": -20, "maximum": 0,
          "isBatchEditable": true,   // ← 安全的修改区域就是这一位
          "isRequired": false,
          "note": "高于 0 °C 会明显起副反应"
        }
      ],
      "steps": [
        {
          "id": "...",
          "operationId": "dosing.dropwise",
          "displayName": "滴加格氏试剂",
          "arguments": { "物料": "{试剂}", "加入量": "{当量} eq", "控温上限": "{滴加温度}" },
          "duration": "{滴加时长}",   // 时长可以整段是一个变量
          "tolerance": "Critical"
        }
      ],
      "signatures": [
        { "actorId": "...", "meaning": "Approved", "contentHash": "9F2C…", "at": "..." }
      ]
    }
  ],
  "batches": [                       // 批次 = 实例化。操作员的领域
    {
      "id": "...",
      "name": "20260809-A",
      "recipeId": "...",             // 钉死配方的某一版，不是配方族
      "recipeName": "格氏加成通法",   // 快照，配方改名后这里仍是当时的名字
      "recipeVersion": 2,
      "expansion": "FullFactorial",  // Positional / FullFactorial / Worklist
      "status": "Released",
      "targets": [
        // 三段合起来才是完整地址：设备 + 位组 + 位号
        { "id": "...", "instrumentId": "8f1c...", "groupId": "positions",
          "address": "03", "label": "反应块A" }
      ],
      "factors": [
        { "variableKey": "滴加温度", "levels": ["-15", "-10", "-5"] }
      ],
      "overrides": { "试剂": "苯基溴化镁" },
      "worklist": []
    }
  ],
  "processes": [                     // 流程 = 展开结果。已经没有 {变量} 了
    {
      "id": "...",
      "name": "20260809-A（格氏加成通法 v2）",
      "sourceBatchId": "...",        // 有它就说明是展开出来的，不许手改
      "startup":  { "id": "...", "name": "启动流程", "steps": [] },
      "shutdown": { "id": "...", "name": "收尾流程", "steps": [] },
      "sequences": [
        {
          "id": "...",
          "name": "格氏加成通法 #1 · 反应块A 03",
          "subject": "Vessel",
          "vesselSpec": "03",              // 位号
          "targetInstrumentId": "8f1c...",
          "targetZoneGroupId": "positions",
          "steps": [
            {
              "id": "...",
              "operationId": "dosing.dropwise",
              "instrumentId": "8f1c...",
              "displayName": "滴加格氏试剂",
              "arguments": { "物料": "苯基溴化镁", "控温上限": "-15" },
              "targetSeconds": 1800,
              "tolerance": "Critical"
            }
          ]
        }
      ]
    }
  ],
  "journal": [                       // 变更流水。黑灯运行唯一的目击者
    {
      "sequence": 41, "at": "...", "actorId": "...", "actorName": "张工",
      "actorRole": "MethodEngineer", "targetKind": "配方变量",
      "targetName": "滴加温度", "property": "Maximum", "oldValue": "5", "newValue": "0"
    }
  ]
}
```

`processes` / `recipes` / `batches` / `journal` 都是在 `schemaVersion` 1 上**追加**的字段，
没有升版本：早于它们的文件里没有这些项，读出来是空列表，语义正确。
升版本要留给"读不出来或会读错"的改动，追加可选字段不算。

磁盘格式（`ProgramDocument`）和运行时模型（`WorkcellProgram`）是两套类型，刻意分开：
运行时模型可以随便重构，磁盘格式改动必须过 `schemaVersion`。
读到比自己新的 `schemaVersion` 会拒绝打开并说明原因，不会读一半。

**枚举一律存字符串字面量，映射逐个列在 `DocumentText` 里，不用 `Enum.TryParse` 兜底。**
用 `nameof(RecipeStatus.Draft)` 或 `TryParse` 都等于把文件格式绑到 CLR 标识符上：
有人把 `Draft` 改名，编译照过，从此写出去的是另一个字符串，
老文件读回来静默落到兜底值——用户看到的是"打开老方法之后已批准的配方全变成草稿了"，
而且没有任何报错。逐个列出来之后，改枚举名会在 `DocumentText` 里编译不过。

读不认识的字符串一律回落到**最保守**的那一个：
状态回落到草稿（读不懂的东西不能自动获得"可以开跑"的资格），
角色回落到操作员（权限最小），时序容差回落到 `Bounded`
（回落到 `Flexible` 会让本来不许挪的步骤变成调度器眼里可以随便挪的步骤）。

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

### 配方 / 批次 两层

**权限边界要和数据结构边界重合。** 配方是方法工程师的领域（步骤、时序、安全动作、
哪些参数允许被改），批次是操作员的领域（在配方划出的安全区里填值、选目标位、跑）。
操作员碰不到步骤，**不是因为界面把入口藏了，是因为 `Batch` 这个类里根本没有存步骤的地方**。
靠界面禁用来做权限，早晚会出现"按钮灰了但接口还能调"。

**"可改"必须配边界，否则等于没有安全区。** `IsBatchEditable` 单独一位是不够的：
可改的数值必须有上下限，可改的选项必须有候选，否则只是把责任从写配方的人
转移给了填值的人——而填值的人正是我们假设他不熟悉这套化学的那个人。
`RecipeValidator` 把这条报成**错误**，不是警告。

**同一条判据只能有一段实现。** 配方校验缺省值、批次校验填进去的值，走的都是
`ValueCheck.Check`。分成两份的话，早晚出现"编辑器说合法、发布时说不合法"，
或者更糟的反过来；用户从此不信任校验，而不信任的校验和没有校验是一回事。

**闸门放在模型方法里，不放在界面上。** `Batch.Release()` 自己检查权限、检查配方
是否已批准、跑一遍展开校验，不合格就抛 `BatchReleaseRefusedException`。
界面上的禁用按钮只是提前告诉用户结果。否则将来任何一条新的调用路径
（脚本、接口、定时任务）都会绕过它，而且绕得悄无声息。

**批次钉的是配方的某一个版本，不是配方族。** 配方升版之后老批次仍然指向老版本——
已经跑过的批次不能因为别人改了配方而变成另一件事。

**已批准的配方靠内容哈希做防篡改<i>发现</i>，不做防篡改<i>阻止</i>。**
在每个 setter 上判状态然后抛异常，要求每一个新加的字段都记得加这道判断，
漏一个就有一条静默的绕过路径。绑内容哈希则漏不了：内容一变签名立刻对不上，
`ApprovalBroken` 置位，校验器报错误，`Release()` 拒绝。
这也正是电子签名在现实里的运作方式——它证明的是"签的时候内容长这样"。

**读盘不能走业务方法。** `Recipe.RestoreApproval` / `Batch.RestoreStatus` 单独存在，
就是因为读盘若走 `Approve()` / `Release()`，会当场重新签一次名（署上今天打开文件的人
和今天的时间），或者用今天的权限重新判一遍。「打开一次文件就改一次历史」
是审计里最不能有的事。

**模板与已代入的值是两个类型。** `RecipeStep.Arguments` 允许存在 `{变量}`，
`ProcessStep.Arguments` 不允许。合成一个类的话这条不变式就只能靠约定，
而黑灯运行里没有人在旁边回答"这里填多少"。展开（`BatchMaterializer`）
是唯一的通道，方向单向：配方 → 批次 → 流程，展开出来的流程不许手改。

**上限只能报错，不能静默截断。** 全因子很容易失手（4 个因子各 5 档就是 625 行）。
截断到 512 行之后界面显示 512 行，用户以为跑全了，实际少跑了一百多个条件。

**参数表整表替换，不做逐项可变集合。** 审计要拿到完整的前后值，
而逐项事件只能告诉你"某一项变了"。`SetArgument` 是便利方法，底下仍然是整表替换。

### 能力绑定

**调度只认能力，不认类别。** `InstrumentCategory` 从第三刀起是**纯显示用途**——
图标、色条、仪器库分组。任何一处对它 `switch` 出行为的代码都是回头路。

为什么这么严：老调度器把整个世界压进 `ProcessCategory` 的六个值
（GetPlate / ReturnPlate / Incubate / MultiPlate / Standard / NonPlateProcess），
2136 行调度逻辑的每一处特例都建立在那六个值上。结果是**接入一台不属于这六类的设备
意味着改调度器，而不是装一个驱动**。我们要"任何设备都能以驱动插件接入"，
就不能让设备的种类出现在调度逻辑的条件里，哪怕只出现一次。

**能力是开放字符串。** 新驱动可以声明我们从没听说过的 `acme.microwave`，
配方引用它，匹配照样工作，不需要我们发版本往枚举里加值。
`CapabilityIds` 里的常量只是内置那一套的约定名，防止内置动词和内置设备
因为打错一个字而对不上——那种错是安静的。

**「能加热」不是有用的声明，「−40 ~ 200 °C，分辨率 0.1 °C，带一路」才是。**
没有限值，匹配只能停在"类别对得上"，于是 180 °C 的保温被派给上限 150 °C 的循环浴，
匹配阶段成功，真跑起来才失败——黑灯运行里没人在旁边发现这件事。

**单位对不上一律判不通过，不换算也不硬比。** 拿 5 g 去和 5 mL 比大小，
结果没有意义，而"没有意义"会伪装成"通过"。所以「加液」和「加固体」是两个动词：
合成一个的话，「加入量」在液体上是 mL、在固体上是 g，限值校验就只能放弃。

**匹配必须能说出为什么不行，而且带具体数字。**「没有可用设备」会让客户的工程师
直接打电话给我们；「循环温控做不了：这一步要 180 °C，它的上限是 150 °C」他自己就能解决。
`CapabilityMismatch.Kind` 是个字段，不要去解析提示文字——
靠关键词判断的话，哪天有人改了文案，判断就静默失效了。

**并发数直接决定排程能压多紧。** 八位平行反应块的 `Concurrency` 是 8。
当成 1，八个批次会被排成串行，一天的活跑成一周；反过来把 1 当成 8 更糟，
排出来的计划根本跑不了。

**可行性在开跑之前验证完，不边跑边试探。** GBG 派不出去就等，卡住了再找恢复仪器
把板子挪去暂存位——那套模型建立在"被加工的对象可以随时搬走"之上。
化学里不成立：一个已经开始滴加的放热反应没有"暂停等资源"这个选项。
`ReadinessValidator` 是"预留-验证"取代"检测-恢复"的第一块。

**配方不依赖台面。** 所以设备相关的检查放在 `ReadinessValidator`，不放进
`RecipeValidator`——一份配方要能拷到另一个工作站去跑，
它不该知道任何一台具体设备的存在。

### 可寻址位

**一个位子的完整地址是三段：设备 GUID + 组 Id + 位号。** 少任何一段都不够。
两台反应块上都有 01 号位；一台过滤单元上，上样位和收集位也都有 01。
只比位号的检查会"碰对"，而碰对了和确实是那个位子是两回事。

**位组是列表，不是单组。** 过滤单元有上样位也有收集位。
做成单组的话，第一次遇到双组设备要连着持久化格式一起改。

**并发数以位子的实际数量为准，不看手写的 `Concurrency`。**
两个数迟早不一致（加了两个位子却忘了改数字），而不一致的后果是
排出一份跑不了的计划。有唯一真相就不要留第二处——
`CapabilityGrant.Concurrency` 只在没有位组时才是真相。

**位号补零到两位。** `02` 和 `10` 按字符串排序也要是对的。
界面上"10 排在 2 前面"看着不起眼，找位子的时候很烦人。
网格用行字母 + 两位列号（`A01`~`D06`），那是实验室通行的写法——
换成自创的编号只会让人对着软件和对着实物两套说法。

**同一个位子不能被两行同时占。** 这是批次层最要紧的一条检查：
排程发现不了它——在排程眼里那只是同一台设备上的两份活，排开就是了，
而"排开"恰恰解决不了问题，因为第一份跑完之前容器里还有东西。

**位号真伪在运行前检查那一关查，不在配方层查。** 配方不知道要跑在哪个台面上，
所以 `ValueKind.Zone` 在配方层只查非空。这和 `ValueKind.Material` 的
"还没做"不是一回事：位号是**查不了**（那一关在别处，而且是有的），
物料是**整条链路上都还没有人查**。两者的处置办法不同，提示要分开说。

## 界面推进顺序

| # | 视图 | 状态 |
|---|---|---|
| 1 | Start | ✅ 已完成（含新建/打开/保存/另存为，Ctrl+N/O/S/Shift+S） |
| 2 | Layout | 🚧 台面布局可用：仪器库拖放、台面内拖动、旋转、缩放、属性编辑、随方法存盘、吸附对齐、键盘微调、重叠/超界校验 |
| 3 | Process | 🚧 三层模型可用：工作站流程 / 工序序列 / 步骤，按台面仪器列出可用操作、点击追加、选中、上下移动、删除、随方法存盘。<br>待做：拖拽、步骤参数编辑、启动/收尾流程展开 |
| 4 | 配方 | 🚧 模型与校验已完成（见下），界面待开始 |
| 5 | 批次 | 🚧 模型、展开、工作单导入已完成，界面待开始 |
| 6 | Advanced | 待开始 |
| 7 | Run | 待开始 |
| 8 | Schedule | 待开始（需自研甘特控件） |

顺序理由：Start 是全新代码，建它就必须先立起外壳、导航、令牌、真实数据绑定——
这是走通架构的最小骨架。Schedule 排最后是因为要自研甘特图（Avalonia 生态没有现成的调度甘特），
让它有前面几个视图的经验垫底。

## 领域模型推进顺序

界面之前先把模型立对。顺序是按"后面每一刀都要用到它"排的：

| # | 内容 | 状态 |
|---|---|---|
| 1 | 审计 / 身份 / 权限 / 时间源 | ✅ `IClock`、`LabRole` + 权限矩阵、`ChangeJournal`、`ApprovalSignature`（绑内容哈希、职责分离由代码拒绝） |
| 2 | 配方 / 批次 两层 | ✅ `Recipe`（变量 + 步骤模板 + 版本 + 签名）、`Batch`（逐位映射 / 全因子 / 工作单）、`BatchExpander`、`BatchMaterializer`、操作参数声明 |
| 3 | 能力绑定 | ✅ `CapabilityGrant` + `CapabilityLimit`（范围、单位、分度、并发）、`CapabilityMatcher`（带原因分类）、`DeckCapabilityIndex`、`ReadinessValidator`；22 个动词各自声明所需能力，16 台内置设备各自声明限值；`InstrumentCategory` 降为纯显示 |
| 4 | Zone / 可寻址位 | ✅ `Zone` + `ZoneGroup`（`Linear` / `Grid` 两种工厂）；`BatchTarget` 与 `ProcessSequence` 都带三段地址；并发数由位数决定；位号存在性、目标位重复、位号类参数三项校验 |
| 5 | 报警状态机 | ✅ `AlarmLevel` 五级（提示 / 警告 / 故障 / 安全停车 / 急停）+ `AlarmResponse` 一张表定义每一级的处置；`RequiresSafeStateOnFault` 由 bool 换成 `SafeAction`（三态：不做 / 做得到就做 / 必须做到）；`ReadinessValidator` 开跑前逐项核对台面做不做得到 |

第 5 条的要点：黑灯场景下**安全动作必须在危险步骤开始<i>之前</i>就备好**。
故障时才去想该怎么办是不成立的——会坏的那部分正是"想"这件事本身。

落到代码上就是 `ReadinessValidator.CheckSafeState`：一个滴加步骤声明了"失败就泄压"，
而台面上没有任何设备能泄压——这件事今天不会有任何症状，编辑器不报、批次能发、排程排得开，
一直到某个凌晨三点真的失控，运行层去找泄压的设备，找不到。

三态（`SafeActionLevel`）是为了不把这个判断交给一条通用规则：带压流动体系没有泄压能力是错，
常压批式反应没有则不是，而这个判断只有写动词的人做得了。「做得到就做」的缺口整份方法只说一条——
逐步说的话一份七步的流动方法会打出七条一模一样的黄字，而人对重复黄字只有一种反应：
学会不看这个面板，连同里面的红字一起。

## 与设计稿的有意偏离

设计稿 `gbgscheduler.html` 里品牌名是 "Green Button Go"——那是 BioSero 的产品名和商标，
不能出现在发布的软件里。这里统一用 "BioFoundry Scheduler"。

## 注意

- `AvaloniaVersion` 定义在 `Directory.Build.props`，当前锁 `11.2.3`。开工前确认一下有没有更新的 11.x。
- 编译期绑定（`AvaloniaUseCompiledBindingsByDefault`）暂时关着。等界面稳定后再开，
  开的时候需要给每个 `DataTemplate` 补 `x:DataType`。开了之后绑定写错是编译错误而不是运行时静默失败。
