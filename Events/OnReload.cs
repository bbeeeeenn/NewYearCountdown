using AppiNyuyirEbriwann.Models;
using TerrariaApi.Server;
using TShockAPI;
using TShockAPI.Hooks;

namespace AppiNyuyirEbriwann.Events;

public class OnReload : Event
{
    public override void Disable(TerrariaPlugin plugin)
    {
        GeneralHooks.ReloadEvent -= EventMethod;
    }

    public override void Enable(TerrariaPlugin plugin)
    {
        GeneralHooks.ReloadEvent += EventMethod;
    }

    private void EventMethod(ReloadEventArgs e)
    {
        TSPlayer player = e.Player;
        ResponseMessage response = Config.Load();
        Core.Done = false;
        Core.HoursLeft = -1;
        Core.MinutesLeft = -1;
        Core.SecondsLeft = -1;
        player.SendMessage(response.Text, response.Color);
    }
}
