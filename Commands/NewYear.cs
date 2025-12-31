using TShockAPI;

namespace AppiNyuyirEbriwann.Commands;

public class NewYear : Models.Command
{
    public override bool AllowServer => base.AllowServer;
    public override string[] Aliases { get; set; } = { "newyear", "ny" };
    public override string PermissionNode { get; set; } = "newyear.admin";

    public override void Execute(CommandArgs args)
    {
        Core.Done = false;
        Core.HoursLeft = -1;
        Core.MinutesLeft = -1;
        Core.SecondsLeft = -1;
    }
}
