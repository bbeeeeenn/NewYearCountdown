using Microsoft.Xna.Framework;
using Terraria.ID;
using TerrariaApi.Server;
using TShockAPI;

namespace AppiNyuyirEbriwann
{
    [ApiVersion(2, 1)]
    public class Core : TerrariaPlugin
    {
        public static readonly string PluginName = "Appi Nyuyir Ebriwann"; // TODO: Configure this
        public override string Name => PluginName;
        public override string Author => "TRANQUILZOIIP - github.com/bbeeeeenn";
        public override string Description => base.Description;
        public override Version Version => base.Version;

        public Core(Terraria.Main game)
            : base(game) { }

        public override void Initialize()
        {
            // Load config
            TShock.Log.ConsoleInfo(Config.Load().Text);

            // Load events
            EventManager.RegisterAll(this);

            // Load commands
            CommandManager.RegisterAll();

            // Load Rest Endpoints
            // RestManager.RegisterAll();
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                EventManager.DeregisterAll(this);
            }
            base.Dispose(disposing);
        }

        public static bool Done { get; set; } = false;
        public static long SecondsLeft { get; set; } = -1;
        public static long MinutesLeft { get; set; } = -1;
        public static long HoursLeft { get; set; } = -1;

        public static readonly List<int> FireworkTypes = new()
        {
            ProjectileID.RocketFireworkBlue,
            ProjectileID.RocketFireworkGreen,
            ProjectileID.RocketFireworkRed,
            ProjectileID.RocketFireworkYellow,
            ProjectileID.RocketFireworksBoxBlue,
            ProjectileID.RocketFireworksBoxGreen,
            ProjectileID.RocketFireworksBoxRed,
            ProjectileID.RocketFireworksBoxYellow,
        };

        public static readonly List<Color> Colors = new()
        {
            Color.Cyan,
            Color.LimeGreen,
            Color.Yellow,
            Color.Orange,
        };
    }
}
