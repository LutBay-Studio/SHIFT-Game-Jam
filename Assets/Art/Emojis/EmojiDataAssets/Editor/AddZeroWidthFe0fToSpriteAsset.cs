using TMPro;
using UnityEditor;
using UnityEngine;

public static class AddZeroWidthFe0fToSpriteAsset
{
    [MenuItem("Tools/Fix TMP Emoji Variation Selector (FE0F)")]
    public static void AddFe0f()
    {
        TMP_SpriteAsset spriteAsset = Selection.activeObject as TMP_SpriteAsset;
        if (spriteAsset == null)
        {
            EditorUtility.DisplayDialog("Select Sprite Asset", "Please select your TMP_SpriteAsset in the Project window first.", "OK");
            return;
        }

        Undo.RecordObject(spriteAsset, "Add FE0F Zero-Width Character");

        // 1. Add a 0x0 invisible glyph if not already present
        uint zeroGlyphIndex = (uint)spriteAsset.spriteGlyphTable.Count;
        TMP_SpriteGlyph zeroGlyph = new TMP_SpriteGlyph
        {
            index = zeroGlyphIndex,
            metrics = new UnityEngine.TextCore.GlyphMetrics(0, 0, 0, 0, 0),
            glyphRect = new UnityEngine.TextCore.GlyphRect(0, 0, 0, 0),
            scale = 0f
        };
        spriteAsset.spriteGlyphTable.Add(zeroGlyph);

        // 2. Map Unicode 0xFE0F (Variation Selector-16) to that invisible glyph
        bool exists = spriteAsset.spriteCharacterTable.Exists(c => c.unicode == 0xFE0F);
        if (!exists)
        {
            TMP_SpriteCharacter fe0fChar = new TMP_SpriteCharacter(0xFE0F, zeroGlyph)
            {
                name = "FE0F_ZeroWidth",
                scale = 0f
            };
            spriteAsset.spriteCharacterTable.Add(fe0fChar);
        }

        spriteAsset.UpdateLookupTables();
        EditorUtility.SetDirty(spriteAsset);
        AssetDatabase.SaveAssets();

        Debug.Log($"Added invisible 0xFE0F character to {spriteAsset.name}!");
    }
}
