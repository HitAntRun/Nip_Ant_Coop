using System.Collections.Generic;
using System.Text.RegularExpressions;

public static class LoreText
{
    public const string Block = "█";

    static readonly Regex Mark = new Regex(@"\[\[([ABX]):(.*?)\]\]", RegexOptions.Singleline);
    static readonly Regex Letter = new Regex(@"[^\s.,]");

    public static string Render(string body, IReadOnlyCollection<LoreFlag> flags)
        => Render(body, flags, null, null);

    public static string Render(string body, IReadOnlyCollection<LoreFlag> flags, string openHex, string blockHex)
    {
        if (string.IsNullOrEmpty(body)) return body;

        bool a = false, b = false;
        if (flags != null)
            foreach (var f in flags)
            {
                if (f == LoreFlag.CrackA) a = true;
                else if (f == LoreFlag.CrackB) b = true;
            }

        return Mark.Replace(body, m =>
        {
            char g = m.Groups[1].Value[0];
            bool open = (g == 'A' && a) || (g == 'B' && b);
            string s = open ? m.Groups[2].Value : Letter.Replace(m.Groups[2].Value, Block);
            string hex = open ? openHex : blockHex;
            return string.IsNullOrEmpty(hex) ? s : $"<color=#{hex}>{s}</color>";
        });
    }
}
