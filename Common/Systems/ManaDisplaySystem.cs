using System.Collections.Generic;
using LilysQOL.Common.Config;
using LilysQOL.Common.UI.ManaDisplay;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ModLoader;
using Terraria.UI;

namespace LilysQOL.Common.Systems;

public class ManaDisplaySystem : ModSystem
{
    internal ManaDisplay MDisplay;
    private UserInterface _userInterface;

    public override void Load()
    {
        if (Main.dedServ) return;

        MDisplay = new ManaDisplay();
        MDisplay.Activate();

        _userInterface = new UserInterface();
        _userInterface.SetState(MDisplay);
    }

    public override void ModifyInterfaceLayers(List<GameInterfaceLayer> layers)
    {
        if (Main.dedServ || _userInterface == null) return;

        if (LilysQOLConfig.Instance.ManaIndicatorToggle)
        {
            int uiTextIdx = layers.FindIndex(l => l.Name == "Vanilla: Resource Bars");
            if (uiTextIdx != -1)
            {
                layers.Insert(uiTextIdx, new LegacyGameInterfaceLayer(
                    "LynsQOL: ManaLayer",
                    delegate
                    {
                        _userInterface.Draw(Main.spriteBatch, new GameTime());
                        return true;
                    },
                    InterfaceScaleType.UI
                ));
            }
        }
    }

    public override void UpdateUI(GameTime gameTime)
    {
        if (Main.dedServ) return;

        _userInterface?.Update(gameTime);
    }
}
