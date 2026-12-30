using System;
using System.IO;
using UnityEditor;
using UnityEngine;

public static class HA04AudioSetup
{
    public static ChapterAudioPresentation CreateOn(GameObject host)
    {
        if (!host || EditorApplication.isPlayingOrWillChangePlaymode) throw new InvalidOperationException("Edit Mode host required.");
        var component = host.GetComponent<ChapterAudioPresentation>() ?? Undo.AddComponent<ChapterAudioPresentation>(host);
        var data = new SerializedObject(component);
        Assign(data,"gameplay","Assets/Audio/Music/Gameplay.ogg");
        Assign(data,"maraVerse","Assets/Audio/Voices/MaraVerse.ogg"); Assign(data,"linaSong","Assets/Audio/Voices/LinaSong.ogg"); Assign(data,"linaMessage","Assets/Audio/Voices/LinaMessage.ogg");
        data.ApplyModifiedProperties(); return component;
    }
    public static ChapterCreditsOverlay CreateCreditsOn(GameObject host)
    {
        if (!host || EditorApplication.isPlayingOrWillChangePlaymode) throw new InvalidOperationException("Edit Mode host required.");
        var component = host.GetComponent<ChapterCreditsOverlay>() ?? Undo.AddComponent<ChapterCreditsOverlay>(host);
        var data = new SerializedObject(component);
        var text = AssetDatabase.LoadAssetAtPath<TextAsset>("Assets/Scripts/Presentation/Credits/HA04Credits.txt");
        if (text) data.FindProperty("credits").objectReferenceValue = text;
        var font = AssetDatabase.LoadAssetAtPath<Font>("Assets/Scripts/Presentation/Credits/Fonts/Inter-Regular.ttf");
        if (font) data.FindProperty("font").objectReferenceValue = font;
        data.ApplyModifiedProperties(); return component;
    }
    private static void Assign(SerializedObject owner,string field,string path)
    {
        var clip = AssetDatabase.LoadAssetAtPath<AudioClip>(path);
        if (clip) owner.FindProperty(field).objectReferenceValue = clip;
    }
    [MenuItem("Repaired/HA04/Configure Audio Imports")]
    public static void ConfigureImports()
    {
        foreach (var path in AssetDatabase.FindAssets("t:AudioClip",new[]{"Assets/Audio"}))
        {
            var file = AssetDatabase.GUIDToAssetPath(path); if (file.Contains("/Placeholders/")) continue;
            if (AssetImporter.GetAtPath(file) is not AudioImporter importer) continue;
            var setting = importer.defaultSampleSettings;
            setting.loadType = file.Contains("/Music/") ? AudioClipLoadType.Streaming : AudioClipLoadType.DecompressOnLoad;
            setting.compressionFormat = AudioCompressionFormat.Vorbis; setting.quality = .8f;
            importer.defaultSampleSettings = setting; importer.SaveAndReimport();
        }
    }
    // Tab-separated manifest: path, cleared (yes/no), exact required notice. No inference from pending ledger rows.
    public static void ExportCredits(string manifestPath,string outputPath)
    {
        var notices = new System.Collections.Generic.List<string>();
        foreach (var raw in File.ReadAllLines(manifestPath))
        {
            if (string.IsNullOrWhiteSpace(raw) || raw.StartsWith("#")) continue;
            var row = raw.Split(new[]{'\t'},3);
            if (row.Length != 3 || row[1] != "yes" || !File.Exists(row[0])) throw new InvalidOperationException("Uncleared or missing asset: " + raw);
            string notice = row[2];
            if (notice.StartsWith("@")) notice = File.ReadAllText(notice.Substring(1));
            if (!string.IsNullOrWhiteSpace(notice) && !notices.Contains(notice)) notices.Add(notice);
        }
        if (notices.Count == 0) throw new InvalidOperationException("No approved credit notices in manifest.");
        Directory.CreateDirectory(Path.GetDirectoryName(outputPath)); File.WriteAllText(outputPath,string.Join("\n\n",notices)); AssetDatabase.Refresh();
    }
}