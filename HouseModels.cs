namespace VPet.TravelPet.Interface;

/// <summary>小屋布局、浏览与技能总览快照。</summary>
public class HouseSnapshot
{
    /// <summary>当前是否处于小屋浏览模式。</summary>
    public bool BrowseEnabled { get; set; }
    /// <summary>当前是否允许进入小屋浏览（旅行或待结算时为 false）。</summary>
    public bool CanShowHouse { get; set; }
    /// <summary>当前浏览的房间 ID。</summary>
    public string CurrentRoomId { get; set; } = "";
    /// <summary>当前房屋外框 ID。</summary>
    public string FrameId { get; set; } = "";
    /// <summary>是否已安装电梯。</summary>
    public bool HasElevator { get; set; }
    /// <summary>是否已安装楼梯。</summary>
    public bool HasStairs { get; set; }
    /// <summary>总技能点数。</summary>
    public int TotalSkillPoints { get; set; }
    /// <summary>已投入技能点数。</summary>
    public int SpentSkillPoints { get; set; }
    /// <summary>可用技能点数。</summary>
    public int AvailableSkillPoints { get; set; }
    /// <summary>购买下一间房的价格（已满额时为 0）。</summary>
    public int NextRoomPrice { get; set; }
    /// <summary>所有房间列表。</summary>
    public List<HouseRoomSnapshot> Rooms { get; set; } = new();
    /// <summary>20 项小屋技能列表。</summary>
    public List<HouseSkillSnapshot> Skills { get; set; } = new();
}

/// <summary>单个房间布局快照。</summary>
public class HouseRoomSnapshot
{
    /// <summary>房间 ID。</summary>
    public string Id { get; set; } = "";
    /// <summary>房间名称。</summary>
    public string Name { get; set; } = "";
    /// <summary>网格 X 坐标。</summary>
    public int X { get; set; }
    /// <summary>网格 Y 坐标。</summary>
    public int Y { get; set; }
    /// <summary>室内宽（格）。</summary>
    public int InteriorWidth { get; set; }
    /// <summary>室内高（格）。</summary>
    public int InteriorHeight { get; set; }
    /// <summary>硬装 ID。</summary>
    public string? ShellId { get; set; }
    /// <summary>背景墙纸 ID。</summary>
    public string? BackgroundWallId { get; set; }
    /// <summary>房间内已摆放的家具。</summary>
    public List<HousePlacedFurnitureSnapshot> Furniture { get; set; } = new();
}

/// <summary>房间内单件家具摆放位置快照。</summary>
public class HousePlacedFurnitureSnapshot
{
    /// <summary>实例 ID。</summary>
    public string Id { get; set; } = "";
    /// <summary>家具定义 ID。</summary>
    public string FurnitureId { get; set; } = "";
    /// <summary>所在深度层（0=壁面, 1=靠墙, 2=起居, 3=前沿）。</summary>
    public int Layer { get; set; }
    /// <summary>室内 X 格坐标。</summary>
    public int X { get; set; }
    /// <summary>室内 Y 格坐标。</summary>
    public int Y { get; set; }
    /// <summary>旋转角度（0/90/180/270）。</summary>
    public int RotateDegrees { get; set; }
    /// <summary>是否水平镜像。</summary>
    public bool IsFlip { get; set; }
}

/// <summary>单项小屋技能状态快照。</summary>
public class HouseSkillSnapshot
{
    /// <summary>技能 ID。</summary>
    public string Id { get; set; } = "";
    /// <summary>本地化名称。</summary>
    public string Name { get; set; } = "";
    /// <summary>所在层级（1~5）。</summary>
    public int Tier { get; set; }
    /// <summary>当前等级。</summary>
    public int Level { get; set; }
    /// <summary>最高等级。</summary>
    public int MaxLevel { get; set; }
    /// <summary>该层级是否已解锁。</summary>
    public bool TierUnlocked { get; set; }
    /// <summary>升到下一级所需点数（满级为 0）。</summary>
    public int NextUpgradeCost { get; set; }
    /// <summary>当前效果描述。</summary>
    public string CurrentDescription { get; set; } = "";
    /// <summary>下一级效果描述（满级为空）。</summary>
    public string NextDescription { get; set; } = "";
}
