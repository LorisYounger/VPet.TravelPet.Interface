namespace VPet.TravelPet.Interface;

/// <summary>旅行所处阶段。</summary>
public enum TravelPhase
{
    /// <summary>空闲未出行。</summary>
    Idle = 0,
    /// <summary>赶路中。</summary>
    Travelling = 1,
    /// <summary>已抵达，等待或正在阅读景点剧情。</summary>
    Story = 2,
    /// <summary>等待确认本次旅行结算。</summary>
    Settlement = 3
}

/// <summary>旅行收益偏好。</summary>
public enum TravelIncomePreference
{
    /// <summary>直播赚金钱。</summary>
    Money = 0,
    /// <summary>探索赚经验。</summary>
    Experience = 1,
    /// <summary>各半。</summary>
    Both = 2
}

/// <summary>旅行桌宠原生窗口类型。</summary>
public enum TravelWindowKind
{
    /// <summary>旅行手机。</summary>
    Phone = 0,
    /// <summary>旅行星图。</summary>
    Map = 1,
    /// <summary>更好旅行商店。</summary>
    Shop = 2,
    /// <summary>零版银行。</summary>
    Bank = 3,
    /// <summary>家园设计。</summary>
    House = 4,
    /// <summary>旅行手记/剧情窗口。</summary>
    Story = 5,
    /// <summary>旅途背包。</summary>
    Bag = 6,
    /// <summary>旅行日志。</summary>
    TravelLogs = 7,
    /// <summary>旅行手机并展开「其他软件」文件夹。</summary>
    OtherApps = 8
}

/// <summary>受控操作执行结果。</summary>
public class TravelActionResult
{
    /// <summary>操作是否成功。</summary>
    public bool Ok { get; set; }

    /// <summary>失败原因代码（成功时通常为 null）。</summary>
    public string? Code { get; set; }

    /// <summary>面向用户的提示或错误说明。</summary>
    public string Message { get; set; } = "";

    /// <summary>创建成功结果。</summary>
    public static TravelActionResult Success(string message = "") => new() { Ok = true, Message = message };

    /// <summary>创建失败结果。</summary>
    public static TravelActionResult Fail(string code, string message) => new() { Ok = false, Code = code, Message = message };
}

/// <summary>八项基础养成属性快照或变化量。</summary>
public class TravelAttributesSnapshot
{
    /// <summary>体力。</summary>
    public double Strength { get; set; }
    /// <summary>饱腹度。</summary>
    public double Food { get; set; }
    /// <summary>口渴度。</summary>
    public double Drink { get; set; }
    /// <summary>心情。</summary>
    public double Feeling { get; set; }
    /// <summary>健康。</summary>
    public double Health { get; set; }
    /// <summary>金钱。</summary>
    public double Money { get; set; }
    /// <summary>经验。</summary>
    public double Experience { get; set; }
    /// <summary>好感度。</summary>
    public double Likability { get; set; }
}

/// <summary>旅行静态目录快照（星球、地区、景点、载具）。</summary>
public class TravelCatalogSnapshot
{
    /// <summary>星球列表。</summary>
    public List<TravelPlanetSnapshot> Planets { get; set; } = new();
    /// <summary>地区列表。</summary>
    public List<TravelRegionSnapshot> Regions { get; set; } = new();
    /// <summary>景点列表。</summary>
    public List<TravelDestinationSnapshot> Destinations { get; set; } = new();
    /// <summary>载具列表。</summary>
    public List<TravelVehicleSnapshot> Vehicles { get; set; } = new();
}

/// <summary>星球静态信息。</summary>
public class TravelPlanetSnapshot
{
    /// <summary>星球 ID。</summary>
    public string Id { get; set; } = "";
    /// <summary>本地化名称。</summary>
    public string Name { get; set; } = "";
    /// <summary>简介。</summary>
    public string Description { get; set; } = "";
}

/// <summary>地区静态信息。</summary>
public class TravelRegionSnapshot
{
    /// <summary>地区 ID。</summary>
    public string Id { get; set; } = "";
    /// <summary>所属星球 ID。</summary>
    public string PlanetId { get; set; } = "";
    /// <summary>本地化名称。</summary>
    public string Name { get; set; } = "";
    /// <summary>简介。</summary>
    public string Description { get; set; } = "";
}

/// <summary>景点静态信息与解锁进度。</summary>
public class TravelDestinationSnapshot
{
    /// <summary>景点 ID。</summary>
    public string Id { get; set; } = "";
    /// <summary>所属星球 ID。</summary>
    public string PlanetId { get; set; } = "";
    /// <summary>所属地区 ID。</summary>
    public string RegionId { get; set; } = "";
    /// <summary>场景 ID。</summary>
    public string SceneId { get; set; } = "";
    /// <summary>本地化名称。</summary>
    public string Name { get; set; } = "";
    /// <summary>是否已开放。</summary>
    public bool Enabled { get; set; }
    /// <summary>未开放原因。</summary>
    public string DisabledReason { get; set; } = "";
    /// <summary>基础行程耗时（秒）。</summary>
    public double DurationSeconds { get; set; }
    /// <summary>可用载具 ID 列表。</summary>
    public List<string> VehicleIds { get; set; } = new();
    /// <summary>必需物品 ID 列表。</summary>
    public List<string> RequiredItems { get; set; } = new();
    /// <summary>是否曾访问过。</summary>
    public bool Visited { get; set; }
    /// <summary>是否已通关真结局。</summary>
    public bool ClearedTrueEnding { get; set; }
    /// <summary>是否已通关普通成功结局。</summary>
    public bool ClearedNormalEnding { get; set; }
}

/// <summary>载具信息与持有状态。</summary>
public class TravelVehicleSnapshot
{
    /// <summary>载具 ID。</summary>
    public string Id { get; set; } = "";
    /// <summary>本地化名称。</summary>
    public string Name { get; set; } = "";
    /// <summary>对应动画载具 ID。</summary>
    public string AnimationVehicleId { get; set; } = "";
    /// <summary>所需库存物品 ID（徒步为空）。</summary>
    public string RequiredItemId { get; set; } = "";
    /// <summary>是否已拥有。</summary>
    public bool Owned { get; set; }
    /// <summary>基础载重上限。</summary>
    public double Capacity { get; set; }
    /// <summary>行程时长倍率。</summary>
    public double DurationMultiplier { get; set; } = 1;
    /// <summary>续航消耗倍率。</summary>
    public double ConsumptionMultiplier { get; set; } = 1;
    /// <summary>是否机动载具。</summary>
    public bool IsMotorized { get; set; }
    /// <summary>是否燃油载具。</summary>
    public bool IsFuel { get; set; }
}

/// <summary>当前旅行运行状态快照。</summary>
public class TravelStatusSnapshot
{
    /// <summary>当前旅行阶段。</summary>
    public TravelPhase Phase { get; set; }
    /// <summary>是否已启用数据计算（关闭时为观光模式）。</summary>
    public bool DataEnabled { get; set; }
    /// <summary>当前是否处于暂停态。</summary>
    public bool IsPaused { get; set; }
    /// <summary>暂停原因。</summary>
    public string PauseReason { get; set; } = "";
    /// <summary>累计正常完成旅行次数。</summary>
    public int CompletedTrips { get; set; }
    /// <summary>已访问景点数量。</summary>
    public int VisitedDestinationCount { get; set; }
    /// <summary>已解锁藏品数量。</summary>
    public int CollectionCount { get; set; }
    /// <summary>默认推荐收益模式。</summary>
    public TravelIncomePreference DefaultIncomeMode { get; set; }
    /// <summary>当前行程 ID（空闲时为空）。</summary>
    public string TripId { get; set; } = "";
    /// <summary>当前星球名称。</summary>
    public string PlanetName { get; set; } = "";
    /// <summary>当前地区名称。</summary>
    public string RegionName { get; set; } = "";
    /// <summary>当前景点 ID。</summary>
    public string DestinationId { get; set; } = "";
    /// <summary>当前场景 ID。</summary>
    public string SceneId { get; set; } = "";
    /// <summary>当前载具 ID。</summary>
    public string VehicleId { get; set; } = "";
    /// <summary>当前载具本地化名称。</summary>
    public string VehicleName { get; set; } = "";
    /// <summary>出发时间（UTC）。</summary>
    public DateTime? DepartureUtc { get; set; }
    /// <summary>预计抵达时间（UTC）。</summary>
    public DateTime? ArrivalUtc { get; set; }
    /// <summary>剩余赶路秒数。</summary>
    public double RemainingSeconds { get; set; }
    /// <summary>赶路进度（0~1）。</summary>
    public double ProgressFraction { get; set; }
    /// <summary>当前锁定收益模式。</summary>
    public TravelIncomePreference IncomeMode { get; set; }
    /// <summary>本趟已赚金钱。</summary>
    public double EarnedMoney { get; set; }
    /// <summary>本趟已赚经验。</summary>
    public double EarnedExperience { get; set; }
    /// <summary>当前背包载重。</summary>
    public double BackpackWeight { get; set; }
    /// <summary>当前背包载重上限。</summary>
    public double BackpackCapacity { get; set; }
    /// <summary>预估食物续航（小时）。</summary>
    public double EstimatedFoodHours { get; set; }
    /// <summary>预估饮水续航（小时）。</summary>
    public double EstimatedDrinkHours { get; set; }
    /// <summary>当前待处理的路途事件 ID（无则为空）。</summary>
    public string? ActiveRoadEventId { get; set; }
    /// <summary>当前路途事件到期时间（UTC）。</summary>
    public DateTime? RoadEventExpiresUtc { get; set; }
    /// <summary>当前旅途背包道具（ID -> 数量）。</summary>
    public Dictionary<string, int> BackpackTools { get; set; } = new();
    /// <summary>当前旅途背包食物（食物 ID -> 数量）。</summary>
    public Dictionary<string, int> BackpackFoods { get; set; } = new();
}

/// <summary>出发前预设背包快照。</summary>
public class TravelPreparedBagSnapshot
{
    /// <summary>上次选中的载具 ID。</summary>
    public string LastVehicleId { get; set; } = "";
    /// <summary>预设道具（道具 ID -> 数量）。</summary>
    public Dictionary<string, int> Tools { get; set; } = new();
    /// <summary>预设食物（食物 ID -> 数量）。</summary>
    public Dictionary<string, int> Foods { get; set; } = new();
}

/// <summary>出发前路线与背包估算快照。</summary>
public class TravelTripEstimateSnapshot
{
    /// <summary>考虑载具与装备加成后的预计赶路时长（秒）。</summary>
    public double DurationSeconds { get; set; }
    /// <summary>当前背包总载重。</summary>
    public double BackpackWeight { get; set; }
    /// <summary>当前载具与装备下的背包载重上限。</summary>
    public double BackpackCapacity { get; set; }
    /// <summary>预估食物续航（小时）。</summary>
    public double EstimatedFoodHours { get; set; }
    /// <summary>预估饮水续航（小时）。</summary>
    public double EstimatedDrinkHours { get; set; }
    /// <summary>能否出发的校验结果；为 null 表示可以出发，否则为拦截原因。</summary>
    public string? CanStartReason { get; set; }
}

/// <summary>员工证可直达的成功结局选项。</summary>
public class TravelEndingOptionSnapshot
{
    /// <summary>结局节点 ID（调用 UseStaffBadge 时传入）。</summary>
    public string Id { get; set; } = "";
    /// <summary>本地化结局名称。</summary>
    public string Name { get; set; } = "";
}

/// <summary>旅行商店商品快照。</summary>
public class TravelShopItemSnapshot
{
    /// <summary>商品 ID。</summary>
    public string Id { get; set; } = "";
    /// <summary>本地化名称。</summary>
    public string Name { get; set; } = "";
    /// <summary>简介。</summary>
    public string Description { get; set; } = "";
    /// <summary>效果说明。</summary>
    public string EffectText { get; set; } = "";
    /// <summary>商品分类（载具/营具/用具/道具/家具/装修）。</summary>
    public string Category { get; set; } = "";
    /// <summary>稀有度。</summary>
    public string Rarity { get; set; } = "";
    /// <summary>当前售价。</summary>
    public double Price { get; set; }
    /// <summary>重量。</summary>
    public double Weight { get; set; }
    /// <summary>满耐久（0 表示无耐久概念）。</summary>
    public int Durability { get; set; }
    /// <summary>装备互斥组。</summary>
    public string EquipmentGroup { get; set; } = "";
    /// <summary>背包额外载重加成。</summary>
    public double CapacityBonus { get; set; }
    /// <summary>是否可在旅途中主动使用。</summary>
    public bool IsActiveTripItem { get; set; }
    /// <summary>所需完成旅行次数。</summary>
    public int UnlockTrips { get; set; }
    /// <summary>是否处于锁定不可买状态。</summary>
    public bool IsLocked { get; set; }
    /// <summary>当前玩家仓库持有数量。</summary>
    public int OwnedCount { get; set; }
}

/// <summary>路途事件、景点剧情与结算统一快照。</summary>
public class TravelStorySnapshot
{
    /// <summary>当前旅行阶段。</summary>
    public TravelPhase Phase { get; set; }
    /// <summary>当前待处理路途事件（无则为 null）。</summary>
    public TravelRoadEventSnapshot? RoadEvent { get; set; }
    /// <summary>当前景点剧情节点（无则为 null）。</summary>
    public TravelStoryNodeSnapshot? StoryNode { get; set; }
    /// <summary>当前待确认结算单（无则为 null）。</summary>
    public TravelSettlementSnapshot? Settlement { get; set; }
    /// <summary>当前是否允许跳过剧情。</summary>
    public bool CanSkipStory { get; set; }
    /// <summary>当前背包是否携带可用员工证直达结局。</summary>
    public bool HasStaffBadge { get; set; }
    /// <summary>当前可用员工证直达的成功结局列表。</summary>
    public List<TravelEndingOptionSnapshot> AvailableSuccessEndings { get; set; } = new();
}

/// <summary>路途事件快照。</summary>
public class TravelRoadEventSnapshot
{
    /// <summary>事件 ID。</summary>
    public string Id { get; set; } = "";
    /// <summary>标题。</summary>
    public string Name { get; set; } = "";
    /// <summary>正文内容。</summary>
    public string Text { get; set; } = "";
    /// <summary>超时时间（UTC）。</summary>
    public DateTime? ExpiresUtc { get; set; }
    /// <summary>可选分支列表。</summary>
    public List<TravelChoiceSnapshot> Choices { get; set; } = new();
}

/// <summary>景点剧情节点快照。</summary>
public class TravelStoryNodeSnapshot
{
    /// <summary>节点 ID。</summary>
    public string Id { get; set; } = "";
    /// <summary>说话人。</summary>
    public string Speaker { get; set; } = "";
    /// <summary>正文（可能含 Markdown 或基础颜色标签）。</summary>
    public string Text { get; set; } = "";
    /// <summary>是否快速对话模式。</summary>
    public bool QuickDialogue { get; set; }
    /// <summary>立绘照片名称。</summary>
    public string PortraitPhotoName { get; set; } = "";
    /// <summary>是否结局节点。</summary>
    public bool IsEnding { get; set; }
    /// <summary>结局是否成功。</summary>
    public bool Success { get; set; }
    /// <summary>可选分支列表。</summary>
    public List<TravelChoiceSnapshot> Choices { get; set; } = new();
}

/// <summary>路途事件或剧情选项快照。</summary>
public class TravelChoiceSnapshot
{
    /// <summary>选项索引（调用 ChooseRoadEvent / ChooseStory 时传回）。</summary>
    public int Index { get; set; }
    /// <summary>选项文本。</summary>
    public string Text { get; set; } = "";
    /// <summary>当前是否满足选择条件。</summary>
    public bool CanChoose { get; set; }
    /// <summary>是否曾在历史中选过此项。</summary>
    public bool PreviouslyChosen { get; set; }
}

/// <summary>旅行结算单快照。</summary>
public class TravelSettlementSnapshot
{
    /// <summary>结算标题。</summary>
    public string Title { get; set; } = "";
    /// <summary>结算正文。</summary>
    public string Text { get; set; } = "";
    /// <summary>是否成功结局。</summary>
    public bool Success { get; set; }
    /// <summary>是否提前返程。</summary>
    public bool Aborted { get; set; }
    /// <summary>本趟累计赚取金钱。</summary>
    public double EarnedMoney { get; set; }
    /// <summary>本趟累计赚取经验。</summary>
    public double EarnedExperience { get; set; }
    /// <summary>总属性变化。</summary>
    public TravelAttributesSnapshot TotalChanges { get; set; } = new();
    /// <summary>新解锁藏品 ID 列表。</summary>
    public List<string> NewCollections { get; set; } = new();
    /// <summary>新解锁食物 ID 列表。</summary>
    public List<string> NewFoodUnlocks { get; set; } = new();
    /// <summary>获得物品（ID -> 数量）。</summary>
    public Dictionary<string, int> GainedItems { get; set; } = new();
    /// <summary>返程退回仓库的旅途道具（ID -> 数量）。</summary>
    public Dictionary<string, int> ReturnedItems { get; set; } = new();
    /// <summary>返程退回背包的剩余食物（食物名 -> 数量）。</summary>
    public Dictionary<string, int> ReturnedFoods { get; set; } = new();
}

/// <summary>单趟旅行日志摘要。</summary>
public class TravelLogSnapshot
{
    /// <summary>行程 ID。</summary>
    public string TripId { get; set; } = "";
    /// <summary>地区名称。</summary>
    public string RegionName { get; set; } = "";
    /// <summary>载具名称。</summary>
    public string VehicleName { get; set; } = "";
    /// <summary>结局标题。</summary>
    public string ResultTitle { get; set; } = "";
    /// <summary>出发时间（UTC）。</summary>
    public DateTime DepartureUtc { get; set; }
    /// <summary>结束时间（UTC）。</summary>
    public DateTime? EndedUtc { get; set; }
    /// <summary>格式化后的日志条目。</summary>
    public List<string> Entries { get; set; } = new();
}
