using System;
using System.Collections.Generic;
using System.IO;
using System.Text.Json;

namespace SotfModsLauncherZh;

/// <summary>
/// 启动器界面词典与两阶段翻译：
///   1) 整串精确匹配（区分大小写优先，其次忽略大小写）；
///   2) 仅对包含非字母字符的键做最长优先片段替换，并检查 ASCII 词边界，
///      避免 "Options" 被 "On" 之类的短键误伤。
/// </summary>
internal static class Localization
{
    private static Dictionary<string, string> _zh;
    private static Dictionary<string, string> _zhExact;
    private static Dictionary<string, string> _zhFold;
    private static string[] _zhFragKeys;
    private static bool _init;
    private static readonly Dictionary<string, string> _trCache = new();

    public static int Count => _zh?.Count ?? 0;

    public static void Init()
    {
        if (_init) return;
        _init = true;
        try
        {
            using var stream = typeof(Localization).Assembly
                .GetManifestResourceStream("SotfModsLauncherZh.zh.json");
            if (stream == null) return;
            using var reader = new StreamReader(stream);
            var dict = JsonSerializer.Deserialize<Dictionary<string, string>>(reader.ReadToEnd());
            if (dict == null || dict.Count == 0) return;

            _zh = dict;
            _zhExact = new Dictionary<string, string>(StringComparer.Ordinal);
            _zhFold = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
            var frags = new List<string>();

            foreach (var kv in dict)
            {
                _zhExact[kv.Key] = kv.Value;
                if (!IsWord(kv.Key)) frags.Add(kv.Key);
            }

            // 带大写字母的键优先于全小写变体。
            foreach (var kv in dict)
                if (HasUpper(kv.Key)) _zhFold[kv.Key] = kv.Value;
            foreach (var kv in dict)
                if (!HasUpper(kv.Key) && !_zhFold.ContainsKey(kv.Key)) _zhFold[kv.Key] = kv.Value;

            frags.Sort(static (a, b) => b.Length.CompareTo(a.Length));
            _zhFragKeys = frags.ToArray();
        }
        catch
        {
            _zh = null;
        }
    }

    private static bool IsWord(string s)
    {
        if (string.IsNullOrEmpty(s)) return false;
        foreach (var c in s)
            if (!char.IsLetter(c)) return false;
        return true;
    }

    private static bool HasUpper(string s)
    {
        foreach (var c in s)
            if (c >= 'A' && c <= 'Z') return true;
        return false;
    }

    private static bool IsAsciiLetter(char c) => (c >= 'A' && c <= 'Z') || (c >= 'a' && c <= 'z');

    private static bool AtBoundary(string s, int index, string key)
    {
        if (IsAsciiLetter(key[0]) && index > 0 && IsAsciiLetter(s[index - 1])) return false;
        var end = index + key.Length;
        if (IsAsciiLetter(key[key.Length - 1]) && end < s.Length && IsAsciiLetter(s[end])) return false;
        return true;
    }

    public static string Tr(string text)
    {
        if (string.IsNullOrEmpty(text)) return text;
        if (_trCache.TryGetValue(text, out var cached)) return cached;

        Init();
        var result = text;
        if (_zh != null)
        {
            if (_zhExact.TryGetValue(text, out var exact))
            {
                result = exact;
            }
            else if (_zhFold.TryGetValue(text, out var fold))
            {
                result = fold;
            }
            else
            {
                var hasAscii = false;
                foreach (var c in text)
                {
                    if (IsAsciiLetter(c)) { hasAscii = true; break; }
                }

                if (hasAscii)
                {
                    foreach (var k in _zhFragKeys)
                    {
                        int i = 0;
                        while (i <= result.Length - k.Length &&
                               (i = result.IndexOf(k, i, StringComparison.OrdinalIgnoreCase)) >= 0)
                        {
                            if (!AtBoundary(result, i, k)) { i++; continue; }
                            var zh = _zh[k];
                            result = result.Substring(0, i) + zh + result.Substring(i + k.Length);
                            i += zh.Length;
                        }
                    }
                }
            }
        }

        _trCache[text] = result;
        return result;
    }

    public static bool HasCjk(string text)
    {
        if (string.IsNullOrEmpty(text)) return false;
        foreach (var c in text)
            if (c >= 0x2E80 && c <= 0x9FFF) return true;
        return false;
    }
}
