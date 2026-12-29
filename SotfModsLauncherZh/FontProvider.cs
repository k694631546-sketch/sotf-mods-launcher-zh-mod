using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;

namespace SotfModsLauncherZh;

/// <summary>
/// 启动器内嵌的 Roboto 没有中文字形。补丁在 Font(...) 的 Postfix 里把返回字体换成
/// Windows 自带的微软雅黑（或其它可用 CJK 字体），并用同一 GDI+ 字体缓存复用它。
/// </summary>
internal static class FontProvider
{
    [DllImport("gdiplus", CharSet = CharSet.Unicode)]
    private static extern int GdipCreateFontFamilyFromName(string name, IntPtr collection, out IntPtr family);

    [DllImport("gdiplus")]
    private static extern int GdipCreateFont(IntPtr family, float size, int style, int unit, out IntPtr font);

    private static IntPtr _family;
    private static bool _tried;
    private static readonly Dictionary<(int style, int px), IntPtr> Cache = new();

    public static string FamilyName { get; private set; } = "";

    private static void EnsureFamily()
    {
        if (_tried) return;
        _tried = true;

        foreach (var name in new[]
                 {
                     "Microsoft YaHei UI", "Microsoft YaHei", "SimHei", "SimSun",
                     "Noto Sans CJK SC", "Noto Sans SC"
                 })
        {
            if (GdipCreateFontFamilyFromName(name, IntPtr.Zero, out var family) == 0 &&
                family != IntPtr.Zero)
            {
                _family = family;
                FamilyName = name;
                return;
            }
        }
    }

    /// <summary>style: 0 regular, 1 bold, 2 italic, 3 bold-italic（GDI+ FontStyle）。</summary>
    public static IntPtr GetFont(float size, int style)
    {
        EnsureFamily();
        if (_family == IntPtr.Zero) return IntPtr.Zero;

        var px = (int)Math.Round(size * 4);
        if (!Cache.TryGetValue((style, px), out var font) || font == IntPtr.Zero)
        {
            if (GdipCreateFont(_family, px / 4f, style, 2, out font) != 0)
                return IntPtr.Zero;
            Cache[(style, px)] = font;
        }
        return font;
    }
}
