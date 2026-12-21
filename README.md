# VPet.TravelPet.Interface

简体中文 | [English](./README_en.md)

虚拟桌宠模拟器《旅行桌宠》DLC（`VPet.TravelPet`）的开源跨插件接口契约库。供第三方 MOD 接入旅行手机「其他软件」、旅行控制、小屋与技能、更好旅行商店及零版银行。

- 项目仓库：<https://github.com/LorisYounger/VPet.TravelPet.Interface>
- NuGet 包：<https://www.nuget.org/packages/VPet.TravelPet.Interface>
- 超模 MOD 规范：[Mod Balance Rules.md](./Mod%20Balance%20Rules.md)

## 安装

通过 NuGet 安装开发包：

```shell
dotnet add package VPet.TravelPet.Interface
```

或在 `.csproj` 中添加引用：

```xml
<PackageReference Include="VPet.TravelPet.Interface" Version="1.0.0" />
```

## 在 `info.lps` 中声明加载顺序

- **必需依赖旅行桌宠的扩展 MOD**：
  ```lps
  require#TravelPet:|
  ```
- **可选联动 MOD（未安装旅行桌宠时也可正常启动）**：
  ```lps
  after#TravelPet:|
  ```

## 接口与类型概览

| 类别 | 主要类型 | 支持的功能 |
| --- | --- | --- |
| 主接口 | `ITravelPetApi` | 查询旅行目录与实时状态、读写出发前预设背包、出发前路线与续航估算（`EstimateTrip`）、发车/暂停/恢复/提前返程、旅途喂食与道具/体验券使用、处理路途事件/景点剧情/员工证直达指定成功结局（`UseStaffBadge`）/结算、读取旅行日志、浏览与购买更好旅行商店商品、打开旅行桌宠原生窗口，以及订阅 `StateChanged` / `SaveReloaded` / `Paused` / `RoadEventTriggered` / `ReturnedToIdle` 事件 |
| 旅行手机扩展 | `PhoneAppItem` | 通过 `RegisterPhoneApp` / `UnregisterPhoneApp` / `NotifyPhoneAppsChanged` 向旅行手机「其他软件」文件夹注册 MOD 入口；优先支持宿主 `ImageSources` 键名（`ImageKey`），也支持本地图片路径、内存图片字节或字符图标、主题色、排序权重、红点/文字角标、显隐切换与点击回调 |
| 小屋与技能 | `ITravelHouseApi`（`api.House`） | 读取全屋房间与家具摆放布局、开关或切换桌宠小屋浏览、升级或重置 20 项小屋技能、购买扩建下一间房 |
| 零版银行与股市 | `ITravelBankApi`（`api.Bank`） | 读取账户/鉴权状态/存单/持仓/挂单快照；支持活期存取与领息、定期存单开立与兑付、首航周转金与普通贷款预览/办理/还款、12 家公司行情/成交明细/7 日与日内走势盘口查询、股票限价下单/撤单与成交同步（`SyncStockAsync`） |
| 数据模型与枚举 | `TravelModels.cs`、`HouseModels.cs`、`BankModels.cs` | 所有快照类、`TravelActionResult` 操作结果以及 `TravelPhase`、`TravelIncomePreference`、`TravelWindowKind` 枚举 |

## 快速示例：向旅行手机「其他软件」注册入口

当至少有一个可见 MOD 注册入口时，旅行手机主屏第 12 格会自动显示「其他软件」文件夹图标；没有可见入口时自动隐藏。

获取 `ITravelPetApi` 实例时，统一通过宿主的 `DynamicResources[ITravelPetApi.DynamicResourceKey]` 读取（`DynamicResourceKey = "VPet.TravelPet.Api"`）。请根据自己 MOD 的插件类型选择对应写法：

### 普通插件（Windows `MainPlugin`）

```csharp
using VPet.TravelPet.Interface;
using VPet_Simulator.Windows.Interface;

public class MyTravelAddon : MainPlugin
{
    private ITravelPetApi? travelApi;

    public MyTravelAddon(IMainWindow mainwin) : base(mainwin) { }
    public override string PluginName => "MyTravelAddon";

    public override void GameLoaded()
    {
        if (!MW.DynamicResources.TryGetValue(ITravelPetApi.DynamicResourceKey, out var obj)
            || obj is not ITravelPetApi api)
            return;

        travelApi = api;
        travelApi.RegisterPhoneApp(new PhoneAppItem
        {
            Id = "author.myaddon.home",
            Title = "我的工具",
            Description = "点击打开我的旅行小工具",
            // 推荐将图标放在 MOD 的 image/ 目录下，直接通过 ImageKey 引用（例如 image/myaddon/icon.png -> "myaddon_icon"）
            ImageKey = "myaddon_icon",
            FallbackGlyph = "\uF0E6",
            AccentColor = "#2B62C6",
            OnClick = () => OpenMyWindow()
        });
    }

    public override void EndGame()
    {
        travelApi?.UnregisterPhoneApp("author.myaddon.home");
    }
}
```

### 跨平台插件（`UnifiedPlugin`）

```csharp
using VPet.TravelPet.Interface;
using VPet_Simulator.Unified.Interface;

public class MyTravelAddon : UnifiedPlugin
{
    private ITravelPetApi? travelApi;

    public MyTravelAddon(IPetHost host) : base(host) { }
    public override string PluginName => "MyTravelAddon";

    public override void GameLoaded()
    {
        if (!Host.DynamicResources.TryGetValue(ITravelPetApi.DynamicResourceKey, out var obj)
            || obj is not ITravelPetApi api)
            return;

        travelApi = api;
        travelApi.RegisterPhoneApp(new PhoneAppItem
        {
            Id = "author.myaddon.home",
            Title = "我的工具",
            Description = "点击打开我的旅行小工具",
            ImageKey = "myaddon_icon",
            FallbackGlyph = "\uF0E6",
            AccentColor = "#2B62C6",
            OnClick = () => Host.ShowMessage("Hello from TravelPet!")
        });
    }

    public override void EndGame()
    {
        travelApi?.UnregisterPhoneApp("author.myaddon.home");
    }
}
```

### 为应用添加图标（4 种方式）

`PhoneAppItem` 渲染图标时按 `ImageKey > IconPath > IconBytes > FallbackGlyph` 的优先级自动回退（推荐正方形透明 PNG，如 `128×128`）：

1. **宿主图片资源键（`ImageKey`，优先推荐）**：把图片放到 MOD 的 `image/` 目录，由 VPet 宿主自动载入 `ImageSources` 并统一管理（也方便玩家用其他资源包覆盖替换）；直接传资源键名即可（例如 `image/myaddon/icon.png` 对应 `"myaddon_icon"`）：
   
   ```csharp
   ImageKey = "myaddon_icon"
   ```
2. **本地文件路径（`IconPath`）**：传本地 PNG/JPG 文件的绝对路径，适合图标未放入 `image/` 目录的场景：
   ```csharp
   IconPath = Path.Combine(modDir, "icon.png")
   ```
3. **内嵌资源字节（`IconBytes`）**：将图片作为 `EmbeddedResource` 编进 DLL 后读出 `byte[]`，适合单 DLL 分发：
   ```csharp
   using var s = typeof(MyTravelAddon).Assembly.GetManifestResourceStream("MyTravelAddon.icon.png");
   using var ms = new MemoryStream();
   s?.CopyTo(ms);
   IconBytes = ms.ToArray();
   ```
4. **字符 / RemixIcon 图标（`FallbackGlyph` + `AccentColor`）**：无需图片文件，支持普通文字或 RemixIcon 码点（例如 `"\uF0E6"`），并自动配合 `AccentColor` 生成圆角底板；当上述图片未找到或加载失败时也会自动回退到此项。

## 超模 MOD 开发规范

编写旅行桌宠扩展 MOD 时，请遵守完整的 [超模 MOD 限制清单（Mod Balance Rules.md）](./Mod%20Balance%20Rules.md)：

- **每趟旅行必须由玩家发起与确认**，不允许自动定时出发、返程自动续跑或一次确认连跑多趟。
- **出发前必须调用 `CanStartTrip()`（或 `EstimateTrip()`）校验**，仅在返回 `null` 时才能调用 `StartTrip()`。
- **不允许无条件跳过事件领奖、伪造旅行进度、绕过小屋库存/技能限制或绕过银行/股市交易规则**。
- **禁止做空 VPET、创意工坊等与游戏强关联的股票**。
- 若 MOD 包含作弊功能，请在功能生效前调用 `MW.HashCheckOff()`（跨平台插件调用 `Host.HashCheckOff()`）；关闭校验后股票交易将自动进入本地模拟模式。

## 开源协议

本项目基于 [Apache-2.0](./LICENSE) 协议开源。
