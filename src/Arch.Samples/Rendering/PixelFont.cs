using Microsoft.Xna.Framework;

namespace Arch.Samples.Rendering;

/// <summary>
///     The <see cref="HudLine"/> record
///     is one line of text of the on-screen display.
/// </summary>
/// <param name="Text">The text, only the characters <see cref="PixelFont"/> knows are drawn.</param>
/// <param name="Color">The color of the text.</param>
public readonly record struct HudLine(string Text, Color Color);

/// <summary>
///     The <see cref="TextBitmap"/> class
///     is text that was drawn into an array of pixels, ready to be uploaded into a texture.
/// </summary>
/// <param name="Width">The width in pixels.</param>
/// <param name="Height">The height in pixels.</param>
/// <param name="Pixels">The pixels, row by row.</param>
public sealed record TextBitmap(int Width, int Height, Color[] Pixels);

/// <summary>
///     The <see cref="PixelFont"/> class
///     draws text with a small built-in font of 5 by 7 pixels per character, so the sample needs no content files or fonts.
/// </summary>
/// <remarks>
///     The text is drawn on the CPU into a <see cref="TextBitmap"/> that is turned into a single texture, which is cheaper than one sprite per lit pixel.
///     It is only redrawn when the text changes.
/// </remarks>
public static class PixelFont
{
    private const int GlyphWidth = 5;
    private const int GlyphHeight = 7;
    private const int Spacing = 1;
    private const int LineSpacing = 2;
    private const int Padding = 3;

    /// <summary>
    ///     The glyphs, one string of seven rows separated by slashes each. A hash is a lit pixel.
    /// </summary>
    private static readonly Dictionary<char, string> Glyphs = new()
    {
        ['A'] = ".###./#...#/#...#/#####/#...#/#...#/#...#",
        ['B'] = "####./#...#/#...#/####./#...#/#...#/####.",
        ['C'] = ".###./#...#/#..../#..../#..../#...#/.###.",
        ['D'] = "####./#...#/#...#/#...#/#...#/#...#/####.",
        ['E'] = "#####/#..../#..../####./#..../#..../#####",
        ['F'] = "#####/#..../#..../####./#..../#..../#....",
        ['G'] = ".###./#...#/#..../#.###/#...#/#...#/.####",
        ['H'] = "#...#/#...#/#...#/#####/#...#/#...#/#...#",
        ['I'] = ".###./..#../..#../..#../..#../..#../.###.",
        ['J'] = "..###/...#./...#./...#./...#./#..#./.##..",
        ['K'] = "#...#/#..#./#.#../##.../#.#../#..#./#...#",
        ['L'] = "#..../#..../#..../#..../#..../#..../#####",
        ['M'] = "#...#/##.##/#.#.#/#.#.#/#...#/#...#/#...#",
        ['N'] = "#...#/##..#/#.#.#/#..##/#...#/#...#/#...#",
        ['O'] = ".###./#...#/#...#/#...#/#...#/#...#/.###.",
        ['P'] = "####./#...#/#...#/####./#..../#..../#....",
        ['Q'] = ".###./#...#/#...#/#...#/#.#.#/#..#./.##.#",
        ['R'] = "####./#...#/#...#/####./#.#../#..#./#...#",
        ['S'] = ".####/#..../#..../.###./....#/....#/####.",
        ['T'] = "#####/..#../..#../..#../..#../..#../..#..",
        ['U'] = "#...#/#...#/#...#/#...#/#...#/#...#/.###.",
        ['V'] = "#...#/#...#/#...#/#...#/#...#/.#.#./..#..",
        ['W'] = "#...#/#...#/#...#/#.#.#/#.#.#/##.##/#...#",
        ['X'] = "#...#/#...#/.#.#./..#../.#.#./#...#/#...#",
        ['Y'] = "#...#/#...#/.#.#./..#../..#../..#../..#..",
        ['Z'] = "#####/....#/...#./..#../.#.../#..../#####",
        ['0'] = ".###./#...#/#..##/#.#.#/##..#/#...#/.###.",
        ['1'] = "..#../.##../..#../..#../..#../..#../.###.",
        ['2'] = ".###./#...#/....#/...#./..#../.#.../#####",
        ['3'] = "####./....#/....#/.###./....#/....#/####.",
        ['4'] = "...#./..##./.#.#./#..#./#####/...#./...#.",
        ['5'] = "#####/#..../####./....#/....#/#...#/.###.",
        ['6'] = ".###./#..../#..../####./#...#/#...#/.###.",
        ['7'] = "#####/....#/...#./..#../.#.../.#.../.#...",
        ['8'] = ".###./#...#/#...#/.###./#...#/#...#/.###.",
        ['9'] = ".###./#...#/#...#/.####/....#/....#/.###.",
        ['.'] = "...../...../...../...../...../...../..#..",
        [':'] = "...../..#../...../...../...../..#../.....",
        ['-'] = "...../...../...../#####/...../...../.....",
        ['+'] = "...../..#../..#../#####/..#../..#../.....",
        ['/'] = "....#/....#/...#./..#../.#.../#..../#....",
        ['%'] = "##..#/##..#/...#./..#../.#.../#..##/#..##",
        ['('] = "...#./..#../.#.../.#.../.#.../..#../...#.",
        [')'] = ".#.../..#../...#./...#./...#./..#../.#...",
        ['?'] = ".###./#...#/....#/...#./..#../...../..#..",
        [' '] = "...../...../...../...../...../...../.....",
    };

    /// <summary>
    ///     Draws lines of text on a translucent dark background.
    /// </summary>
    /// <param name="lines">The lines.</param>
    /// <param name="scale">How many pixels a pixel of the font is.</param>
    /// <param name="background">The color of the background.</param>
    /// <returns>The <see cref="TextBitmap"/>.</returns>
    public static TextBitmap Render(IReadOnlyList<HudLine> lines, int scale, Color background)
    {
        var longest = lines.Count == 0 ? 0 : lines.Max(line => line.Text.Length);
        var width = ((longest * (GlyphWidth + Spacing)) * scale) + (2 * Padding * scale);
        var height = ((lines.Count * (GlyphHeight + LineSpacing)) * scale) + (2 * Padding * scale);

        var pixels = new Color[width * height];
        Array.Fill(pixels, background);

        for (var lineIndex = 0; lineIndex < lines.Count; lineIndex++)
        {
            var originX = Padding * scale;
            var originY = (Padding + (lineIndex * (GlyphHeight + LineSpacing))) * scale;
            DrawLine(pixels, width, lines[lineIndex], originX, originY, scale);
        }

        return new TextBitmap(width, height, pixels);
    }

    private static void DrawLine(Color[] pixels, int width, HudLine line, int originX, int originY, int scale)
    {
        for (var index = 0; index < line.Text.Length; index++)
        {
            var glyph = GetGlyph(line.Text[index]);
            var glyphX = originX + (index * (GlyphWidth + Spacing) * scale);
            DrawGlyph(pixels, width, glyph, glyphX, originY, scale, line.Color);
        }
    }

    private static void DrawGlyph(Color[] pixels, int width, string glyph, int originX, int originY, int scale, Color color)
    {
        var rows = glyph.Split('/');
        for (var row = 0; row < GlyphHeight; row++)
        {
            for (var column = 0; column < GlyphWidth; column++)
            {
                if (rows[row][column] == '#')
                {
                    FillSquare(pixels, width, originX + (column * scale), originY + (row * scale), scale, color);
                }
            }
        }
    }

    private static void FillSquare(Color[] pixels, int width, int x, int y, int size, Color color)
    {
        for (var offsetY = 0; offsetY < size; offsetY++)
        {
            for (var offsetX = 0; offsetX < size; offsetX++)
            {
                pixels[((y + offsetY) * width) + x + offsetX] = color;
            }
        }
    }

    private static string GetGlyph(char character)
    {
        return Glyphs.TryGetValue(char.ToUpperInvariant(character), out var glyph) ? glyph : Glyphs['?'];
    }
}
