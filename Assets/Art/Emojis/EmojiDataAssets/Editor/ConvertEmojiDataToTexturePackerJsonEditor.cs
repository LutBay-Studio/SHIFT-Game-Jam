using System;
using System.Collections.Generic;
using System.IO;
using UnityEditor;
using UnityEngine;

public class ConvertEmojiDataToTexturePackerJsonEditor : EditorWindow
{
    private TextAsset emojiJson;
    private Texture2D spriteSheet;
    private int glyphSize = 32;
    private int padding = 2;

    [MenuItem("Window/TextMeshPro/Convert EmojiData to TexturePacker JSON")]
    public static void ShowWindow()
    {
        GetWindow<ConvertEmojiDataToTexturePackerJsonEditor>("EmojiData Converter");
    }

    private void OnGUI()
    {
        GUILayout.Label("iamcal emoji.json -> TexturePacker JSON", EditorStyles.boldLabel);
        emojiJson = (TextAsset)EditorGUILayout.ObjectField("emoji.json", emojiJson, typeof(TextAsset), false);
        spriteSheet = (Texture2D)EditorGUILayout.ObjectField("Sheet PNG (e.g. sheet_twitter_32)", spriteSheet, typeof(Texture2D), false);
        glyphSize = EditorGUILayout.IntField("Glyph Size (px)", glyphSize);
        padding = EditorGUILayout.IntField("Sheet Padding (px)", padding);

        GUI.enabled = emojiJson != null && spriteSheet != null;
        if (GUILayout.Button("Convert to TexturePacker JSON"))
        {
            Convert();
        }
        GUI.enabled = true;
    }

    private void Convert()
    {
        string wrappedJson = "{\"items\":" + emojiJson.text + "}";
        EmojiList wrapper = JsonUtility.FromJson<EmojiList>(wrappedJson);

        if (wrapper == null || wrapper.items == null)
        {
            Debug.LogError("Failed to parse emoji.json.");
            return;
        }

        List<string> frameEntries = new List<string>();
        int step = glyphSize + padding;

        foreach (var item in wrapper.items)
        {
            if (string.IsNullOrEmpty(item.unified)) continue;

            // Convert "1F600" or "1F469-200D-1F469" into TMP-compatible hex format
            string unicodeName = item.unified.ToLowerInvariant();
            int x = item.sheet_x * step + (padding / 2);
            int y = item.sheet_y * step + (padding / 2);

            string entry =
                $"    {{\n" +
                $"      \"filename\": \"{unicodeName}.png\",\n" +
                $"      \"frame\": {{\"x\":{x},\"y\":{y},\"w\":{glyphSize},\"h\":{glyphSize}}},\n" +
                $"      \"rotated\": false,\n" +
                $"      \"trimmed\": false,\n" +
                $"      \"spriteSourceSize\": {{\"x\":0,\"y\":0,\"w\":{glyphSize},\"h\":{glyphSize}}},\n" +
                $"      \"sourceSize\": {{\"w\":{glyphSize},\"h\":{glyphSize}}}\n" +
                $"    }}";
            frameEntries.Add(entry);
        }

        string outputJson =
            "{\n" +
            "  \"frames\": [\n" +
            string.Join(",\n", frameEntries) + "\n" +
            "  ],\n" +
            "  \"meta\": {\n" +
            $"    \"image\": \"{spriteSheet.name}.png\",\n" +
            $"    \"size\": {{\"w\":{spriteSheet.width},\"h\":{spriteSheet.height}}},\n" +
            "    \"scale\": \"1\"\n" +
            "  }\n" +
            "}";

        string assetPath = AssetDatabase.GetAssetPath(spriteSheet);
        string outPath = Path.ChangeExtension(assetPath, ".json");
        File.WriteAllText(outPath, outputJson);
        AssetDatabase.Refresh();

        Debug.Log($"Saved TexturePacker JSON ({frameEntries.Count} emojis) to: {outPath}");
    }

    [Serializable]
    private class EmojiList
    {
        public EmojiEntry[] items;
    }

    [Serializable]
    private class EmojiEntry
    {
        public string unified;
        public int sheet_x;
        public int sheet_y;
    }
}
