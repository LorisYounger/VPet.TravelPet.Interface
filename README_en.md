# VPet.TravelPet.Interface

[简体中文](./README.md) | English

Open-source cross-plugin contract library for the **VPet-Simulator: Travel Pet** DLC (`VPet.TravelPet`). Enabling third-party MODs to integrate with Travel Phone's **Other Apps** folder, travel status and controls, Cottage & buffs, BetterTravel Shop, and Bank Zero.

- Repository: <https://github.com/LorisYounger/VPet.TravelPet.Interface>
- NuGet Package: <https://www.nuget.org/packages/VPet.TravelPet.Interface>
- Mod Balance Rules: [Mod Balance Rules.md](./Mod%20Balance%20Rules.md#en)

## Installation

Install the package from NuGet:

```shell
dotnet add package VPet.TravelPet.Interface
```

Or add a package reference in your `.csproj`:

```xml
<PackageReference Include="VPet.TravelPet.Interface" Version="1.0.0" />
```

## Load Order in `info.lps`

- **MODs that require Travel Pet**:
  ```lps
  require#TravelPet:|
  ```
- **MODs with optional Travel Pet integration**:
  ```lps
  after#TravelPet:|
  ```

## API & Type Overview

| Category | Key Types | Capabilities |
| --- | --- | --- |
| Main API | `ITravelPetApi` | Query destinations/vehicles catalog and live travel status, read/write prepared backpack, estimate pre-trip duration/weight/endurance (`EstimateTrip`), start/pause/resume/return early, feed from backpack and use trip items or trial vouchers, handle road events, destination stories, staff-badge ending jumps (`UseStaffBadge`), and settlement, read Travel Logs, browse and purchase from BetterTravel Shop, open native Travel Pet windows, and subscribe to `StateChanged` / `SaveReloaded` / `Paused` / `RoadEventTriggered` / `ReturnedToIdle` events |
| Travel Phone Extension | `PhoneAppItem` | Register third-party MOD entries into the Travel Phone **Other Apps** folder via `RegisterPhoneApp` / `UnregisterPhoneApp` / `NotifyPhoneAppsChanged`; prefers host `ImageSources` keys (`ImageKey`), and also supports local image paths, in-memory image bytes, fallback glyphs, accent colors, sort order, dot/text badges, visibility toggling, and click callbacks |
| Cottage & Buffs | `ITravelHouseApi` (`api.House`) | Read room and placed furniture layouts, toggle or switch desktop cottage browsing, upgrade or reset all 20 Cottage Buffs skills, and buy the next room expansion |
| Bank Zero & Stocks | `ITravelBankApi` (`api.Bank`) | Read account, stock auth status, fixed deposits, holdings, and pending orders; deposit/withdraw demand savings and claim interest, open/redeem fixed deposits, preview/apply/repay starter and normal loans, fetch 12-company market quotes, recent trades, 7-day metrics, intraday price points and order book, place or cancel limit stock orders, and sync executions (`SyncStockAsync`) |
| Models & Enums | `TravelModels.cs`, `HouseModels.cs`, `BankModels.cs` | Pure snapshot DTOs, `TravelActionResult`, and enums (`TravelPhase`, `TravelIncomePreference`, `TravelWindowKind`) |

## Quick Start: Register an App in Travel Phone "Other Apps"

Whenever at least one visible MOD app is registered, slot 12 on the Travel Phone home screen automatically displays the **Other Apps** folder; it stays hidden when no visible MOD apps are registered.

Retrieve `ITravelPetApi` from the host's `DynamicResources[ITravelPetApi.DynamicResourceKey]` (`DynamicResourceKey = "VPet.TravelPet.Api"`). Choose the example that matches your MOD's plugin base class:

### Standard Plugin (Windows `MainPlugin`)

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
            Title = "My Tool",
            Description = "Open my Travel Pet utility",
            // Recommended: place your icon under your MOD's image/ folder and reference it via ImageKey
            // (e.g. image/myaddon/icon.png -> "myaddon_icon")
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

### Cross-Platform Plugin (`UnifiedPlugin`)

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
            Title = "My Tool",
            Description = "Open my Travel Pet utility",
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

### Adding an App Icon (4 Options)

`PhoneAppItem` resolves icons in the order `ImageKey > IconPath > IconBytes > FallbackGlyph` (square transparent PNG such as `128×128` works best):

1. **Host `ImageSources` key (`ImageKey`, recommended)**: Place the PNG in your MOD's `image/` folder so VPet indexes and manages it automatically (and allows other resource packs to override it), then pass its key directly (for example, `image/myaddon/icon.png` → `"myaddon_icon"`):
   ```csharp
   ImageKey = "myaddon_icon"
   ```
2. **Local file path (`IconPath`)**: Absolute path to a local PNG/JPG file when the icon is not inside `image/`:
   ```csharp
   IconPath = Path.Combine(modDir, "icon.png")
   ```
3. **Embedded resource bytes (`IconBytes`)**: Read `byte[]` from an `EmbeddedResource` inside your DLL (ideal for single-DLL distribution):
   ```csharp
   using var s = typeof(MyTravelAddon).Assembly.GetManifestResourceStream("MyTravelAddon.icon.png");
   using var ms = new MemoryStream();
   s?.CopyTo(ms);
   IconBytes = ms.ToArray();
   ```
4. **Glyph / RemixIcon (`FallbackGlyph` + `AccentColor`)**: No image file needed; accepts plain text or a RemixIcon code point (such as `"\uF0E6"`) rendered over a tinted rounded tile using `AccentColor`. Also used automatically if the icon above is missing or fails to load.

## Mod Balance Rules

When building Travel Pet extensions, please follow the full [Mod Balance Rules](./Mod%20Balance%20Rules.md#en):

- **Players must initiate and confirm each trip** — do not schedule departures, auto-start on return, or queue multiple trips under one confirmation.
- **Always validate with `CanStartTrip()` (or `EstimateTrip()`) before calling `StartTrip()`**, and proceed only when it returns `null`.
- **Do not bypass event costs, falsify travel progress, bypass Cottage inventory/skill requirements, or bypass Bank Zero / stock trading rules.**
- **Do not short game-linked stocks such as VPET or Steam Workshop.**
- If your plugin includes cheats, call `MW.HashCheckOff()` (or `Host.HashCheckOff()` for `UnifiedPlugin`) before they take effect; disabling verification automatically switches stock trading to local simulation mode.

## License

Licensed under the [Apache-2.0](./LICENSE) License.
