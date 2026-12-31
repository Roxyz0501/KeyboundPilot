using Roxyz0501.Dalamud.CommonUi;

namespace KeyboundPilot;

internal static class PilotCommands
{
    internal const string Root = "/keyboundpilot";
    private const string Stop = "stop";

    internal static bool IsStop(string args) => args.Trim().Equals(Stop, StringComparison.OrdinalIgnoreCase);

    internal static StandardPluginCommands Create() => new(
        new PluginCommand(Root, Description("CommandHelp")),
        new PluginCommand(Root, Description("StopCommandHelp"), [Stop]));

    private static InfoText Description(string key) => new(
        Loc.Get("en", key), Loc.Get("ja", key), Loc.Get("de", key), Loc.Get("fr", key),
        Loc.Get("ko", key), Loc.Get("zh-Hans", key), Loc.Get("zh-Hant", key));
}
