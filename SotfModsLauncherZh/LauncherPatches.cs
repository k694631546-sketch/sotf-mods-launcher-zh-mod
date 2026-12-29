using System;
using System.Collections.Generic;
using System.Reflection;
using System.Text;
using HarmonyLib;

namespace SotfModsLauncherZh;

/// <summary>
/// 对 RedLoader 内置启动器（RedLoader.Launcher.LauncherWindow）的 Harmony 补丁。
/// 不修改游戏或 RedLoader 文件，只在运行时接管文本绘制与字体。
/// </summary>
internal static class LauncherPatches
{
    private static Type _launcherType;
    private static MethodInfo _textWidth;
    private static object _robotoFace;
    private static readonly Dictionary<(string, float, float), string> WrapCache = new();
    private static Action<string> _log;
    private static int _fontErrors;

    public static int Apply(HarmonyLib.Harmony harmony, Action<string> log)
    {
        _log = log;
        _launcherType = AccessTools.TypeByName("RedLoader.Launcher.LauncherWindow");
        if (_launcherType == null)
        {
            log("未找到 RedLoader.Launcher.LauncherWindow，无法汉化启动器。");
            return 0;
        }

        var applied = 0;

        void Prefix(string name, string patchName)
        {
            var original = AccessTools.Method(_launcherType, name);
            if (original == null)
            {
                log($"启动器补丁：未找到 LauncherWindow.{name}，跳过。");
                return;
            }
            try
            {
                harmony.Patch(original, prefix: new HarmonyMethod(typeof(LauncherPatches), patchName));
                applied++;
            }
            catch (Exception ex)
            {
                log($"启动器补丁：{name} 挂接失败：{ex.Message}");
            }
        }

        Prefix("Trim", nameof(TrimPrefix));
        Prefix("TextWidth", nameof(TextPrefix));
        Prefix("Txt", nameof(TextPrefix));
        Prefix("RenderText", nameof(TextPrefix));
        Prefix("FitText", nameof(TextPrefix));
        Prefix("Para", nameof(ParaPrefix));

        // Font：先执行原方法初始化 format/fonts/measureG 等静态状态，再用 Postfix 换字体。
        var fontMethod = AccessTools.Method(_launcherType, "Font");
        if (fontMethod != null)
        {
            try
            {
                harmony.Patch(fontMethod,
                    postfix: new HarmonyMethod(typeof(LauncherPatches), nameof(FontPostfix)));
                applied++;
            }
            catch (Exception ex)
            {
                log($"启动器补丁：Font 挂接失败：{ex.Message}");
            }
        }
        else
        {
            log("启动器补丁：未找到 LauncherWindow.Font，跳过。");
        }

        _textWidth = AccessTools.Method(_launcherType, "TextWidth");
        var parameters = _textWidth?.GetParameters();
        if (parameters != null && parameters.Length > 2)
            _robotoFace = Enum.ToObject(parameters[2].ParameterType, 2); // Face.Roboto

        return applied;
    }

    // ---- 文本入口：在原方法用这些字符串做测量/缓存/截断之前先翻译 ----------------

    private static void TrimPrefix(ref string s)
    {
        s = Localization.Tr(s);
    }

    private static void TextPrefix(ref string text)
    {
        text = Localization.Tr(text);
    }

    private static void ParaPrefix(ref string text, float w, float size)
    {
        text = Localization.Tr(text);
        if (string.IsNullOrEmpty(text) || !Localization.HasCjk(text) || _textWidth == null || _robotoFace == null)
            return;

        // 原 Para 按空格分词换行；中文没有空格，需要先按测量宽度预折行。
        // 这里只插入换行，后续排版与裁剪仍由原方法完成。
        text = WrapCjk(text, w, size);
    }

    private static void FontPostfix(ref IntPtr __result, object[] __args)
    {
        try
        {
            if (__args == null || __args.Length < 2 || __result == IntPtr.Zero) return;
            var face = Convert.ToInt32(__args[0]);
            var size = Convert.ToSingle(__args[1]);
            var style = face switch
            {
                1 => 1, // Bold
                3 => 2, // Italic
                4 => 3, // BoldItalic
                _ => 0,
            };
            var font = FontProvider.GetFont(size, style);
            if (font != IntPtr.Zero) __result = font;
            else if (_fontErrors++ == 0) LogOnce("没有找到可用的中文字体，继续使用启动器默认字体。");
        }
        catch (Exception ex)
        {
            if (_fontErrors++ == 0) LogOnce("替换中文字体失败：" + ex.Message);
        }
    }

    private static void LogOnce(string message) => _log?.Invoke("启动器补丁：" + message);

    private static float Measure(string text, float size)
    {
        try
        {
            return (float)_textWidth.Invoke(null, new object[] { text, size, _robotoFace, 0f });
        }
        catch
        {
            return 0f;
        }
    }

    private static string WrapCjk(string text, float w, float size)
    {
        if (w <= 0 || size <= 0) return text;
        var key = (text, w, size);
        if (WrapCache.TryGetValue(key, out var cached)) return cached;

        var output = new List<string>();
        foreach (var paragraph in text.Split('\n'))
        {
            if (paragraph.Length == 0)
            {
                output.Add("");
                continue;
            }

            var line = new StringBuilder();
            foreach (var c in paragraph)
            {
                if (line.Length == 0 && c == '\r') continue;
                line.Append(c);
                if (line.Length > 1 && Measure(line.ToString(), size) > w)
                {
                    line.Length--;
                    var full = line.ToString();
                    var trimmed = full.TrimEnd();
                    if (trimmed.Length > 0) output.Add(trimmed);
                    line.Clear();
                    line.Append(c);
                }
            }

            if (line.Length > 0) output.Add(line.ToString().TrimEnd());
        }

        var result = string.Join("\n", output);
        if (WrapCache.Count > 1000) WrapCache.Clear();
        WrapCache[key] = result;
        return result;
    }
}
