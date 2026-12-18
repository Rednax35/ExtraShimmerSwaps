using Terraria.ID;
using Terraria.ModLoader;
using ExtraShimmerSwaps.Content.Items;

namespace ExtraShimmerSwaps.Systems;

public class ShimmerSwaps : ModSystem
{
    public override void PostSetupContent() => AddShimmerStuff();

    public void AddShimmerStuff()
    {
        int[] theShimmering = ItemID.Sets.ShimmerTransformToItem;

        // Post-Plantera Dungeon Drops
        theShimmering[ItemID.ShadowbeamStaff] = ItemID.SpectreStaff;
        theShimmering[ItemID.SpectreStaff] = ItemID.InfernoFork;
        theShimmering[ItemID.InfernoFork] = ItemID.ShadowbeamStaff;

        theShimmering[ItemID.RocketLauncher] = ItemID.SniperRifle;
        theShimmering[ItemID.SniperRifle] = ItemID.TacticalShotgun;
        theShimmering[ItemID.TacticalShotgun] = ItemID.RocketLauncher;

        theShimmering[ItemID.PaladinsHammer] = ItemID.PaladinsShield;
        theShimmering[ItemID.PaladinsShield] = ItemID.PaladinsHammer;

        theShimmering[ItemID.Tabi] = ItemID.BlackBelt;
        theShimmering[ItemID.BlackBelt] = ItemID.Tabi;

        //Travelling Merchant Stuff
        theShimmering[ItemID.LifeformAnalyzer] = ItemID.Stopwatch;
        theShimmering[ItemID.Stopwatch] = ItemID.DPSMeter;
        theShimmering[ItemID.DPSMeter] = ItemID.LifeformAnalyzer;

        theShimmering[ItemID.ClingerStaff] = ItemID.SoulDrain;
        theShimmering[ItemID.SoulDrain] = ItemID.ClingerStaff;

        theShimmering[ItemID.DartRifle] = ItemID.DartPistol;
        theShimmering[ItemID.DartPistol] = ItemID.DartRifle;

        theShimmering[ItemID.ChainGuillotines] = ItemID.FetidBaghnakhs;
        theShimmering[ItemID.FetidBaghnakhs] = ItemID.ChainGuillotines;

        theShimmering[ItemID.WormHook] = ItemID.TendonHook;
        theShimmering[ItemID.TendonHook] = ItemID.WormHook;

        theShimmering[ItemID.PutridScent] = ItemID.FleshKnuckles;
        theShimmering[ItemID.FleshKnuckles] = ItemID.PutridScent;

        theShimmering[ItemID.ClimbingClaws] = ItemID.ShoeSpikes;
        theShimmering[ItemID.ShoeSpikes] = ItemID.ClimbingClaws;

        theShimmering[ItemID.Ichor] = ItemID.CursedFlame;
        theShimmering[ItemID.CursedFlame] = ItemID.Ichor;

        theShimmering[ItemID.RainHat] = ItemID.RainCoat;
        theShimmering[ItemID.RainCoat] = ItemID.RainHat;

        theShimmering[ItemID.EskimoHood] = ItemID.EskimoCoat;
        theShimmering[ItemID.EskimoCoat] = ItemID.EskimoPants;
        theShimmering[ItemID.EskimoPants] = ItemID.EskimoHood;

        // New Event Summons
        theShimmering[ItemID.SlimeCrown] = ModContent.ItemType<SlimyTotem>();
        theShimmering[ModContent.ItemType<SlimyTotem>()] = ItemID.SlimeCrown;

        theShimmering[ItemID.AncientBattleArmorMaterial] = ModContent.ItemType<SandTotem>();
        theShimmering[ModContent.ItemType<SandTotem>()] = ItemID.AncientBattleArmorMaterial;

        theShimmering[ItemID.FrostCore] = ModContent.ItemType<RainTotem>();
        theShimmering[ModContent.ItemType<RainTotem>()] = ItemID.FrostCore;


    }
}
