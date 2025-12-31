using TerrariaApi.Server;
using TShockAPI.Hooks;

namespace AppiNyuyirEbriwann.Events;

public class OnPlayerJoin : Models.Event
{
    public override void Disable(TerrariaPlugin plugin)
    {
        PlayerHooks.PlayerPostLogin -= EventMethod;
    }

    public override void Enable(TerrariaPlugin plugin)
    {
        PlayerHooks.PlayerPostLogin += EventMethod;
    }

    private void EventMethod(PlayerPostLoginEventArgs e)
    {
        e.Player.SetData("firework", 0);
    }
}
