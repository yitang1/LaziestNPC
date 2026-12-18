using System;
using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Terraria.ModLoader;

// This helper is copied from DialogueTweak's 1.4.4 CrossModHelper source.
// Only the namespace has been changed for LaziestNPC.
namespace LaziestNPC.Common.ModSupport;

public static class DialogueTweakHelper
{
    public enum ReplacementType
    {
        Happiness,
        Back,
        Shop,
        Extra
    }

    public static void ReplaceButtonIcon(ReplacementType replacementType, List<int> npcType, Func<string> texturePath,
        Func<bool> availability = null, Func<Rectangle> frame = null, Func<float> customTextOffset = null)
    {
        if (!ModLoader.TryGetMod("DialogueTweak", out var dialogue))
            return;

        availability ??= () => true;
        dialogue.Call($"Replace{replacementType}ButtonIcon", npcType, texturePath, availability, frame, customTextOffset);
    }

    public static void ReplaceButtonIcon(ReplacementType replacementType, int npcType, Func<string> texturePath,
        Func<bool> availability = null, Func<Rectangle> frame = null, Func<float> customTextOffset = null) =>
        ReplaceButtonIcon(replacementType, new List<int> { npcType }, texturePath, availability, frame, customTextOffset);

    public static void ReplaceButtonIcon(ReplacementType replacementType, List<int> npcType, string texturePath,
        Func<bool> availability = null, Func<Rectangle> frame = null, Func<float> customTextOffset = null) =>
        ReplaceButtonIcon(replacementType, npcType, () => texturePath, availability, frame, customTextOffset);

    public static void ReplaceButtonIcon(ReplacementType replacementType, int npcType, string texturePath,
        Func<bool> availability = null, Func<Rectangle> frame = null, Func<float> customTextOffset = null) =>
        ReplaceButtonIcon(replacementType, new List<int> { npcType }, () => texturePath, availability, frame, customTextOffset);

    public static void AddButton(List<int> npcType, Func<string> buttonText, Func<string> iconTexturePath,
        Action hoverCallback, Func<bool> availability = null, Func<Rectangle> frame = null,
        Func<float> customTextOffset = null)
    {
        if (!ModLoader.TryGetMod("DialogueTweak", out var dialogue))
            return;

        availability ??= () => true;
        dialogue.Call("AddButton", npcType, buttonText, iconTexturePath, hoverCallback, availability, frame, customTextOffset);
    }

    public static void AddButton(int npcType, Func<string> buttonText, Func<string> iconTexturePath,
        Action hoverCallback, Func<bool> availability = null, Func<Rectangle> frame = null,
        Func<float> customTextOffset = null) =>
        AddButton(new List<int> { npcType }, buttonText, iconTexturePath, hoverCallback, availability, frame, customTextOffset);

    public static void AddButton(List<int> npcType, Func<string> buttonText, string iconTexturePath,
        Action hoverCallback, Func<bool> availability = null, Func<Rectangle> frame = null,
        Func<float> customTextOffset = null) =>
        AddButton(npcType, buttonText, () => iconTexturePath, hoverCallback, availability, frame, customTextOffset);

    public static void AddButton(int npcType, Func<string> buttonText, string iconTexturePath,
        Action hoverCallback, Func<bool> availability = null, Func<Rectangle> frame = null,
        Func<float> customTextOffset = null) =>
        AddButton(new List<int> { npcType }, buttonText, () => iconTexturePath, hoverCallback, availability, frame, customTextOffset);

    public static void DisablePanelRework(int npcType, Func<bool> disableCondition = null)
    {
        if (!ModLoader.TryGetMod("DialogueTweak", out var dialogue))
            return;

        disableCondition ??= () => true;
        dialogue.Call("DisablePanelRework", npcType, disableCondition);
    }
}
