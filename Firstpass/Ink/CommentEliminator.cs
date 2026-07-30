// Decompiled with JetBrains decompiler
// Type: Ink.CommentEliminator
// Assembly: Assembly-CSharp-firstpass, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: CB63CE68-BE6B-4FA2-B734-3D1FD32F0277
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp-firstpass.dll

using System.Collections.Generic;

#nullable disable
namespace Ink;

public class CommentEliminator(string input) : StringParser(input)
{
  private CharacterSet _commentOrNewlineStartCharacter = new CharacterSet("/\r\n");
  private CharacterSet _commentBlockEndCharacter = new CharacterSet("*");
  private CharacterSet _newlineCharacters = new CharacterSet("\n\r");

  public string Process()
  {
    List<string> stringList = this.Interleave<string>(this.Optional(new StringParser.ParseRule(this.CommentsAndNewlines)), this.Optional(new StringParser.ParseRule(this.MainInk)));
    return stringList != null ? string.Join("", stringList.ToArray()) : (string) null;
  }

  private string MainInk()
  {
    return this.ParseUntil(new StringParser.ParseRule(this.CommentsAndNewlines), this._commentOrNewlineStartCharacter);
  }

  private string CommentsAndNewlines()
  {
    List<string> stringList = this.Interleave<string>(this.Optional(new StringParser.ParseRule((this).ParseNewline)), this.Optional(new StringParser.ParseRule(this.ParseSingleComment)));
    return stringList != null ? string.Join("", stringList.ToArray()) : (string) null;
  }

  private string ParseSingleComment()
  {
    return (string) this.OneOf(new StringParser.ParseRule(this.EndOfLineComment), new StringParser.ParseRule(this.BlockComment));
  }

  private string EndOfLineComment()
  {
    if (this.ParseString("//") == null)
      return (string) null;
    this.ParseUntilCharactersFromCharSet(this._newlineCharacters);
    return "";
  }

  private string BlockComment()
  {
    if (this.ParseString("/*") == null)
      return (string) null;
    int lineIndex = this.lineIndex;
    string until = this.ParseUntil(this.String("*/"), this._commentBlockEndCharacter);
    if (!this.endOfInput)
      this.ParseString("*/");
    return until != null ? new string('\n', this.lineIndex - lineIndex) : (string) null;
  }
}
