using System;
using Terraria;
using Terraria.ID;
using TShockAPI;
using TShockAPI.Hooks;

namespace AppiNyuyirEbriwann;

public static class Utilities
{
    public static void Celebrate()
    {
        foreach (TSPlayer player in TShock.Players)
        {
            if (player == null || !player.Active)
                continue;
            int firework = player.GetData<int>("firework");
            if (firework <= 0)
            {
                int fireworksAmount = (int)
                    Math.Ceiling(Math.Max(1, 5 * (1f / (1 + player.GetNearPlayersCount()))));
                player.SendFireworks(fireworksAmount);
                firework = Random.Shared.Next(30, 90);
            }
            else
            {
                firework--;
            }
            player.SetData("firework", firework);
        }
    }

    public static void SendTexts(this TSPlayer player)
    {
        for (int i = 0; i < 20; i++)
        {
            TShock.Utils.GetRandomClearTileWithInRange(
                (int)player.X / 16,
                (int)((player.Y + 4) / 16),
                30,
                20,
                out int tileX,
                out int tileY
            );
            // Send Text
            player.SendData(
                PacketTypes.CreateCombatTextExtended,
                RollText(),
                (int)Core.Colors[Random.Shared.Next(Core.Colors.Count)].PackedValue,
                tileX * 16,
                tileY * 16
            );
        }
        string _ = "";
        string rolledText = RollText();
        while (string.IsNullOrWhiteSpace(rolledText))
            rolledText = RollText();
        PlayerHooks.OnPlayerChat(player, rolledText, ref _);
    }

    public static void SendFireworks(this TSPlayer player, int amount = 1)
    {
        for (int i = 0; i < amount; i++)
        {
            TShock.Utils.GetRandomClearTileWithInRange(
                (int)player.X / 16,
                (int)((player.Y + 4) / 16),
                30,
                20,
                out int tileX,
                out int tileY
            );
            player.SetBuff(BuffID.Blackout, 30, true);

            // Send Text
            NetMessage.SendData(
                (int)PacketTypes.CreateCombatTextExtended,
                -1,
                -1,
                new(RollText(), Terraria.Localization.NetworkText.Mode.Literal),
                (int)Core.Colors[Random.Shared.Next(Core.Colors.Count)].PackedValue,
                tileX * 16,
                tileY * 16
            );

            // Send fireworks
            int projIndex = Projectile.NewProjectile(
                null,
                tileX * 16,
                tileY * 16,
                0,
                -8f,
                Core.FireworkTypes[Random.Shared.Next(Core.FireworkTypes.Count)],
                0,
                0
            );
            Main.projectile[projIndex].Kill();
        }
    }

    public static string RollText()
    {
        int totalWeight = Config.Settings.FireworkTexts.Sum(t => t.Weight);
        if (totalWeight == 0)
        {
            return "";
        }

        int roll = Random.Shared.Next(totalWeight);
        foreach (Txt text in Config.Settings.FireworkTexts)
        {
            if (roll < text.Weight)
            {
                return text.Text;
            }
            roll -= text.Weight;
        }
        return "";
    }

    public static byte GetNearPlayersCount(this TSPlayer player)
    {
        byte count = 0;
        int rangeX = 30 * 16;
        int rangeY = 20 * 16;
        foreach (TSPlayer plr in TShock.Players)
        {
            if (plr == null || !plr.Active || plr.Name == player.Name)
            {
                continue;
            }
            float xDiff = Math.Abs(plr.X - player.X);
            float yDiff = Math.Abs(plr.Y - player.Y);
            if (xDiff <= rangeX && yDiff <= rangeY)
            {
                count++;
            }
        }
        return count;
    }
}
