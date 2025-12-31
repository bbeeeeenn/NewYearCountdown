using Microsoft.Xna.Framework;
using Terraria;
using TerrariaApi.Server;
using TShockAPI;
using TShockAPI.Hooks;

namespace AppiNyuyirEbriwann.Events;

public class OnGameUpdate : Models.Event
{
    public override void Disable(TerrariaPlugin plugin)
    {
        ServerApi.Hooks.GamePostUpdate.Deregister(plugin, EventMethod);
    }

    public override void Enable(TerrariaPlugin plugin)
    {
        ServerApi.Hooks.GamePostUpdate.Register(plugin, EventMethod);
    }

    private void EventMethod(EventArgs args)
    {
        DateTime now = DateTime.UtcNow.AddHours(8);
        if (now >= Config.Settings.NewYearDate)
        {
            if (!Core.Done)
            {
                TShock.Utils.Broadcast(Config.Settings.NewYearMessage, Color.Gold);

                Main.dayTime = false;
                Main.time = 0;
                NetMessage.SendData((int)PacketTypes.TimeSet);

                foreach (TSPlayer player in TShock.Players)
                {
                    if (player != null && player.Active)
                    {
                        player.SendTexts();
                    }
                }
                Core.Done = true;
            }

            if (now < Config.Settings.NewYearDate.AddMinutes(Config.Settings.DurationInMinute))
            {
                Utilities.Celebrate();
            }
            return;
        }

        TimeSpan timeSpan = Config.Settings.NewYearDate - now;
        if (timeSpan.TotalDays >= 1)
        {
            return;
        }

        long secondsLeft = (long)timeSpan.TotalSeconds + 1;
        if (Core.SecondsLeft == secondsLeft)
        {
            return;
        }
        Core.SecondsLeft = secondsLeft;

        long hoursLeft = (long)timeSpan.TotalHours + 1;
        if (hoursLeft >= 1)
        {
            if (hoursLeft != Core.HoursLeft)
            {
                TShock.Utils.Broadcast(
                    $"[NewYear's Countdown] {hoursLeft} hour{(hoursLeft != 1 ? "s" : "")} left!",
                    Core.Colors[Random.Shared.Next(Core.Colors.Count)]
                );
                Core.HoursLeft = hoursLeft;
            }
            if (hoursLeft > 1)
            {
                return;
            }
        }

        long minutesLeft = (long)timeSpan.TotalMinutes + 1;
        if (minutesLeft >= 30)
        {
            if (minutesLeft == 30 && minutesLeft != Core.MinutesLeft)
            {
                TShock.Utils.Broadcast(
                    $"[NewYear's Countdown] 30 minutes left!",
                    Core.Colors[Random.Shared.Next(Core.Colors.Count)]
                );
                Core.MinutesLeft = minutesLeft;
            }
            return;
        }
        if (minutesLeft > 10)
        {
            return;
        }

        if (minutesLeft >= 1)
        {
            if (minutesLeft != Core.MinutesLeft)
            {
                TShock.Utils.Broadcast(
                    $"[NewYear's Countdown] {minutesLeft} minute{(minutesLeft != 1 ? "s" : "")} left!",
                    Core.Colors[Random.Shared.Next(Core.Colors.Count)]
                );
                Core.MinutesLeft = minutesLeft;
            }
            if (minutesLeft > 1)
            {
                return;
            }
        }

        foreach (TSPlayer player in TShock.Players)
        {
            if (player != null && player.Active)
            {
                NetMessage.SendData(
                    (int)PacketTypes.CreateCombatTextExtended,
                    -1,
                    -1,
                    new(secondsLeft.ToString(), Terraria.Localization.NetworkText.Mode.Literal),
                    (int)Core.Colors[Random.Shared.Next(Core.Colors.Count)].PackedValue,
                    player.X,
                    player.Y
                );
            }
        }
        if (secondsLeft <= 10)
        {
            TShock.Utils.Broadcast(
                $"{secondsLeft}",
                Core.Colors[Random.Shared.Next(Core.Colors.Count)]
            );
        }
    }
}
