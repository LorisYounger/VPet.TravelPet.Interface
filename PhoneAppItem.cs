namespace VPet.TravelPet.Interface;

/// <summary>
/// 注册到旅行手机「其他软件」文件夹中的第三方 MOD 应用入口。
/// 纯数据类，不依赖 WPF；图标支持本地文件路径、宿主 ImageSources 键名、内存图片字节或回退字符。
/// </summary>
public class PhoneAppItem
{
    /// <summary>应用唯一标识，建议使用 "作者.Mod名.应用名" 避免冲突。</summary>
    public string Id { get; set; } = "";

    /// <summary>显示在图标下方的简短名称（建议 2~6 字）。</summary>
    public string Title { get; set; } = "";

    /// <summary>悬停提示说明。</summary>
    public string Description { get; set; } = "";

    /// <summary>宿主 ImageSources 中的图片键名（优先推荐；优先级最高，优于 IconPath、IconBytes 与 FallbackGlyph）。</summary>
    public string? ImageKey { get; set; }

    /// <summary>本地图标文件路径（PNG/JPG 等），当 ImageKey 未设置或未找到时使用。</summary>
    public string? IconPath { get; set; }

    /// <summary>内存中的图片字节（例如嵌入资源 PNG），当 ImageKey 与 IconPath 均不可用时使用。</summary>
    public byte[]? IconBytes { get; set; }

    /// <summary>无图片时显示的图标字符（支持 RemixIcon 码点或普通字符），留空则使用默认插件图标。</summary>
    public string? FallbackGlyph { get; set; }

    /// <summary>无图片时的主题强调色（十六进制，如 "#2B62C6"）。</summary>
    public string? AccentColor { get; set; }

    /// <summary>排序权重，数值越小越靠前；相同按注册顺序。</summary>
    public int Order { get; set; } = 100;

    /// <summary>可选角标：null 不显示，空字符串 "" 显示纯红点，非空显示文字/数字徽标。</summary>
    public string? BadgeText { get; set; }

    /// <summary>是否显示；所有已注册项均为 false 时，「其他软件」文件夹自动隐藏。</summary>
    public bool IsVisible { get; set; } = true;

    /// <summary>点击图标后是否自动收起「其他软件」文件夹浮层。</summary>
    public bool CloseFolderOnClick { get; set; } = true;

    /// <summary>点击应用图标时的回调（在 UI 线程调用）。</summary>
    public Action? OnClick { get; set; }
}
