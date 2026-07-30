// Decompiled with JetBrains decompiler
// Type: ToolGood.Words.WordsSearchResult
// Assembly: Assembly-CSharp-firstpass, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: CB63CE68-BE6B-4FA2-B734-3D1FD32F0277
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp-firstpass.dll

#nullable disable
namespace ToolGood.Words;

public class WordsSearchResult
{
  private string _text;
  private string _keyword;
  private string _matchKeyword;

  public WordsSearchResult(string keyword, int start, int end, int index)
  {
    this._keyword = keyword;
    this.End = end;
    this.Start = start;
    this.Index = index;
    this._matchKeyword = keyword;
  }

  public WordsSearchResult(ref string text, int start, int end, int index)
  {
    this._text = text;
    this.End = end;
    this.Start = start;
    this.Index = index;
  }

  public WordsSearchResult(string keyword, int start, int end, int index, string matchKeyword)
  {
    this._keyword = keyword;
    this.End = end;
    this.Start = start;
    this.Index = index;
    this._matchKeyword = matchKeyword;
  }

  public int Start { get; private set; }

  public int End { get; private set; }

  public string Keyword
  {
    get
    {
      if (this._keyword == null)
        this._keyword = this._text.Substring(this.Start, this.End + 1 - this.Start);
      return this._keyword;
    }
  }

  public int Index { get; private set; }

  public string MatchKeyword
  {
    get
    {
      if (this._matchKeyword == null)
        this._matchKeyword = this._keyword != null ? this._keyword : this._text.Substring(this.Start, this.End + 1 - this.Start);
      return this._matchKeyword;
    }
  }

  public override string ToString()
  {
    if (!(this.MatchKeyword != this.Keyword))
      return $"{this.Start.ToString()}|{this.Keyword}";
    return $"{this.Start.ToString()}|{this.Keyword}|{this.MatchKeyword}";
  }
}
