using System;
using HarmonyLib;
using RedLoader;
using SonsSdk;

namespace SotfModsLauncherZh;

/// <summary>
/// SotF Mods Launcher 启动器界面汉化 Mod 的入口。
/// 作为标准 RedLoader Mod 加载，通过 Harmony 在运行时接管启动器的文本与字体。
/// </summary>
public class Main : SonsMod
{
    public Main()
    {
        // 手动挂接补丁，便于逐项检查挂接结果。
        HarmonyPatchAll = false;
    }

    protected override void OnInitializeMod()
    {
        Localization.Init();
        LoggerInstance.Msg($"SotF Mods 启动器汉化 已加载：{Localization.Count} 条界面文案。");

        try
        {
            var count = LauncherPatches.Apply(HarmonyInstance, m => LoggerInstance.Msg(m));
            LoggerInstance.Msg($"启动器补丁：已挂接 {count} 个补丁。");

            // 补丁就位后请求启动器重绘，把已经画出来的英文界面替换成中文。
            try
            {
                var launcher = AccessTools.TypeByName("RedLoader.Launcher.LauncherWindow");
                var redraw = launcher != null ? AccessTools.Method(launcher, "Redraw") : null;
                if (redraw != null)
                {
                    redraw.Invoke(null, null);
                    LoggerInstance.Msg("已请求启动器重绘。");
                }
            }
            catch (Exception ex)
            {
                LoggerInstance.Warning("请求启动器重绘失败：" + ex.Message);
            }
        }
        catch (Exception ex)
        {
            LoggerInstance.Warning("挂接启动器汉化补丁失败：" + ex.Message);
        }
    }
}
