using System;
using Dalamud.Bindings.ImGui;
using Dalamud.Interface.Windowing;

namespace AnimSync;

public class ConfigWindow : Window, IDisposable
{
    private AnimSync.Config configuration;

    public ConfigWindow(AnimSync plugin) : base("Config Window")
    {
        Flags = ImGuiWindowFlags.AlwaysAutoResize | ImGuiWindowFlags.NoCollapse | ImGuiWindowFlags.NoScrollbar |
                ImGuiWindowFlags.NoScrollWithMouse;

        configuration = plugin.config;
    }

    public override void Draw()
    {
        var autoSync = configuration.Enabled;
        if (ImGui.Checkbox("自动同步", ref autoSync))
        {
            configuration.Enabled = autoSync;
            configuration.Save();
        }
        var distance = configuration.Distance;
        if (ImGui.DragFloat("最大同步距离", ref distance, 0.1f, 0f, 3f))
        {
            configuration.Distance = distance;
            configuration.Save();
        }
        var degree =  configuration.Degree;
        if (ImGui.DragFloat("最大相差角度", ref degree, 10f, 0f, 180f))
        {
            configuration.Degree = degree;
            configuration.Save();
        }
    }

    public void Dispose()
    {
    }
}