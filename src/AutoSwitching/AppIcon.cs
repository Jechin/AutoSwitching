namespace AutoSwitching;

/// <summary>
/// 从程序集资源加载窗口和托盘图标。
/// </summary>
internal static class AppIcon
{
    private static Icon? _window;
    private static Icon? _tray;

    public static Icon Window => _window ??= Load("AutoSwitching.WindowIcon.ico", SystemInformation.IconSize);

    public static Icon Tray => _tray ??= Load("AutoSwitching.TrayIcon.ico", SystemInformation.SmallIconSize);

    private static Icon Load(string resourceName, Size size)
    {
        using var stream = typeof(AppIcon).Assembly.GetManifestResourceStream(resourceName)
            ?? throw new InvalidOperationException($"找不到内嵌图标：{resourceName}");

        return new Icon(stream, size.Width, size.Height);
    }
}
