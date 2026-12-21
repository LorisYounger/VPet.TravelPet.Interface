namespace VPet.TravelPet.Interface;

/// <summary>小屋浏览、布局读取与技能增益接口。</summary>
public interface ITravelHouseApi
{
    /// <summary>读取当前小屋房间布局、浏览状态与 20 项技能状态。</summary>
    HouseSnapshot? GetState();

    /// <summary>开启或关闭桌宠小屋浏览。</summary>
    TravelActionResult SetBrowseEnabled(bool enabled);

    /// <summary>切换当前浏览的房间。</summary>
    TravelActionResult SelectBrowseRoom(string roomId);

    /// <summary>升级指定小屋技能。</summary>
    TravelActionResult UpgradeSkill(string skillId);

    /// <summary>花费金币重置全部小屋技能点。</summary>
    TravelActionResult ResetSkills();

    /// <summary>购买扩建下一间房。</summary>
    TravelActionResult BuyNextRoom();
}
