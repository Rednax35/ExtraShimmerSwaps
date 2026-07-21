using Microsoft.Xna.Framework;
using Terraria;
using Terraria.Audio;
using Terraria.GameContent.Events;
using Terraria.ID;
using Terraria.ModLoader;

namespace ExtraShimmerSwaps.Content.Items
{
    public class SandTotem : ModItem
    {
        public override void SetDefaults()
        {
            Item.width = 48;
            Item.width = 48;
            Item.maxStack = Item.CommonMaxStack;
            Item.value = Item.sellPrice(0, 1, 0);
            Item.rare = ItemRarityID.LightRed;
            Item.useAnimation = 30;
            Item.useTime = 45;
            Item.useStyle = ItemUseStyleID.HoldUp;
            Item.consumable = true;
        }

        public override bool CanUseItem(Player player)
        {
            return !Sandstorm.Happening;
        }

        public override bool? UseItem(Player player)
        {
            Main.windSpeedTarget = Main.windSpeedCurrent = 0.8f;
            Sandstorm.StartSandstorm();

            if (Main.netMode == NetmodeID.Server)
            {
                NetMessage.SendData(MessageID.WorldData);
                Main.SyncRain();
            }

            Main.NewText("A sandstorm has begun in the desert!", new Color(50, 255, 130));
            SoundEngine.PlaySound(SoundID.Item60, player.position);

            return true;
        }
    }
}
