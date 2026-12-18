
using System;
using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using Terraria.UI;
using Terraria.GameContent;
using Terraria.UI.Chat;
using Terraria.Localization;
using ReLogic.Content;

using LaziestNPC.Content.NPCs.TownNPCs;
using LaziestNPC.Globals.Config;

namespace LaziestNPC.Common.UI
{
    public class PortraitUISystem : ModSystem
    {
        // ============================================================
        // 1. Portrait state and caching
        // ============================================================

        private string currentPortraitPath = null;
        private Texture2D currentPortraitTexture = null;

        private string currentNpcName = null;
        private Vector2 currentNameSize;

        private int lastTalkNPC = -1;
        private int lastPortraitNpcType = -1;
        private string lastPortraitModName = null;
        private int portraitAnimTimer = 0;

        // Terraria 1.4.5 vanilla portrait directory.
        private const string VanillaPortraitRoot =
            "Terraria/Images/TownNPCs/Portraits";

        // True only when DialogueTweak confirms that it registered our draw callback.
        // If the callback cannot be registered, the legacy interface layer is used.
        private bool dialogueTweakActive;

        // DialogueTweak owns the panel and draws its fallback portrait first.
        // Our callback then draws its overlay and selected portrait afterwards.
        public override void PostSetupContent()
        {
            dialogueTweakActive = false;

            if (Main.dedServ)
                return;

            if (!ModLoader.TryGetMod("DialogueTweak", out Mod dialogueTweak))
                return;

            try
            {
                object result = dialogueTweak.Call(
                    "OnPostNPCPortraitDraw",
                    new Action<SpriteBatch, Color, Rectangle, NPC>(DrawDialogueTweakPortrait)
                );

                dialogueTweakActive = result is bool registered && registered;
            }
            catch (Exception)
            {
                // Keep the legacy portrait implementation available if registration fails.
                dialogueTweakActive = false;
            }
        }

        public override void Unload()
        {
            dialogueTweakActive = false;
        }

        // ============================================================
        // 2. Interface layer
        // ============================================================

        public override void ModifyInterfaceLayers(List<GameInterfaceLayer> layers)
        {
            // Only suppress the legacy layer when DialogueTweak successfully
            // registered the callback. An installed but incompatible/failed
            // DialogueTweak must not leave portraits without a drawing path.
            if (dialogueTweakActive)
                return;

            int dialogIndex = layers.FindIndex(
                layer => layer.Name == "Vanilla: NPC / Sign Dialog"
            );

            if (dialogIndex == -1)
                return;

            layers.Insert(dialogIndex + 1,
                new LegacyGameInterfaceLayer(
                    "LaziestNPC: NPC Portrait",
                    () =>
                    {
                        DrawPortrait();
                        return true;
                    },
                    InterfaceScaleType.UI
                )
            );
        }

        // ============================================================
        // 3. Main drawing logic
        // ============================================================

        private void DrawPortrait()
        {
            Player player = Main.LocalPlayer;

            // Portrait display configuration.
            if (!LNPCConfig.Instance.ShowPortrait)
            {
                ClearPortraitCache();
                return;
            }

            // No active NPC dialogue.
            if (Main.npcChatText == "" || player.talkNPC < 0)
            {
                ClearPortraitCache();
                return;
            }

            NPC npc = Main.npc[player.talkNPC];

            // Select and load a portrait only when dialogue begins
            // with a different NPC.
            string currentModName = npc.ModNPC?.Name;
            if (player.talkNPC != lastTalkNPC ||
                npc.type != lastPortraitNpcType ||
                currentModName != lastPortraitModName)
            {
                currentPortraitPath = PickPortraitPath(npc);

                currentPortraitTexture =
                    LoadPortraitTexture(currentPortraitPath);

                // Cache NPC name.
                if (npc.ModNPC != null)
                {
                    currentNpcName = Language.GetTextValue(
                        $"Mods.LaziestNPC.NPCs.{npc.ModNPC.Name}.PortraitName"
                    );
                }
                else
                {
                    currentNpcName = npc.HasGivenName
                        ? npc.TypeName + " " + npc.GivenName
                        : npc.TypeName;
                }

                currentNameSize = ChatManager.GetStringSize(
                    FontAssets.MouseText.Value,
                    currentNpcName,
                    Vector2.One
                );

                portraitAnimTimer = 0;
                lastPortraitNpcType = npc.type;
                lastPortraitModName = currentModName;
            }

            lastTalkNPC = player.talkNPC;

            // No matching portrait.
            if (currentPortraitTexture == null)
                return;

            // --------------------------------------------------------
            // Dialogue positioning
            // --------------------------------------------------------

            float dialogLeft = 180 + (Main.screenWidth - 800) / 2f;
            float dialogTop = 130;

            float size = 112f;
            float gap = 8f;

            float offsetX = -28f;
            float offsetY = -25f;

            // --------------------------------------------------------
            // Portrait bounce animation
            // --------------------------------------------------------

            portraitAnimTimer++;

            float bounceOffset = 0f;

            if (portraitAnimTimer < 20)
            {
                float t = portraitAnimTimer / 20f;
                bounceOffset = -10f * MathF.Sin(t * MathF.PI);
            }
            else if (portraitAnimTimer < 40)
            {
                float t = (portraitAnimTimer - 20) / 20f;
                bounceOffset = -5f * MathF.Sin(t * MathF.PI);
            }

            float portraitX = dialogLeft - size - gap + offsetX;
            float portraitY = dialogTop + offsetY + bounceOffset;

            // --------------------------------------------------------
            // Use the Terraria 1.4.5 portrait window directly from the
            // local vanilla asset set, following Boulder Backport's loader path.
            // The asset is not bundled with LaziestNPC.
            // --------------------------------------------------------

            Texture2D bg;
            try
            {
                bg = ModContent.Request<Texture2D>(
                    "Terraria/Images/TownNPCs/Portraits/Portrait_Window",
                    AssetRequestMode.ImmediateLoad
                ).Value;
            }
            catch (Exception)
            {
                // The player may not have the Terraria 1.4.5 assets installed.
                // Do not prevent the portrait itself or dialogue UI from drawing.
                bg = null;
            }

            if (bg != null)
            {
                Main.spriteBatch.Draw(
                    bg,
                    new Rectangle((int)portraitX, (int)portraitY, (int)size, (int)size),
                    Color.White
                );
            }

            // --------------------------------------------------------
            // Portrait image
            // --------------------------------------------------------

            Texture2D portrait = currentPortraitTexture;

            float drawWidth;
            float drawHeight;
            float drawX;
            float drawY;

            if (currentPortraitPath.StartsWith("Terraria/"))
            {
                // Vanilla portraits use 200x200 textures.
                // The character occupies the central 100x100 area.
                drawWidth = size * 1.8f;
                drawHeight = size * 1.8f;

                drawX = portraitX + (size - drawWidth) / 2f;
                drawY = portraitY + (size - drawHeight) / 2f;
            }
            else
            {
                // Custom LaziestNPC portraits.
                // Preserve their original aspect ratio.
                float ratio = (float)portrait.Height / portrait.Width;

                drawWidth = size;
                drawHeight = size * ratio;

                drawX = portraitX;
                drawY = portraitY + size - drawHeight;
            }

            Main.spriteBatch.Draw(
                portrait,
                new Rectangle(
                    (int)drawX,
                    (int)drawY,
                    (int)drawWidth,
                    (int)drawHeight
                ),
                Color.White
            );

            // --------------------------------------------------------
            // NPC name
            // --------------------------------------------------------

            float nameX = portraitX + (size - currentNameSize.X) / 2f;
            float nameY = portraitY + size + 2f;

            Utils.DrawBorderString(
                Main.spriteBatch,
                currentNpcName,
                new Vector2(nameX, nameY),
                Color.White
            );
        }

        // DialogueTweak 1.4.4 calls this after drawing its NPC portrait.
        // Its Rectangle argument is the whole dialogue panel. Draw the
        // DialogueTweak overlay over its fallback portrait, then our portrait
        // over the overlay so the artwork remains unobstructed.
        private void DrawDialogueTweakPortrait(
            SpriteBatch spriteBatch,
            Color textColor,
            Rectangle panel,
            NPC npc)
        {
            if (!dialogueTweakActive || !LNPCConfig.Instance.ShowPortrait ||
                npc == null || !npc.active)
                return;

            if (npc.ModNPC == null || !ModPortraits.ContainsKey(npc.ModNPC.GetType()))
                return;

            // Keep the selected portrait stable for the duration of this dialogue.
            string currentModName = npc.ModNPC.Name;
            if (Main.LocalPlayer.talkNPC != lastTalkNPC ||
                npc.type != lastPortraitNpcType ||
                currentModName != lastPortraitModName)
            {
                currentPortraitPath = PickPortraitPath(npc);
                currentPortraitTexture = LoadPortraitTexture(currentPortraitPath);
                lastTalkNPC = Main.LocalPlayer.talkNPC;
                lastPortraitNpcType = npc.type;
                lastPortraitModName = currentModName;
            }

            // DialogueTweak's callback provides the complete panel rectangle.
            // The portrait slot is inset from the panel's top-left corner.
            const int portraitInset = 16;
            const int portraitSize = 96;
            Rectangle portraitArea = new Rectangle(
                panel.X + portraitInset,
                panel.Y + portraitInset,
                portraitSize,
                portraitSize
            );

            // This is DialogueTweak's own overlay asset, not a LaziestNPC asset.
            // It covers DialogueTweak's fallback portrait before custom art is drawn.
            Texture2D overlay;
            try
            {
                overlay = ModContent.Request<Texture2D>(
                    "DialogueTweak/Interfaces/Assets/PortraitPanel_Overlay",
                    AssetRequestMode.ImmediateLoad
                ).Value;
            }
            catch (Exception)
            {
                // Do not draw custom art without its expected panel treatment.
                return;
            }

            // DialogueTweak draws both panel layers 5 pixels beyond the
            // portrait slot on every edge. Expand symmetrically so the layers
            // stay centred while matching DialogueTweak's larger scale.
            const int panelLayerExpansion = 4;
            Rectangle overlayArea = new Rectangle(
                portraitArea.X - panelLayerExpansion,
                portraitArea.Y - panelLayerExpansion,
                portraitArea.Width + panelLayerExpansion * 2,
                portraitArea.Height + panelLayerExpansion * 2
            );
            spriteBatch.Draw(overlay, overlayArea, Color.White);

            // DialogueTweak's front layer sits above the overlay but below
            // LaziestNPC's selected portrait. Request it from DialogueTweak's
            // own asset collection so the lookup is unambiguously cross-mod.
            if (ModLoader.TryGetMod("DialogueTweak", out Mod dialogueTweak))
            {
                try
                {
                    Texture2D front = dialogueTweak.Assets.Request<Texture2D>(
                        "Interfaces/Assets/PortraitPanel_Front",
                        AssetRequestMode.ImmediateLoad
                    ).Value;

                    spriteBatch.Draw(front, overlayArea, Color.White);
                }
                catch (Exception)
                {
                    // Keep drawing the overlay and custom portrait if the front layer is unavailable.
                }
            }

            if (currentPortraitTexture == null)
                return;

            // Fit custom artwork inside the portrait area while preserving
            // its aspect ratio. The overlay remains behind the artwork.
            float scale = Math.Min(
                (float)portraitArea.Width / currentPortraitTexture.Width,
                (float)portraitArea.Height / currentPortraitTexture.Height
            );
            int drawWidth = (int)(currentPortraitTexture.Width * scale);
            int drawHeight = (int)(currentPortraitTexture.Height * scale);
            Rectangle destination = new Rectangle(
                portraitArea.X + (portraitArea.Width - drawWidth) / 2,
                portraitArea.Y + (portraitArea.Height - drawHeight) / 2,
                drawWidth,
                drawHeight
            );

            spriteBatch.Draw(currentPortraitTexture, destination, Color.White);
        }

        // ============================================================
        // 4. Cache management
        // ============================================================

        private void ClearPortraitCache()
        {
            currentPortraitPath = null;
            currentPortraitTexture = null;

            lastTalkNPC = -1;
            lastPortraitNpcType = -1;
            lastPortraitModName = null;

            currentNpcName = null;
            currentNameSize = Vector2.Zero;
        }

        // ============================================================
        // 5. Texture loading
        // ============================================================

        private static Texture2D LoadPortraitTexture(string path)
        {
            if (string.IsNullOrEmpty(path))
                return null;

            try
            {
                return ModContent.Request<Texture2D>(
                    path,
                    AssetRequestMode.ImmediateLoad
                ).Value;
            }
            catch (Exception)
            {
                // Missing vanilla assets can occur if the player
                // does not have the Terraria 1.4.5 assets installed.
                // Missing portraits should not crash dialogue UI.
                return null;
            }
        }

        // ============================================================
        // 6. Vanilla NPC portrait mappings
        // ============================================================

        private static readonly Dictionary<int, string> VanillaPortraits = new()
        {
            // --------------------------------------------------------
            // Pre-Hardmode NPCs
            // --------------------------------------------------------

            { NPCID.Guide, "Portrait_Guide" },
            { NPCID.Merchant, "Portrait_Merchant" },
            { NPCID.Nurse, "Portrait_Nurse" },
            { NPCID.Demolitionist, "Portrait_Demolitionist" },
            { NPCID.DyeTrader, "Portrait_DyeTrader" },
            { NPCID.Angler, "Portrait_Angler" },
            { NPCID.Dryad, "Portrait_Dryad" },
            { NPCID.Painter, "Portrait_Painter" },
            { NPCID.Golfer, "Portrait_Golfer" },
            { NPCID.ArmsDealer, "Portrait_ArmsDealer" },
            { NPCID.DD2Bartender, "Portrait_Tavernkeep" },
            { NPCID.Stylist, "Portrait_Stylist" },
            { NPCID.GoblinTinkerer, "Portrait_GoblinTinkerer" },
            { NPCID.WitchDoctor, "Portrait_WitchDoctor" },
            { NPCID.Clothier, "Portrait_Clothier" },
            { NPCID.Mechanic, "Portrait_Mechanic" },
            { NPCID.PartyGirl, "Portrait_PartyGirl" },

            // --------------------------------------------------------
            // Hardmode NPCs
            // --------------------------------------------------------

            { NPCID.Wizard, "Portrait_Wizard" },
            { NPCID.TaxCollector, "Portrait_TaxCollector" },
            { NPCID.Truffle, "Portrait_Truffle" },
            { NPCID.Pirate, "Portrait_Pirate" },
            { NPCID.Steampunker, "Portrait_Steampunker" },
            { NPCID.Cyborg, "Portrait_Cyborg" },
            { NPCID.SantaClaus, "Portrait_Santa" },
            { NPCID.Princess, "Portrait_Princess" },

            // --------------------------------------------------------
            // Other NPCs
            // --------------------------------------------------------

            { NPCID.TravellingMerchant, "Portrait_TravellingMerchant" },
            { NPCID.OldMan, "Portrait_OldMan" },
            { NPCID.SkeletonMerchant, "Portrait_SkeletonMerchant" },

            // --------------------------------------------------------
            // Town Slimes
            // --------------------------------------------------------

            { NPCID.TownSlimeCopper, "Portrait_SlimeSquire" },
            { NPCID.TownSlimePurple, "Portrait_SlimeClumsy" },
            { NPCID.TownSlimeBlue, "Portrait_SlimeNerdy" },
            { NPCID.TownSlimeRed, "Portrait_SlimeSurly" },
            { NPCID.TownSlimeYellow, "Portrait_SlimeMystic" },
            { NPCID.TownSlimeOld, "Portrait_SlimeElder" },
            { NPCID.TownSlimeGreen, "Portrait_SlimeCool" },
            { NPCID.TownSlimeRainbow, "Portrait_SlimeDiva" }
        };

        // ============================================================
        // 7. Town pet variation mappings
        // ============================================================

        private static readonly string[] CatPortraits =
        {
            "Portrait_Cat_Siamese",
            "Portrait_Cat_Black",
            "Portrait_Cat_Orangetabby",
            "Portrait_Cat_RussianBlue",
            "Portrait_Cat_Silver",
            "Portrait_Cat_White"
        };

        private static readonly string[] DogPortraits =
        {
            "Portrait_Dog_Labrador",
            "Portrait_Dog_PitBull",
            "Portrait_Dog_Beagle",
            "Portrait_Dog_Corgi",
            "Portrait_Dog_Dalmatian",
            "Portrait_Dog_Husky"
        };

        private static readonly string[] BunnyPortraits =
        {
            "Portrait_Bunny_White",
            "Portrait_Bunny_Angora",
            "Portrait_Bunny_Dutch",
            "Portrait_Bunny_Flemish",
            "Portrait_Bunny_Lop",
            "Portrait_Bunny_Silver"
        };

        private static string GetVariantPortrait(
            NPC npc,
            string[] portraits,
            string fallback)
        {
            int index = npc.townNpcVariationIndex;

            if (index < 0 || index >= portraits.Length)
                return $"{VanillaPortraitRoot}/{fallback}";

            return $"{VanillaPortraitRoot}/{portraits[index]}";
        }

        // ============================================================
        // 8. Vanilla portrait selection
        // ============================================================

        private string PickVanillaPortraitPath(NPC npc)
        {
            // --------------------------------------------------------
            // Zoologist
            //
            // Four possible portraits:
            // Normal
            // Shimmer
            // Werefox
            // Shimmer Werefox
            //
            // Uses the same condition priority as Boulder Backport.
            // --------------------------------------------------------

            if (npc.type == NPCID.BestiaryGirl)
            {
                bool isLycanthrope =
                    npc.ShouldBestiaryGirlBeLycantrope();

                bool isShimmered = npc.IsShimmerVariant;

                string zoologistPortraitName;

if (isLycanthrope && isShimmered)
{
    zoologistPortraitName = "Portrait_Zoologistb_shimmer";
}
else if (isLycanthrope)
{
    zoologistPortraitName = "Portrait_Zoologistb";
}
else if (isShimmered)
{
    zoologistPortraitName = "Portrait_Zoologista_shimmer";
}
else
{
    zoologistPortraitName = "Portrait_Zoologista";
}

return $"{VanillaPortraitRoot}/{zoologistPortraitName}";
            }

            // --------------------------------------------------------
            // Town Dog
            // --------------------------------------------------------

            if (npc.type == NPCID.TownDog)
            {
                return GetVariantPortrait(
                    npc,
                    DogPortraits,
                    "Portrait_Dog_Labrador"
                );
            }

            // --------------------------------------------------------
            // Town Cat
            // --------------------------------------------------------

            if (npc.type == NPCID.TownCat)
            {
                return GetVariantPortrait(
                    npc,
                    CatPortraits,
                    "Portrait_Cat_Black"
                );
            }

            // --------------------------------------------------------
            // Town Bunny
            // --------------------------------------------------------

            if (npc.type == NPCID.TownBunny)
            {
                return GetVariantPortrait(
                    npc,
                    BunnyPortraits,
                    "Portrait_Bunny_Angora"
                );
            }

            // --------------------------------------------------------
            // Standard NPCs and Town Slimes
            // --------------------------------------------------------

            if (VanillaPortraits.TryGetValue(
                npc.type,
                out string portraitName))
            {
                bool hasShimmerVariant =
                    npc.type != NPCID.TownSlimeCopper &&
                    npc.type != NPCID.TownSlimePurple &&
                    npc.type != NPCID.TownSlimeBlue &&
                    npc.type != NPCID.TownSlimeRed &&
                    npc.type != NPCID.TownSlimeYellow &&
                    npc.type != NPCID.TownSlimeOld &&
                    npc.type != NPCID.TownSlimeGreen &&
                    npc.type != NPCID.TownSlimeRainbow;

                if (hasShimmerVariant && npc.IsShimmerVariant)
                    portraitName += "_shimmer";

                return $"{VanillaPortraitRoot}/{portraitName}";
            }

            return null;
        }

        // ============================================================
        // 9. Main portrait selection
        // ============================================================

        private string PickPortraitPath(NPC npc)
        {
            // --------------------------------------------------------
            // LaziestNPC custom NPC portraits
            // --------------------------------------------------------

            if (npc.ModNPC != null)
            {
                if (ModPortraits.TryGetValue(
                    npc.ModNPC.GetType(),
                    out var info))
                {
                    int num = Main.rand.Next(info.Num);

                    return
                        $"LaziestNPC/Assets/Portraits/LNPC/{info.BaseName}_{num}";
                }

                return null;
            }

            // --------------------------------------------------------
            // Terraria vanilla NPC portraits
            // --------------------------------------------------------

            return PickVanillaPortraitPath(npc);
        }

        // ============================================================
        // 10. LaziestNPC custom portrait definitions
        // ============================================================

        private static readonly Dictionary<Type, (string BaseName, int Num)>
            ModPortraits = new()
        {
            { typeof(BossNPC), ("BossNPC", 2) },
            { typeof(PotionNPC), ("PotionNPC", 2) },
            { typeof(MaterialNPC), ("MaterialNPC", 2) },
            { typeof(BuildNPC), ("BuildNPC", 2) },
            { typeof(NatureNPC), ("NatureNPC", 3) },
            { typeof(OreNPC), ("OreNPC", 2) }
        };
    }
}
