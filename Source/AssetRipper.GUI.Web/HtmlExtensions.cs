using System;
using System.IO;
using System.Text;

namespace AssetRipper.GUI.Web;

public static class HtmlExtensions
{
    public static void WriteClassIf(this TextWriter writer, bool condition, string className)
    {
        if (condition)
            writer.Write(className);
    }

    public static void WriteCustomAttributeIf(this TextWriter writer, bool condition, string name, string value)
    {
        if (condition)
            writer.Write($" {name}=\"{value}\"");
    }

    public static void WriteAttributeIf(this TextWriter writer, bool condition, string name, string value)
    {
        if (condition)
            writer.Write($" {name}=\"{value}\"");
    }

    public static string ToHtml(this string text)
    {
        if (text == null)
            return string.Empty;

        return text
            .Replace("&", "&amp;")
            .Replace("<", "&lt;")
            .Replace(">", "&gt;")
            .Replace("\"", "&quot;")
            .Replace("'", "&#x27;");
    }
}