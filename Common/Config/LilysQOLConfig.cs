using System.ComponentModel;
using Terraria.ModLoader;
using Terraria.ModLoader.Config;

namespace LilysQOL.Common.Config;

public class LilysQOLConfig : ModConfig
{
    public static LilysQOLConfig Instance => ModContent.GetInstance<LilysQOLConfig>();

    public override ConfigScope Mode => ConfigScope.ClientSide;

    [Header("UIElements")]
    [DefaultValue(true)]
    public bool ManaIndicatorToggle;
}
