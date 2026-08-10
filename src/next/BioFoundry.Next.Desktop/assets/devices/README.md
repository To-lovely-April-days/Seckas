# 设备照片

文件名就是**驱动 id**，和 `BuiltInInstrumentCatalog` 里的 `Id` 一致：

```
pump-1.png        列表和台面上的缩略图
pump-1@2x.png     属性面板那张大图
```

放在这里的 PNG 会跟着编译拷到运行目录的 `assets\devices\`，
程序按 `AppContext.BaseDirectory\assets\devices` 去找。

**缺图不会让界面裂**——回落到内置矢量图标（十九台设备共用十三个形状，
认得出大类但认不出具体型号）。所以一台刚接进来的新设备，在美工出图之前
也能摆上台面。

台面页工具条上有「设备图片自检」，逐台报两份图在不在、多大。
把 `@2x` 放成 64×64 这种事，光看界面看不出来。

当前的 19 个 id：

| 驱动设备 | | 器皿 |
|---|---|---|
| `pump-1` `needle-1` `hplc-1` | `balance-1` `cryo-1` `ir-1` | `reactor-a` |
| `capper-1` `wash-1` `stir-1` | `robot-1` `valve-1` `syringe-1` | `rack-r` |
| `rotavap-1` `store-1` `spe-1` | | `rack-v` `rack-spe` |
