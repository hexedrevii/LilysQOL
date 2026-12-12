using Terraria.ID;
using Terraria.ModLoader;

namespace LilysQOL.Common.Systems;

public class ShimmerSystem : ModSystem
{
    public override void SetStaticDefaults()
    {
        ItemID.Sets.ShimmerTransformToItem[ItemID.NaturesGift] = ItemID.JungleRose;
        ItemID.Sets.ShimmerTransformToItem[ItemID.JungleRose] = ItemID.NaturesGift;
    }
}
