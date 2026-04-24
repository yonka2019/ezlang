using System.Collections.Generic;
using System.Text;

namespace EZLang;

public enum Layout { English, Hebrew, Russian }

public static class LayoutMaps
{
    // Each table lists characters produced by the physical QWERTY keys, in order:
    //   top row:    q w e r t y u i o p [ ]
    //   home row:   a s d f g h j k l ; '
    //   bottom row: z x c v b n m , . /
    // Index-aligned across layouts so position N in one table maps to position N in another.

    private const string English =
        "qwertyuiop[]" +
        "asdfghjkl;'" +
        "zxcvbnm,./";

    private const string Hebrew =
        "/'קראטוןםפ][" +
        "שדגכעיחלך,ף" +
        "זסבהנמצתץ.";

    private const string Russian =
        "йцукенгшщзхъ" +
        "фывапролджэ" +
        "ячсмитьбю.";

    private static readonly Dictionary<Layout, string> Tables = new()
    {
        [Layout.English] = English,
        [Layout.Hebrew]  = Hebrew,
        [Layout.Russian] = Russian,
    };

    public static Layout Detect(string text)
    {
        if (string.IsNullOrEmpty(text)) return Layout.English;

        int he = 0, ru = 0, en = 0;
        foreach (var ch in text)
        {
            if (ch >= '֐' && ch <= '׿') he++;
            else if (ch >= 'Ѐ' && ch <= 'ӿ') ru++;
            else if ((ch >= 'a' && ch <= 'z') || (ch >= 'A' && ch <= 'Z')) en++;
        }

        if (he == 0 && ru == 0 && en == 0) return Layout.English;
        if (he >= ru && he >= en) return Layout.Hebrew;
        if (ru >= en) return Layout.Russian;
        return Layout.English;
    }

    public static string Convert(string text, Layout from, Layout to)
    {
        if (from == to || string.IsNullOrEmpty(text)) return text;

        var src = Tables[from];
        var dst = Tables[to];
        var srcUpper = src.ToUpperInvariant();
        var dstUpper = dst.ToUpperInvariant();

        var result = new StringBuilder(text.Length);
        foreach (var ch in text)
        {
            int i = src.IndexOf(ch);
            if (i >= 0 && i < dst.Length) { result.Append(dst[i]); continue; }

            int iU = srcUpper.IndexOf(ch);
            if (iU >= 0 && iU < dstUpper.Length) { result.Append(dstUpper[iU]); continue; }

            result.Append(ch);
        }
        return result.ToString();
    }
}
