using System;
using TerrariaApi.Server;
using TShockAPI.Hooks;

namespace AppiNyuyirEbriwann.Events;

public class OnPlayerChat : Models.Event
{
    public override void Disable(TerrariaPlugin plugin)
    {
        PlayerHooks.PlayerChat -= EventMethod;
    }

    public override void Enable(TerrariaPlugin plugin)
    {
        PlayerHooks.PlayerChat += EventMethod;
    }

    private void EventMethod(PlayerChatEventArgs e)
    {
        DateTime now = DateTime.UtcNow.AddHours(8);
        string raw = e.RawText.ToLower();
        if (now < Config.Settings.NewYearDate)
        {
            return;
        }
        if (raw.Contains("happy newyear") || raw.Contains("happy new year"))
        {
            e.Player.SendFireworks(5);
        }
    }
}
