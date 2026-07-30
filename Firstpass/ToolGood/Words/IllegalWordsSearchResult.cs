// Decompiled with JetBrains decompiler
// Type: ToolGood.Words.IllegalWordsSearchResult
// Assembly: Assembly-CSharp-firstpass, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: CB63CE68-BE6B-4FA2-B734-3D1FD32F0277
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp-firstpass.dll

#nullable disable
namespace ToolGood.Words;

public class IllegalWordsSearchResult
{
  internal IllegalWordsSearchResult(
    string keyword,
    int start,
    int end,
    int index,
    string matchKeyword,
    int type)
  {
    this.MatchKeyword = matchKeyword;
    this.End = end;
    this.Start = start;
    this.Index = index;
    this.Keyword = keyword;
    this.BlacklistType = type;
  }

  public int Start { get; private set; }

  public int End { get; private set; }

  public string Keyword { get; private set; }

  public int Index { get; private set; }

  public string MatchKeyword { get; private set; }

  public int BlacklistType { get; private set; }

  public override string ToString()
  {
    if (!(this.Keyword != this.MatchKeyword))
      return $"{this.Start.ToString()}|{this.Keyword}";
    return $"{this.Start.ToString()}|{this.Keyword}|{this.MatchKeyword}";
  }
}
