using System.Text;
using System.Text.RegularExpressions;
using UnityEngine;

public static class CodeSyntaxHighlighter
{
    public static string Highlight(string code)
    {
        if (string.IsNullOrEmpty(code))
            return "";

        // Những từ khóa được tô màu
        string pattern =
            @"(//[^\r\n]*|""(?:\\.|[^""\\])*""|\b(?:if|else|for|while|do|switch|case|break|continue|return|int|float|double|bool|string|char|void|true|false|null|class|public|private|static|using|new)\b|\b\d+(?:\.\d+)?\b)";

        StringBuilder result = new StringBuilder();
        int lastIndex = 0;

        foreach (Match match in Regex.Matches(code, pattern))
        {
            // Phần chữ bình thường
            result.Append(Escape(code.Substring(
                lastIndex,
                match.Index - lastIndex
            )));

            string token = match.Value;
            string color = "#D4D4D4";

            if (token.StartsWith("//"))
                color = "#6A9955";
            else if (token.StartsWith("\""))
                color = "#CE9178";
            else if (Regex.IsMatch(token, @"^\d"))
                color = "#B5CEA8";
            else if (Regex.IsMatch(
                token,
                @"^(int|float|double|bool|string|char|void)$"))
                color = "#569CD6";
            else
                color = "#C586C0";

            result.Append(
                "<color=" + color + ">" +
                Escape(token) +
                "</color>"
            );

            lastIndex = match.Index + match.Length;
        }

        result.Append(Escape(code.Substring(lastIndex)));
        return result.ToString();
    }

    private static string Escape(string value)
    {
        return value;
    }
}
