using System.Text;

namespace XinjingDaily.Bot.Test.Infrastructure;

/// <summary>
/// 文件格式层规则（FMT001-FMT006）：只读字节与文本行，用于校验 .editorconfig 约定的物理格式。
/// 多行字符串字面量内部的行不参与缩进 / 行尾 / 长度检查，避免把字符串内容当成代码排版。
/// </summary>
public static class FileFormatRules
{
    /// <summary>单行最大字符数。</summary>
    public const int MaxLineLength = 200;

    /// <summary>连续空行允许的最大行数。</summary>
    public const int MaxConsecutiveBlankLines = 2;

    private static readonly UTF8Encoding _strictUtf8 = new(false, true);

    /// <summary>FMT001：编码必须为 UTF-8 且无 BOM。</summary>
    /// <returns>违规列表。</returns>
    public static IReadOnlyList<Violation> Utf8WithoutBom()
    {
        var violations = new List<Violation>();
        foreach (var file in SyntaxIndex.Files)
        {
            if (HasBom(file.RawBytes))
            {
                violations.Add(file.CreateViolation(
                    "FMT001",
                    1,
                    "文件带有 UTF-8 BOM，.editorconfig 要求 charset = utf-8（无 BOM）",
                    "用「UTF-8 无 BOM」重新保存该文件"));
                continue;
            }

            if (!IsValidUtf8(file.RawBytes))
            {
                violations.Add(file.CreateViolation(
                    "FMT001",
                    1,
                    "文件不是合法的 UTF-8 编码",
                    "把该文件另存为 UTF-8 编码"));
            }
        }

        return violations;
    }

    /// <summary>FMT002：换行符统一为 CRLF（.editorconfig 的 [*.cs] 段）。</summary>
    /// <returns>违规列表。</returns>
    public static IReadOnlyList<Violation> CrlfLineEndings()
    {
        var violations = new List<Violation>();
        foreach (var file in SyntaxIndex.Files)
        {
            var text = file.Text;
            var bareCount = 0;
            var firstIndex = -1;
            for (var index = 0; index < text.Length; index++)
            {
                if (text[index] != '\n')
                {
                    continue;
                }

                if (index > 0 && text[index - 1] == '\r')
                {
                    continue;
                }

                bareCount++;
                if (firstIndex < 0)
                {
                    firstIndex = index;
                }
            }

            if (firstIndex < 0)
            {
                continue;
            }

            var lineNumber = LineNumberAt(text, firstIndex);
            violations.Add(file.CreateViolation(
                "FMT002",
                lineNumber,
                $"存在 {bareCount} 处裸 LF 换行，.editorconfig 要求 *.cs 使用 CRLF",
                "统一转换为 CRLF 换行（Git 端可配置 core.autocrlf / .gitattributes）"));
        }

        return violations;
    }

    /// <summary>FMT003：禁止行尾空白（tab 与空格）。</summary>
    /// <returns>违规列表。</returns>
    public static IReadOnlyList<Violation> NoTrailingWhitespace()
    {
        var violations = new List<Violation>();
        foreach (var file in SyntaxIndex.Files)
        {
            for (var index = 0; index < file.Lines.Count; index++)
            {
                var lineNumber = index + 1;
                var line = file.Lines[index];
                if (line.Length == 0 || file.IsInsideMultilineLiteral(lineNumber))
                {
                    continue;
                }

                var last = line[^1];
                if (last != ' ' && last != '\t')
                {
                    continue;
                }

                violations.Add(file.CreateViolation(
                    "FMT003",
                    lineNumber,
                    "行尾存在空白字符（.editorconfig 要求 trim_trailing_whitespace）",
                    "删除行尾多余的空格或制表符"));
            }
        }

        return violations;
    }

    /// <summary>FMT004：行首缩进禁止出现 Tab，且必须为 4 空格的整数倍。</summary>
    /// <returns>违规列表。</returns>
    public static IReadOnlyList<Violation> Indentation()
    {
        var violations = new List<Violation>();
        foreach (var file in SyntaxIndex.Files)
        {
            for (var index = 0; index < file.Lines.Count; index++)
            {
                var lineNumber = index + 1;
                var line = file.Lines[index];
                var content = line.TrimStart();
                if (content.Length == 0 || file.IsInsideMultilineLiteral(lineNumber) || content[0] == '*')
                {
                    continue;
                }

                var indentLength = line.Length - content.Length;
                if (indentLength == 0)
                {
                    continue;
                }

                var indent = line[..indentLength];
                if (indent.Contains('\t'))
                {
                    violations.Add(file.CreateViolation(
                        "FMT004",
                        lineNumber,
                        "行首缩进包含 Tab，.editorconfig 要求 [*.cs] 使用 indent_style = space、indent_size = 4",
                        "把行首 Tab 替换为 4 个空格"));
                    continue;
                }

                if (indentLength % 4 != 0)
                {
                    violations.Add(file.CreateViolation(
                        "FMT004",
                        lineNumber,
                        $"行首缩进为 {indentLength} 个空格，不是 4 的整数倍",
                        "调整为 4 空格的整数倍，或把跨行表达式收进一行"));
                }
            }
        }

        return violations;
    }

    /// <summary>FMT005：禁止连续 3 行及以上空行。</summary>
    /// <returns>违规列表。</returns>
    public static IReadOnlyList<Violation> NoConsecutiveBlankLines()
    {
        var violations = new List<Violation>();
        foreach (var file in SyntaxIndex.Files)
        {
            var run = 0;
            var reported = false;
            for (var index = 0; index < file.Lines.Count; index++)
            {
                var lineNumber = index + 1;
                if (file.Lines[index].Trim().Length > 0)
                {
                    run = 0;
                    reported = false;
                    continue;
                }

                run++;
                if (run != MaxConsecutiveBlankLines + 1 || reported)
                {
                    continue;
                }

                reported = true;
                violations.Add(file.CreateViolation(
                    "FMT005",
                    lineNumber - MaxConsecutiveBlankLines,
                    $"出现连续 {run} 行及以上空行，最多允许 {MaxConsecutiveBlankLines} 行",
                    "删除多余空行，只保留不超过 2 行的分隔"));
            }
        }

        return violations;
    }

    /// <summary>FMT006：单行不得超过 200 字符。</summary>
    /// <returns>违规列表。</returns>
    public static IReadOnlyList<Violation> MaxLineLengthRule()
    {
        var violations = new List<Violation>();
        foreach (var file in SyntaxIndex.Files)
        {
            for (var index = 0; index < file.Lines.Count; index++)
            {
                var lineNumber = index + 1;
                var line = file.Lines[index];
                if (line.Length <= MaxLineLength || file.IsInsideMultilineLiteral(lineNumber))
                {
                    continue;
                }

                violations.Add(file.CreateViolation(
                    "FMT006",
                    lineNumber,
                    $"行长度为 {line.Length} 字符，超过 {MaxLineLength} 字符上限",
                    "按参数或表达式换行，必要时把长字面量抽成常量"));
            }
        }

        return violations;
    }

    private static bool HasBom(byte[] bytes)
        => bytes.Length >= 3 && bytes[0] == 0xEF && bytes[1] == 0xBB && bytes[2] == 0xBF;

    private static bool IsValidUtf8(byte[] bytes)
    {
        if (bytes.Length == 0)
        {
            return true;
        }

        try
        {
            _strictUtf8.GetString(bytes, 0, bytes.Length);
            return true;
        }
        catch (DecoderFallbackException)
        {
            return false;
        }
    }

    private static int LineNumberAt(string text, int index)
    {
        var lineNumber = 1;
        for (var offset = 0; offset < index && offset < text.Length; offset++)
        {
            if (text[offset] == '\n')
            {
                lineNumber++;
            }
        }

        return lineNumber;
    }
}
