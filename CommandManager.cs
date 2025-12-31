using AppiNyuyirEbriwann.Commands;
using AppiNyuyirEbriwann.Models;

namespace AppiNyuyirEbriwann;

public class CommandManager
{
    public static readonly List<Command> Commands = new()
    {
        // Commands
        new NewYear(),
    };

    public static void RegisterAll()
    {
        foreach (Command command in Commands)
        {
            TShockAPI.Commands.ChatCommands.Add(command);
        }
    }
}
