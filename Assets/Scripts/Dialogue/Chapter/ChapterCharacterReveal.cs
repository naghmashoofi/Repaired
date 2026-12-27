using System.Globalization;
using UnityEngine;
using UnityEngine.UI;

// Keep the full string in Text so wrapping and centered alignment never change.
[RequireComponent(typeof(Text))]
public sealed class ChapterCharacterReveal : BaseMeshEffect
{
    [SerializeField, Range(22, 25)] private float charactersPerSecond = 24;

    private struct Step
    {
        public int Vertices;
        public double At;
        public bool Cue;
    }

    private Step[] steps;
    private int visible;
    private double elapsed;

    internal bool Complete => steps == null || visible == steps.Length;

    internal void Begin(string line)
    {
        var label = (Text)graphic;
        label.text = line;
        var settings = label.GetGenerationSettings(label.rectTransform.rect.size);
        settings.horizontalOverflow = HorizontalWrapMode.Overflow;
        settings.verticalOverflow = VerticalWrapMode.Overflow;
        var generator = label.cachedTextGeneratorForLayout;
        double rate = charactersPerSecond >= 22 && charactersPerSecond <= 25 ? charactersPerSecond : 24;
        int[] starts = StringInfo.ParseCombiningCharacters(line);
        int first = 0, last = starts.Length - 1;
        // The presenter rejects all-whitespace lines. Outer whitespace costs no time.
        while (char.IsWhiteSpace(line, starts[first])) first++;
        while (char.IsWhiteSpace(line, starts[last])) last--;

        steps = new Step[last - first + 1];
        int vertices = 0, letters = 0;
        double at = 0;
        for (int i = 0; i <= last; i++)
        {
            int start = starts[i];
            int end = i + 1 < starts.Length ? starts[i + 1] : line.Length;
            // Spaces can emit no quad, while a single text element can emit several.
            generator.Populate(line.Substring(start, end - start), settings);
            vertices += generator.verts.Count;
            if (i < first) continue;
            bool cue = char.IsLetter(line, start) && ++letters % 5 is 2 or 0;
            steps[i - first] = new Step { Vertices = vertices, At = at, Cue = cue };
            at += 1.0 / rate + Pause(line, start);
        }
        elapsed = 0;
        visible = 1;
        graphic.SetVerticesDirty();
    }

    private static double Pause(string line, int index)
    {
        switch (line[index])
        {
            case ',': return 0.10;
            case '?':
            case '!': return 0.18;
            case '…': return 0.30;
            case '.':
                // Group consecutive dots into triples from the start of the run.
                int first = index;
                while (first > 0 && line[first - 1] == '.') first--;
                int offset = (index - first) % 3;
                int third = index - offset + 2;
                if (third < line.Length && line[third - 1] == '.' && line[third] == '.')
                    return offset == 2 ? 0.30 : 0;
                return 0.18;
            default: return 0;
        }
    }

    // Consume every due step, but coalesce missed cues into one playback request.
    internal bool Tick(double seconds)
    {
        if (Complete || seconds <= 0) return false;
        elapsed += seconds;
        if (elapsed + 1e-9 < steps[visible].At) return false;
        bool cue = false;
        while (!Complete && elapsed + 1e-9 >= steps[visible].At)
            cue |= steps[visible++].Cue;
        graphic.SetVerticesDirty();
        return cue;
    }

    internal void ClearReveal()
    {
        steps = null;
        visible = 0;
        elapsed = 0;
        if (graphic) graphic.SetVerticesDirty();
    }

    public override void ModifyMesh(VertexHelper mesh)
    {
        if (!IsActive() || Complete) return;
        var vertex = new UIVertex();
        for (int i = steps[visible - 1].Vertices; i < mesh.currentVertCount; i++)
        {
            mesh.PopulateUIVertex(ref vertex, i);
            vertex.color.a = 0;
            mesh.SetUIVertex(vertex, i);
        }
    }
}
