using System.Drawing;
using System.Drawing.Imaging;
using System.Text;
using System.Text.RegularExpressions;

namespace PuzzleGenerator.Services
{
    /// <summary>
    /// Renders RTF text to a PNG image using System.Drawing. Handles the common
    /// RTF subset — font table, color table, bold/italic/underline/strike, font
    /// sizes, paragraph breaks, escaped and hex/unicode characters — and skips
    /// everything else (destinations like pictures and objects, headers).
    /// </summary>
    public class RtfImageRenderer
    {
        private const int Margin = 24;
        private const float DefaultFontSize = 12f;
        private const string DefaultFontName = "Segoe UI";
        private const int TabSpaces = 4;

        /// <summary>
        /// Renders <paramref name="rtf"/> to PNG bytes at least
        /// <paramref name="minimumWidth"/> pixels wide.
        /// </summary>
        public byte[] RenderPng(string rtf, int minimumWidth = 1280)
        {
            ArgumentNullException.ThrowIfNull(rtf);

            var runs = new Parser(rtf).Parse();

            var fonts = new Dictionary<(string Name, float Size, FontStyle Style), Font>();
            try
            {
                Font GetFont(Run run) => fonts.TryGetValue(
                    (run.FontName, run.FontSize, run.Style), out var font)
                        ? font
                        : fonts[(run.FontName, run.FontSize, run.Style)] = new Font(
                            GetFontFamily(run.FontName), run.FontSize, run.Style, GraphicsUnit.Point);

                int textWidth = Math.Max(minimumWidth, 200) - 2 * Margin;

                var lines = new List<List<Segment>>();
                var segments = new List<Segment>();
                float x = 0;
                using var measureBitmap = new Bitmap(1, 1);
                using var measure = Graphics.FromImage(measureBitmap);

                void EndLine()
                {
                    lines.Add(segments);
                    segments = [];
                    x = 0;
                }

                float SpaceWidth(Font font)
                {
                    float spaced = measure.MeasureString("i i", font, int.MaxValue,
                        StringFormat.GenericTypographic).Width;
                    float joined = measure.MeasureString("ii", font, int.MaxValue,
                        StringFormat.GenericTypographic).Width;
                    return Math.Max(1f, spaced - joined);
                }

                foreach (var run in runs)
                {
                    if (run.Text == "\n")
                    {
                        EndLine();
                        continue;
                    }
                    var font = GetFont(run);
                    float spaceWidth = SpaceWidth(font);
                    foreach (var token in SplitIntoWords(run.Text))
                    {
                        bool isSpace = string.IsNullOrWhiteSpace(token);
                        float width = isSpace
                            ? spaceWidth * token.Count(char.IsWhiteSpace)
                            : measure.MeasureString(token, font, int.MaxValue,
                                StringFormat.GenericTypographic).Width;
                        if (!isSpace && x + width > textWidth && x > 0)
                        {
                            EndLine();
                        }
                        if (!isSpace || x > 0)
                        {
                            segments.Add(new Segment(token, run, (int)Math.Ceiling(width)));
                            x += width;
                        }
                    }
                }
                EndLine();

                float height = Margin;
                var lineHeights = new List<float>();
                foreach (var line in lines)
                {
                    float lineHeight = line.Count == 0
                        ? GetFont(new Run()).Height
                        : line.Max(s => GetFont(s.Run).Height);
                    lineHeights.Add(lineHeight);
                    height += lineHeight;
                }
                int imageWidth = Math.Max(minimumWidth, (int)Math.Ceiling((double)(lines.Count == 0 ? 0
                    : lines.Max(l => l.Sum(s => s.Width)))) + 2 * Margin);
                int imageHeight = (int)Math.Ceiling(height) + Margin;

                using var bitmap = new Bitmap(imageWidth, imageHeight);
                using var graphics = Graphics.FromImage(bitmap);
                graphics.Clear(Color.White);
                graphics.TextRenderingHint = System.Drawing.Text.TextRenderingHint.AntiAlias;

                float y = Margin;
                for (int i = 0; i < lines.Count; i++)
                {
                    float sx = Margin;
                    foreach (var segment in lines[i])
                    {
                        using var brush = new SolidBrush(segment.Run.Fore);
                        graphics.DrawString(segment.Text, GetFont(segment.Run), brush, sx, y,
                            StringFormat.GenericTypographic);
                        sx += segment.Width;
                    }
                    y += lineHeights[i];
                }

                using var output = new MemoryStream();
                bitmap.Save(output, ImageFormat.Png);
                return output.ToArray();
            }
            finally
            {
                foreach (var font in fonts.Values)
                {
                    font.Dispose();
                }
            }
        }

        private static FontFamily GetFontFamily(string name)
        {
            try
            {
                return new FontFamily(name);
            }
            catch (ArgumentException)
            {
                return FontFamily.GenericSansSerif;
            }
        }

        private static IEnumerable<string> SplitIntoWords(string text)
        {
            int start = 0;
            bool whitespace = char.IsWhiteSpace(text[0]);
            for (int i = 1; i < text.Length; i++)
            {
                if (char.IsWhiteSpace(text[i]) != whitespace)
                {
                    yield return text[start..i];
                    start = i;
                    whitespace = !whitespace;
                }
            }
            yield return text[start..];
        }

        private sealed class Run
        {
            public string Text = string.Empty;
            public string FontName = DefaultFontName;
            public float FontSize = DefaultFontSize;
            public FontStyle Style;
            public Color Fore = Color.Black;
        }

        private sealed record Segment(string Text, Run Run, int Width);

        private sealed class Format
        {
            public bool Bold, Italic, Underline, Strike;
            public int FontIndex = -1;
            public int FontSizeHalfPoints = 24;
            public int ColorIndex;
            public Format Clone() => (Format)MemberwiseClone();
        }

        /// <summary>
        /// Minimal RTF parser producing styled <see cref="Run"/>s; '\n' runs mark
        /// paragraph breaks. Groups starting with a destination keyword
        /// (<c>\fonttbl</c>, <c>\colortbl</c>, <c>\pict</c>, …) are skipped.
        /// </summary>
        private sealed class Parser
        {
            private static readonly HashSet<string> s_destinations = new(StringComparer.Ordinal)
            {
                "fonttbl", "colortbl", "info", "stylesheet", "pict", "object", "shp",
                "generator", "datastore", "datafield", "themedata", "colorschememapping",
                "latentstyles", "xmlnstbl", "nonesttables", "listtable", "listoverridetable",
                "rsidtbl", "mmath", "mailmerge", "field", "fldinst", "fldrslt",
                "header", "footer", "headerl", "headerr", "footerl", "footerr",
                "headerf", "footerf", "aftncn", "aftnsep", "annotation", "atnid",
                "do", "xe", "tc", "shppict",
            };

            private readonly string _rtf;
            private int _pos;
            private Format _format = new();
            private bool _ignored;
            private int _unicodeSkip = 1;
            private readonly Stack<(Format Format, bool Ignored)> _stack = new();
            private readonly Dictionary<int, string> _fontTable = new();
            private readonly List<Color> _colorTable = [Color.Black];
            private readonly StringBuilder _text = new();
            private readonly List<Run> _runs = [];

            public Parser(string rtf)
            {
                _rtf = rtf;
                ExtractTables();
            }

            public List<Run> Parse()
            {
                while (_pos < _rtf.Length)
                {
                    char c = _rtf[_pos];
                    switch (c)
                    {
                        case '{':
                            _stack.Push((_format.Clone(), _ignored));
                            _pos++;
                            break;
                        case '}':
                            FlushRun();
                            if (_stack.Count > 0)
                            {
                                (_format, _ignored) = _stack.Pop();
                            }
                            _pos++;
                            break;
                        case '\\':
                            ParseControlWord();
                            break;
                        case '\r':
                        case '\n':
                            _pos++;
                            break;
                        default:
                            if (!_ignored)
                            {
                                _text.Append(c);
                            }
                            _pos++;
                            break;
                    }
                }
                FlushRun();
                return _runs;
            }

            private void ParseControlWord()
            {
                _pos++; // consume '\'
                if (_pos >= _rtf.Length)
                {
                    return;
                }
                char c = _rtf[_pos];
                if (char.IsLetter(c))
                {
                    int start = _pos;
                    while (_pos < _rtf.Length && char.IsLetter(_rtf[_pos]))
                    {
                        _pos++;
                    }
                    string name = _rtf[start.._pos];
                    int sign = 1;
                    if (_pos < _rtf.Length && _rtf[_pos] == '-')
                    {
                        sign = -1;
                        _pos++;
                    }
                    int paramStart = _pos;
                    while (_pos < _rtf.Length && char.IsDigit(_rtf[_pos]))
                    {
                        _pos++;
                    }
                    int? param = _pos > paramStart
                        ? sign * int.Parse(_rtf[paramStart.._pos])
                        : null;
                    // A single space, CR or LF after a control word is a delimiter.
                    if (_pos < _rtf.Length && _rtf[_pos] is ' ' or '\r' or '\n')
                    {
                        _pos++;
                    }
                    ApplyControlWord(name, param);
                }
                else
                {
                    ApplyControlSymbol(c);
                    _pos++;
                }
            }

            private void ApplyControlSymbol(char symbol)
            {
                switch (symbol)
                {
                    case '\'':
                        if (_pos + 2 < _rtf.Length)
                        {
                            string hex = _rtf.Substring(_pos + 1, 2);
                            if (int.TryParse(hex, System.Globalization.NumberStyles.HexNumber,
                                    null, out int value))
                            {
                                if (!_ignored)
                                {
                                    _text.Append((char)value);
                                }
                                _pos += 2;
                            }
                        }
                        break;
                    case '\\':
                    case '{':
                    case '}':
                        if (!_ignored)
                        {
                            _text.Append(symbol);
                        }
                        break;
                    case '~':
                        if (!_ignored)
                        {
                            _text.Append(' ');
                        }
                        break;
                    case '*':
                        _ignored = true;
                        break;
                    case '_':
                        if (!_ignored)
                        {
                            _text.Append('-');
                        }
                        break;
                }
            }

            private void ApplyControlWord(string name, int? param)
            {
                if (s_destinations.Contains(name))
                {
                    _ignored = true;
                    return;
                }
                switch (name)
                {
                    case "b":
                    case "i":
                    case "ul":
                    case "uldash":
                    case "ulth":
                    case "ulnone":
                    case "strike":
                    case "plain":
                    case "f":
                    case "fs":
                    case "cf":
                        FlushRun();
                        break;
                }
                switch (name)
                {
                    case "b":
                        _format.Bold = param != 0;
                        break;
                    case "i":
                        _format.Italic = param != 0;
                        break;
                    case "ul":
                    case "uldash":
                    case "ulth":
                        _format.Underline = param != 0;
                        break;
                    case "ulnone":
                        _format.Underline = false;
                        break;
                    case "strike":
                        _format.Strike = param != 0;
                        break;
                    case "plain":
                        _format = new Format();
                        break;
                    case "f":
                        if (param is int fi)
                        {
                            _format.FontIndex = fi;
                        }
                        break;
                    case "fs":
                        if (param is int fs)
                        {
                            _format.FontSizeHalfPoints = fs;
                        }
                        break;
                    case "cf":
                        if (param is int cf)
                        {
                            _format.ColorIndex = cf;
                        }
                        break;
                    case "par":
                        EmitBreak();
                        break;
                    case "line":
                    case "row":
                        EmitBreak();
                        break;
                    case "tab":
                        if (!_ignored)
                        {
                            _text.Append(' ', TabSpaces);
                        }
                        break;
                    case "uc":
                        _unicodeSkip = param ?? 1;
                        break;
                    case "u":
                        if (param is int u)
                        {
                            if (!_ignored)
                            {
                                _text.Append((char)(u < 0 ? u + 65536 : u));
                            }
                            SkipUnicodeFallback();
                        }
                        break;
                }
            }

            private void SkipUnicodeFallback()
            {
                for (int i = 0; i < _unicodeSkip && _pos < _rtf.Length; i++)
                {
                    if (_rtf[_pos] == '\\' && _pos + 1 < _rtf.Length && _rtf[_pos + 1] == '\'')
                    {
                        _pos += 4; // \'xx fallback character
                    }
                    else if (_rtf[_pos] != '{' && _rtf[_pos] != '}')
                    {
                        _pos++;
                    }
                }
            }

            private void EmitBreak()
            {
                FlushRun();
                if (!_ignored)
                {
                    _runs.Add(new Run { Text = "\n" });
                }
            }

            private void FlushRun()
            {
                if (_text.Length == 0)
                {
                    return;
                }
                if (!_ignored)
                {
                    var run = new Run { Text = _text.ToString() };
                    if (_format.Bold)
                    {
                        run.Style |= FontStyle.Bold;
                    }
                    if (_format.Italic)
                    {
                        run.Style |= FontStyle.Italic;
                    }
                    if (_format.Underline)
                    {
                        run.Style |= FontStyle.Underline;
                    }
                    if (_format.Strike)
                    {
                        run.Style |= FontStyle.Strikeout;
                    }
                    run.FontSize = _format.FontSizeHalfPoints / 2f;
                    if (_fontTable.TryGetValue(_format.FontIndex, out var fontName))
                    {
                        run.FontName = fontName;
                    }
                    if (_format.ColorIndex > 0 && _format.ColorIndex < _colorTable.Count)
                    {
                        run.Fore = _colorTable[_format.ColorIndex];
                    }
                    _runs.Add(run);
                }
                _text.Clear();
            }

            private void ExtractTables()
            {
                ExtractTable("fonttbl", body =>
                {
                    foreach (Match entry in Regex.Matches(body, @"\\f(\d+)\s*(?:\\[a-zA-Z]+-?\d*\s*)*([^;{}]*)\s*;"))
                    {
                        string name = entry.Groups[2].Value.Trim();
                        if (name.Length > 0)
                        {
                            _fontTable[int.Parse(entry.Groups[1].Value)] = name;
                        }
                    }
                });
                ExtractTable("colortbl", body =>
                {
                    foreach (Match color in Regex.Matches(body, @"\\red(\d+)\\green(\d+)\\blue(\d+)"))
                    {
                        _colorTable.Add(Color.FromArgb(
                            int.Parse(color.Groups[1].Value),
                            int.Parse(color.Groups[2].Value),
                            int.Parse(color.Groups[3].Value)));
                    }
                });
            }

            private void ExtractTable(string keyword, Action<string> parse)
            {
                int key = _rtf.IndexOf("\\" + keyword, StringComparison.Ordinal);
                if (key < 0)
                {
                    return;
                }
                int open = _rtf.LastIndexOf('{', key);
                if (open < 0)
                {
                    return;
                }
                int depth = 0;
                for (int i = open; i < _rtf.Length; i++)
                {
                    if (_rtf[i] == '{')
                    {
                        depth++;
                    }
                    else if (_rtf[i] == '}' && --depth == 0)
                    {
                        parse(_rtf[(open + 1)..i]);
                        return;
                    }
                }
            }
        }
    }
}
