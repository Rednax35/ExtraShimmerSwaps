using Microsoft.Xna.Framework;
using Terraria;
using Terraria.Audio;
using Terraria.GameContent.Events;
using Terraria.ID;
using Terraria.ModLoader;


namespace ExtraShimmerSwaps.Content.Items
{
    public class RainTotem : ModItem
    {
        public override void SetDefaults()
        {
            Item.width = 48;
            Item.height = 48;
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
            if (Main.IsItRaining == false && Main.IsItStorming == false)
            {
                return true;
            }
            else
            {
                return false;
            }
        }

        public override bool? UseItem(Player player)
        {
            Main.rainTime = (86400 / 24) * 24;
            Main.raining = true;
            Main.maxRaining = Main.cloudAlpha = 0.9f;

            if (Main.netMode == NetmodeID.Server)
            {
                NetMessage.SendData(MessageID.WorldData);
                Main.SyncRain();
            }

            Main.NewText("Rain clouds gather in the distance", new Color(50, 255, 130));
            SoundEngine.PlaySound(SoundID.Item66, player.position);
            return true;
        }

    }
}
