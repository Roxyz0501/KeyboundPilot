using System.Numerics;
using System.Runtime.InteropServices;
using Dalamud.Bindings.ImGui;
using KeyboundPilot;
using Roxyz0501.Dalamud.CommonUi;

unsafe partial class Program
{
    private static string? clipboard;
    private static int writes;

    [UnmanagedCallersOnly(CallConvs = [typeof(System.Runtime.CompilerServices.CallConvCdecl)])]
    private static void CaptureCopy(void* _, byte* value)
    {
        clipboard = Marshal.PtrToStringUTF8((nint)value);
        writes++;
    }

    static void CheckCommands(StandardPluginCommands commands, List<ImFontPtr> fonts,
        Dictionary<ulong,(nint,int,int)> textures,string output)
    {
        if (PilotCommands.Root != "/keyboundpilot" || !PilotCommands.IsStop("stop") || !PilotCommands.IsStop(" STOP ") ||
            PilotCommands.IsStop("") || PilotCommands.IsStop("stop now")) throw new Exception("Command routing");
        var io = ImGui.GetIO();
        var original = io.SetClipboardTextFn;
        io.SetClipboardTextFn = (delegate* unmanaged[Cdecl]<void*,byte*,void>)&CaptureCopy;
        try
        {
            var code = "ja";
            string T(string key) => Loc.Get(code,key);
            var tabCenter = Vector2.Zero;
            var buttons = new Vector2[2];
            var referenceId = 0u;
            var drew = false;
            void Frame(bool capture = false)
            {
                ImGui.NewFrame();
                ImGui.SetNextWindowPos(new(20,20));
                ImGui.SetNextWindowSize(new(780,400));
                ImGui.PushFont(fonts[code switch {"zh-Hant"=>1,"zh-Hans"=>2,"ko"=>3,_=>0}]);
                ImGui.Begin("Keybound Pilot###CommandTest", ImGuiWindowFlags.NoSavedSettings);
                drew = false;
                if (!ImGui.BeginTabBar("Tabs")) throw new Exception("Tab bar unavailable");
                if (ImGui.BeginTabItem(T("Main")+"###Main")) ImGui.EndTabItem();
                if (ImGui.BeginTabItem(T("ScoreHistory")+"###ScoreHistory")) ImGui.EndTabItem();
                StandardPluginTabs.DrawStandardTrailingTabs(T("Settings"),"Settings",()=>{},T("Language"),()=>{},
                    T("Support"),()=>{},infoLabel:StandardPluginInfo.Title(code),drawInfo:()=>{},
                    commandsLabel:StandardPluginCommands.Title(code),drawCommands:()=>
                    {
                        drew = true;
                        if (capture) ImGui.LogToClipboard();
                        commands.Draw(code);
                        if (capture) ImGui.LogFinish();
                    });
                var ctx = ImGui.GetCurrentContext();
                var bar = ctx.CurrentTabBar;
                string[] expected = [T("Main")+"###Main",T("ScoreHistory")+"###ScoreHistory",T("Settings")+"###Settings",
                    StandardPluginCommands.Title(code)+"###PluginCommandReference",StandardPluginInfo.Title(code)+"###DependencyInfo",
                    T("Language")+"###LanguageSettings",T("Support")+"###Support"];
                if (bar.Tabs.Size != expected.Length) throw new Exception("Unexpected tab count");
                for (var i=0;i<expected.Length;i++)
                {
                    var tab=bar.Tabs[i];
                    var name=Marshal.PtrToStringUTF8((nint)bar.TabsNames.Buf.Data+tab.NameOffset);
                    if(name!=expected[i])throw new Exception($"Tab {i} expected {expected[i]}, got {name}");
                }
                var item=bar.Tabs[3];
                if (referenceId!=0 && item.ID!=referenceId)throw new Exception("Unstable command tab ID");
                referenceId=item.ID;
                tabCenter=bar.BarRect.Min+new Vector2(item.Offset+item.Width/2,8);
                if (drew)
                {
                    var table=ctx.Tables.Buf[0];
                    if (table.ColumnsCount!=4 || table.CurrentRow!=2)throw new Exception("Expected two commands and one subcommand column");
                    var height=ImGui.GetTextLineHeight();
                    var x=table.Columns.Data[3].WorkMinX+height*.8f;
                    buttons[1]=new(x,table.RowPosY1+ImGui.GetStyle().CellPadding.Y+height*.5f);
                    buttons[0]=new(x,table.RowPosY1-ImGui.GetStyle().CellPadding.Y-height*.5f);
                }
                ImGui.EndTabBar();
                ImGui.End();
                ImGui.PopFont();
                ImGui.Render();
            }
            void Click(Vector2 point)
            {
                io.AddMousePosEvent(point.X,point.Y); Frame();
                io.AddMouseButtonEvent(0,true); Frame();
                io.AddMouseButtonEvent(0,false); Frame();
                Frame();
            }
            writes=0;
            Frame();Frame();Frame();
            Click(tabCenter);
            if (!drew || writes!=0)throw new Exception("Opening the Commands tab should only display text");
            foreach (var language in Loc.Codes)
            {
                code=language;
                Click(new Vector2(300,300));
                io.AddMousePosEvent(10,10);
                Frame();Frame();Frame(true);
                if (!drew || clipboard==null || !clipboard.Contains(T("CommandHelp")) || !clipboard.Contains(T("StopCommandHelp")))
                    throw new Exception($"Command descriptions for {code} missing from ImGui log: {clipboard}");
                Render(ImGui.GetDrawData(),textures,Path.Combine(output,"commands-"+code+".bmp"));
                for (var i=0;i<2;i++)
                {
                    var expected=i==0?"/keyboundpilot":"/keyboundpilot stop";
                    writes=0;clipboard=null;
                    Click(buttons[i]);
                    if (writes!=1 || clipboard!=expected)throw new Exception($"Copy {code} {i} at {buttons[i]} gave {clipboard} ({writes} writes)");
                }
            }
            io.AddMousePosEvent(-1,-1);
            Console.WriteLine("PASS: command routing, tab order and descriptions in 7 languages, stable ID and 14 isolated clipboard clicks");
        }
        finally {io.SetClipboardTextFn=original;}
    }
}
