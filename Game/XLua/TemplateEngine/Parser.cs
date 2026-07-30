// Decompiled with JetBrains decompiler
// Type: XLua.TemplateEngine.Parser
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;

#nullable disable
namespace XLua.TemplateEngine;

public class Parser
{
  public static string RegexString { get; private set; }

  static Parser() => Parser.RegexString = Parser.GetRegexString();

  private static string EscapeString(string input)
  {
    return input.Replace("\\", "\\\\").Replace("'", "\\'").Replace("\"", "\\\"").Replace("\n", "\\n").Replace("\t", "\\t").Replace("\r", "\\r").Replace("\b", "\\b").Replace("\f", "\\f").Replace("\a", "\\a").Replace("\v", "\\v").Replace("\0", "\\0");
  }

  private static string GetRegexString()
  {
    return $"((?<error>((?!<%).)*%>)|(?<text>((?!<%).)+)|(?<nocode><%=?%>)|<%(?<code>[^=]((?!<%|%>).)*)%>|<%=(?<eval>((?!<%|%>).)*)%>|(?<error><%.*)|(?<error>^$))*";
  }

  public static List<Chunk> Parse(string snippet)
  {
    Match match = new Regex(Parser.RegexString, RegexOptions.ExplicitCapture | RegexOptions.Singleline).Match(snippet);
    if (match.Groups["error"].Length > 0)
      throw new TemplateFormatException("Messed up brackets");
    List<Chunk> list = match.Groups["code"].Captures.Cast<Capture>().Select(p => new
    {
      Type = TokenType.Code,
      Value = p.Value,
      Index = p.Index
    }).Concat(match.Groups["text"].Captures.Cast<Capture>().Select(p => new
    {
      Type = TokenType.Text,
      Value = Parser.EscapeString(p.Value),
      Index = p.Index
    })).Concat(match.Groups["eval"].Captures.Cast<Capture>().Select(p => new
    {
      Type = TokenType.Eval,
      Value = p.Value,
      Index = p.Index
    })).OrderBy(p => p.Index).Select(m => new Chunk(m.Type, m.Value)).ToList<Chunk>();
    return list.Count != 0 ? list : throw new TemplateFormatException("Empty template");
  }
}
