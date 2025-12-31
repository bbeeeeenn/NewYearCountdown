using AppiNyuyirEbriwann.Events;
using AppiNyuyirEbriwann.Models;
using TerrariaApi.Server;

namespace AppiNyuyirEbriwann;

public class EventManager
{
    public static readonly List<Event> events = new()
    {
        // Events
        new OnGameUpdate(),
        new OnReload(),
        // new OnPlayerChat(), // Issue
    };

    public static void RegisterAll(TerrariaPlugin plugin)
    {
        foreach (Event _event in events)
        {
            _event.Enable(plugin);
        }
    }

    public static void DeregisterAll(TerrariaPlugin plugin)
    {
        foreach (Event _event in events)
        {
            _event.Disable(plugin);
        }
    }
}
