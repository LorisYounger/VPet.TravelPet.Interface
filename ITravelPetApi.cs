namespace VPet.TravelPet.Interface;

/// <summary>
/// 旅行桌宠（VPet.TravelPet）开源跨插件桥接主接口。
/// 宿主插件实例直接实现本接口并注册到 <c>DynamicResources[DynamicResourceKey]</c>；
/// 无论是 Windows <c>MainPlugin</c> 还是跨平台 <c>UnifiedPlugin</c>，都可通过该键获取本接口。
/// </summary>
public interface ITravelPetApi
{
    /// <summary>在宿主 <c>DynamicResources</c> 中注册本接口时使用的键名。</summary>
    const string DynamicResourceKey = "VPet.TravelPet.Api";

    /// <summary>当前存档的旅行服务是否已就绪。</summary>
    bool IsReady { get; }

    /// <summary>当前是否启用了养成数据计算。</summary>
    bool DataEnabled { get; }

    /// <summary>小屋与技能增益子接口。</summary>
    ITravelHouseApi House { get; }

    /// <summary>零版银行与旅行股市子接口。</summary>
    ITravelBankApi Bank { get; }

    /// <summary>旅行状态、背包、剧情、商店或小屋状态发生变化时触发。</summary>
    event Action? StateChanged;

    /// <summary>运行中切换或重新加载存档导致旅行状态重建后触发。</summary>
    event Action? SaveReloaded;

    /// <summary>旅行被暂停时触发，参数为暂停原因。</summary>
    event Action<string>? Paused;

    /// <summary>赶路期间触发新路途事件时触发，参数为事件 ID。</summary>
    event Action<string>? RoadEventTriggered;

    /// <summary>旅行彻底结束回到空闲状态时触发。</summary>
    event Action? ReturnedToIdle;

    /// <summary>当前已注册到旅行手机「其他软件」文件夹的所有应用。</summary>
    IReadOnlyList<PhoneAppItem> PhoneApps { get; }

    /// <summary>
    /// 向旅行手机「其他软件」文件夹注册一个 MOD 入口（同 Id 覆盖更新）。
    /// 建议在 <c>GameLoaded()</c> 或 <c>LoadPlugin()</c> 调用，并在 <c>EndGame()</c> 调用 <see cref="UnregisterPhoneApp"/>。
    /// </summary>
    void RegisterPhoneApp(PhoneAppItem app);

    /// <summary>按 Id 移除已注册的手机入口。</summary>
    bool UnregisterPhoneApp(string id);

    /// <summary>修改已注册 <see cref="PhoneAppItem"/> 的角标、标题或可见性后通知手机刷新。</summary>
    void NotifyPhoneAppsChanged();

    /// <summary>打开旅行桌宠指定原生窗口（或展开「其他软件」文件夹）。</summary>
    void OpenWindow(TravelWindowKind window);

    /// <summary>读取星球、地区、景点与载具目录及通关进度。</summary>
    TravelCatalogSnapshot? GetCatalog();

    /// <summary>读取当前旅行实时状态、进度与旅途背包。</summary>
    TravelStatusSnapshot? GetStatus();

    /// <summary>读取出发前保存的预设背包。</summary>
    TravelPreparedBagSnapshot? GetPreparedBag();

    /// <summary>更新出发前预设背包。</summary>
    TravelActionResult SetPreparedBag(IDictionary<string, int>? tools, IDictionary<string, int>? foods);

    /// <summary>校验能否按指定目的地、载具和背包出发；返回 null 表示可以出发，否则返回原因。</summary>
    string? CanStartTrip(string destinationId, string vehicleId, IDictionary<string, int>? bag = null, IDictionary<string, int>? foods = null);

    /// <summary>出发前估算指定路线与背包的预计耗时、载重、补给续航及校验结果。</summary>
    TravelTripEstimateSnapshot? EstimateTrip(string destinationId, string vehicleId, IDictionary<string, int>? bag = null, IDictionary<string, int>? foods = null);

    /// <summary>开始一段旅行。</summary>
    TravelActionResult StartTrip(string destinationId, string vehicleId, IDictionary<string, int>? bag = null, IDictionary<string, int>? foods = null, TravelIncomePreference? incomeMode = null);

    /// <summary>暂停当前旅行。</summary>
    TravelActionResult PauseTrip(string? reason = null);

    /// <summary>恢复已暂停的旅行。</summary>
    TravelActionResult ResumeTrip();

    /// <summary>提前返程并进入结算。</summary>
    TravelActionResult ReturnEarly();

    /// <summary>旅途中从旅行背包手动喂食。</summary>
    TravelActionResult FeedFromBackpack(string foodName);

    /// <summary>旅途中主动使用加速或功能道具（如 101#汽油、加速器、任意门等）。</summary>
    TravelActionResult UseTripItem(string itemId);

    /// <summary>使用体验券（载具体验券需传入目标罕见载具 ID）。</summary>
    TravelActionResult UseTrialVoucher(string voucherItemId, string? targetVehicleId = null);

    /// <summary>读取当前待处理的路途事件、景点剧情节点或结算单。</summary>
    TravelStorySnapshot? GetStoryState();

    /// <summary>标记打开指定路途事件（开始作答计时）。</summary>
    TravelActionResult OpenRoadEvent(string eventId);

    /// <summary>提交路途事件选项。</summary>
    TravelActionResult ChooseRoadEvent(string eventId, int choiceIndex);

    /// <summary>提交景点剧情选项。</summary>
    TravelActionResult ChooseStory(string nodeId, int choiceIndex);

    /// <summary>快速跳过当前剧情。</summary>
    TravelActionResult SkipStory();

    /// <summary>使用员工证直达真结局或普通成功结局。</summary>
    TravelActionResult SkipToEnding(bool trueEnding);

    /// <summary>使用员工证直达指定的成功结局节点（可用节点见 <see cref="TravelStorySnapshot.AvailableSuccessEndings"/>）。</summary>
    TravelActionResult UseStaffBadge(string endingNodeId);

    /// <summary>确认结算单并回到空闲状态。</summary>
    TravelActionResult AcknowledgeSettlement();

    /// <summary>读取本次及历史旅行日志。</summary>
    IReadOnlyList<TravelLogSnapshot> GetTravelLogs();

    /// <summary>读取更好旅行商店可售商品列表与解锁/持有状态。</summary>
    IReadOnlyList<TravelShopItemSnapshot> GetShopItems();

    /// <summary>在更好旅行商店购买商品。</summary>
    TravelActionResult PurchaseShopItem(string itemId, int count = 1);
}
