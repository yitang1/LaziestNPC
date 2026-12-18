using ReLogic.Content;
using System;
using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria;
using Terraria.Audio;
using Terraria.GameContent;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;
using Terraria.UI.Chat;

using LaziestNPC.Content.NPCs.TownNPCs;
using LaziestNPC.Common.ModSupport;

namespace LaziestNPC.Common.UI
{
    /// <summary>
    /// DialogueTweak 1.4.4 integration for all LaziestNPC TownLNPC shop categories.
    /// Adds one button beside DialogueTweak's normal Shop button. Clicking it
    /// opens a dropdown; choosing a row updates TownLNPC.CurrentShopCategoryIndex.
    /// The NPC's existing Shop button and OnChatButtonClicked implementation
    /// remain responsible for opening the selected NPCShop.
    /// </summary>
    [Autoload(Side = ModSide.Client)]
    public class DialogueTweakIntegrationSystem : ModSystem
    {
        private const int DropdownRowHeight = 38;
        private const int DropdownPadding = 5;
        private const int DropdownWidth = 220;
        private const int IconSize = 28;

        private static bool dropdownOpen;
        private static int dropdownNpcWhoAmI = -1;
        private static readonly Dictionary<string, Texture2D> IconCache = new();

        public override void PostSetupContent()
        {
            if (Main.dedServ || !ModLoader.TryGetMod("DialogueTweak", out Mod dialogueTweak))
                return;

            // Resolve NPC IDs only after content setup, then register one shared button.
            List<int> supportedNpcTypes = new List<int>
            {
                ModContent.NPCType<BossNPC>(),
                ModContent.NPCType<BuildNPC>(),
                ModContent.NPCType<MaterialNPC>(),
                ModContent.NPCType<NatureNPC>(),
                ModContent.NPCType<OreNPC>(),
                ModContent.NPCType<PotionNPC>()
            };

            DialogueTweakHelper.AddButton(
                supportedNpcTypes,
                () => "Change Shop",
                GetCurrentNpcCategoryIcon,
                ToggleDropdown,
                HasCategoriesForCurrentNpc
            );

            // Draw the dropdown after the portrait panel has been drawn.
            dialogueTweak.Call(
                "OnPostPortraitDraw",
                new Action<SpriteBatch, Color, Rectangle>(DrawDropdown)
            );
        }

        public override void Unload()
        {
            dropdownOpen = false;
            dropdownNpcWhoAmI = -1;
            IconCache.Clear();
        }

        private static bool HasCategoriesForCurrentNpc()
        {
            int talkNpc = Main.LocalPlayer.talkNPC;
            if (talkNpc < 0 || talkNpc >= Main.maxNPCs)
                return false;

            NPC npc = Main.npc[talkNpc];
            return npc.active && npc.ModNPC is TownLNPC town &&
                   town.ShopCategories != null && town.ShopCategories.Count > 0;
        }

        private static string GetCurrentNpcCategoryIcon()
{
    int talkNpc = Main.LocalPlayer.talkNPC;
    if (talkNpc < 0 || talkNpc >= Main.maxNPCs)
        return string.Empty;

    NPC npc = Main.npc[talkNpc];

    if (npc.ModNPC is not TownLNPC town || town.CurrentShopCategory == null)
        return string.Empty;

    return town.CurrentShopCategory.IconPath ?? string.Empty;
}

        private static void ToggleDropdown()
        {
            // DialogueTweak invokes AddButton callbacks while hovered, not only on click.
            if (!Main.mouseLeft || !Main.mouseLeftRelease || !HasCategoriesForCurrentNpc())
                return;

            int whoAmI = Main.LocalPlayer.talkNPC;
            dropdownOpen = !(dropdownOpen && dropdownNpcWhoAmI == whoAmI);
            dropdownNpcWhoAmI = dropdownOpen ? whoAmI : -1;
            Main.mouseLeftRelease = false;
            SoundEngine.PlaySound(dropdownOpen ? SoundID.MenuTick : SoundID.MenuClose);
        }

        private static void DrawDropdown(SpriteBatch spriteBatch, Color textColor, Rectangle panel)
        {
            Player player = Main.LocalPlayer;
            if (player.talkNPC < 0 || player.talkNPC >= Main.maxNPCs || player.sign != -1)
            {
                dropdownOpen = false;
                dropdownNpcWhoAmI = -1;
                return;
            }

            NPC npc = Main.npc[player.talkNPC];
            if (!npc.active || npc.ModNPC is not TownLNPC town ||
                town.ShopCategories == null || town.ShopCategories.Count == 0)
            {
                dropdownOpen = false;
                dropdownNpcWhoAmI = -1;
                return;
            }

            if (!dropdownOpen || dropdownNpcWhoAmI != npc.whoAmI)
                return;

            IReadOnlyList<ShopCategory> categories = town.ShopCategories;
            int totalHeight = categories.Count * DropdownRowHeight + DropdownPadding * 2;

            // DialogueTweak 1.4.4 lays its buttons along the lower-right edge of
            // the panel. This anchors the dropdown below the Shop/extra-button row.
            Rectangle sideButton = GetSideButtonRectangle(panel, npc);
            Rectangle dropdown = new Rectangle(
                sideButton.Right - DropdownWidth,
                panel.Bottom + 2,
                DropdownWidth,
                totalHeight
            );

            Point mouse = Main.MouseScreen.ToPoint();

            if (dropdown.Contains(mouse) || sideButton.Contains(mouse))
                player.mouseInterface = true;

            // Clicking outside both the dropdown and its toggle button closes it.
            if (Main.mouseLeft && Main.mouseLeftRelease &&
                !dropdown.Contains(mouse) && !sideButton.Contains(mouse))
            {
                dropdownOpen = false;
                dropdownNpcWhoAmI = -1;
                SoundEngine.PlaySound(SoundID.MenuClose);
                return;
            }

            Texture2D pixel = TextureAssets.MagicPixel.Value;
            spriteBatch.Draw(pixel, dropdown, new Color(24, 31, 65, 245));
            DrawBorder(spriteBatch, dropdown, new Color(105, 128, 205));

            for (int i = 0; i < categories.Count; i++)
            {
                ShopCategory category = categories[i];
                Rectangle row = new Rectangle(
                    dropdown.X + DropdownPadding,
                    dropdown.Y + DropdownPadding + i * DropdownRowHeight,
                    dropdown.Width - DropdownPadding * 2,
                    DropdownRowHeight
                );

                bool hovered = row.Contains(mouse);
                bool selected = i == town.CurrentShopCategoryIndex;
                if (hovered || selected)
                {
                    Color rowColor = hovered
                        ? new Color(83, 104, 165, 230)
                        : new Color(55, 71, 120, 190);
                    spriteBatch.Draw(pixel, row, rowColor);
                }

                Texture2D icon = GetCategoryIcon(category.IconPath);
                if (icon != null)
                {
                    float scale = Math.Min((float)IconSize / icon.Width, (float)IconSize / icon.Height);
                    int iconWidth = (int)(icon.Width * scale);
                    int iconHeight = (int)(icon.Height * scale);
                    Rectangle iconRect = new Rectangle(
                        row.X + 5 + (IconSize - iconWidth) / 2,
                        row.Y + (row.Height - iconHeight) / 2,
                        iconWidth,
                        iconHeight
                    );
                    spriteBatch.Draw(icon, iconRect, Color.White);
                }

                string label = Language.GetTextValue(category.NameKey);
                Vector2 labelSize = ChatManager.GetStringSize(FontAssets.MouseText.Value, label, Vector2.One);
                Vector2 labelPosition = new Vector2(
                    row.X + 5 + IconSize + 9,
                    row.Y + (row.Height - labelSize.Y) / 2f
                );
                Utils.DrawBorderString(spriteBatch, label, labelPosition,
                    hovered ? new Color(255, 239, 135) : Color.White);

                if (hovered)
                {
                    player.mouseInterface = true;
                    if (Main.mouseLeft && Main.mouseLeftRelease)
                    {
                        town.CurrentShopCategoryIndex = i;
                        dropdownOpen = false;
                        dropdownNpcWhoAmI = -1;
                        Main.mouseLeftRelease = false;
                        SoundEngine.PlaySound(SoundID.MenuTick);
                        return;
                    }
                }
            }
        }

        private static Rectangle GetSideButtonRectangle(Rectangle panel, NPC npc)
        {
            // Mirror DialogueTweak 1.4.4 ButtonHandler ordering: Extra, Shop,
            // then AddButton entries. This system contributes one AddButton.
            string shopText = string.Empty;
            string extraText = string.Empty;
            npc.ModNPC?.SetChatButtons(ref shopText, ref extraText);

            bool hasShopButton = !string.IsNullOrWhiteSpace(shopText);
            bool hasExtraButton = !string.IsNullOrWhiteSpace(extraText);
            int buttonCount = 1 + (hasShopButton ? 1 : 0) + (hasExtraButton ? 1 : 0);
            const int spacing = 10;
            int buttonWidth = 375 / buttonCount - spacing;
            int buttonsBeforeThis = (hasExtraButton ? 1 : 0) + (hasShopButton ? 1 : 0);
            int x = panel.X + 122 + buttonsBeforeThis * (buttonWidth + spacing);
            int y = panel.Bottom - 44;
            return new Rectangle(x, y, buttonWidth, 44);
        }

        private static Texture2D GetCategoryIcon(string path)
        {
            if (string.IsNullOrEmpty(path))
                return null;

            if (IconCache.TryGetValue(path, out Texture2D cached))
                return cached;

            try
            {
                Texture2D texture = ModContent.Request<Texture2D>(path, AssetRequestMode.ImmediateLoad).Value;
                IconCache[path] = texture;
                return texture;
            }
            catch
            {
                IconCache[path] = null;
                return null;
            }
        }

        private static void DrawBorder(SpriteBatch spriteBatch, Rectangle rectangle, Color color)
        {
            Texture2D pixel = TextureAssets.MagicPixel.Value;
            spriteBatch.Draw(pixel, new Rectangle(rectangle.X, rectangle.Y, rectangle.Width, 1), color);
            spriteBatch.Draw(pixel, new Rectangle(rectangle.X, rectangle.Bottom - 1, rectangle.Width, 1), color);
            spriteBatch.Draw(pixel, new Rectangle(rectangle.X, rectangle.Y, 1, rectangle.Height), color);
            spriteBatch.Draw(pixel, new Rectangle(rectangle.Right - 1, rectangle.Y, 1, rectangle.Height), color);
        }
    }
}
