// Decompiled with JetBrains decompiler
// Type: ToolGood.Words.WordsMatchEx
// Assembly: Assembly-CSharp-firstpass, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: CB63CE68-BE6B-4FA2-B734-3D1FD32F0277
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp-firstpass.dll

using System;
using System.Collections.Generic;
using System.Text;
using ToolGood.Words.internals;

#nullable disable
namespace ToolGood.Words;

[Obsolete("WordsMatchEx是向正则方向探索的过渡版本，过渡版本慎用！")]
public class WordsMatchEx : BaseMatchEx
{
  public WordsSearchResult FindFirst(string text)
  {
    int index1 = 0;
    for (int index2 = 0; index2 < text.Length; ++index2)
    {
      ushort key = this._dict[(int) text[index2]];
      if (key == (ushort) 0)
      {
        index1 = 0;
      }
      else
      {
        int index3;
        if (index1 == 0 || !this._nextIndex[index1].TryGetValue(key, out index3))
        {
          if (this._wildcard[index1] > 0)
          {
            WordsSearchResult first = this.FindFirst(text, index2 + 1, this._wildcard[index1]);
            if (first != null)
              return first;
          }
          index3 = this._firstIndex[(int) key];
        }
        if (index3 != 0)
        {
          int index4 = this._end[index3];
          if (index4 < this._end[index3 + 1])
          {
            int index5 = this._resultIndex[index4];
            int length = this._keywordLength[index5];
            int num = index2 - length + 1;
            if (num >= 0)
            {
              int index6 = this._keywordIndex[index5];
              string matchKeyword = this._matchKeywords[index6];
              return new WordsSearchResult(text.Substring(num, length), num, index2, index6, matchKeyword);
            }
          }
        }
        index1 = index3;
      }
    }
    return (WordsSearchResult) null;
  }

  private WordsSearchResult FindFirst(string text, int index, int p)
  {
    for (int index1 = index; index1 < text.Length; ++index1)
    {
      ushort key = this._dict[(int) text[index1]];
      if (key == (ushort) 0)
        return (WordsSearchResult) null;
      int index2;
      if (p == 0 || !this._nextIndex[p].TryGetValue(key, out index2))
        return this._wildcard[p] > 0 ? this.FindFirst(text, index1 + 1, this._wildcard[p]) : (WordsSearchResult) null;
      int index3 = this._end[index2];
      if (index3 < this._end[index2 + 1])
      {
        int index4 = this._resultIndex[index3];
        int length = this._keywordLength[index4];
        int num = index1 - length + 1;
        if (num >= 0)
        {
          int index5 = this._keywordIndex[index4];
          string matchKeyword = this._matchKeywords[index5];
          return new WordsSearchResult(text.Substring(num, length), num, index1, index5, matchKeyword);
        }
      }
      p = index2;
    }
    return (WordsSearchResult) null;
  }

  public List<WordsSearchResult> FindAll(string text)
  {
    List<WordsSearchResult> result = new List<WordsSearchResult>();
    int index1 = 0;
    for (int index2 = 0; index2 < text.Length; ++index2)
    {
      ushort key = this._dict[(int) text[index2]];
      if (key == (ushort) 0)
      {
        index1 = 0;
      }
      else
      {
        int index3;
        if (index1 == 0 || !this._nextIndex[index1].TryGetValue(key, out index3))
        {
          if (this._wildcard[index1] > 0)
            this.FindAll(text, index2 + 1, this._wildcard[index1], result);
          index3 = this._firstIndex[(int) key];
        }
        if (index3 != 0)
        {
          for (int index4 = this._end[index3]; index4 < this._end[index3 + 1]; ++index4)
          {
            int index5 = this._resultIndex[index4];
            int length = this._keywordLength[index5];
            int num = index2 - length + 1;
            if (num >= 0)
            {
              int index6 = this._keywordIndex[index5];
              string matchKeyword = this._matchKeywords[index6];
              WordsSearchResult wordsSearchResult = new WordsSearchResult(text.Substring(num, length), num, index2, index6, matchKeyword);
              result.Add(wordsSearchResult);
            }
          }
        }
        index1 = index3;
      }
    }
    return result;
  }

  private void FindAll(string text, int index, int p, List<WordsSearchResult> result)
  {
    for (int index1 = index; index1 < text.Length; ++index1)
    {
      ushort key = this._dict[(int) text[index1]];
      if (key == (ushort) 0)
        break;
      int index2;
      if (p == 0 || !this._nextIndex[p].TryGetValue(key, out index2))
      {
        if (this._wildcard[p] <= 0)
          break;
        this.FindAll(text, index1 + 1, this._wildcard[p], result);
        break;
      }
      for (int index3 = this._end[index2]; index3 < this._end[index2 + 1]; ++index3)
      {
        int index4 = this._resultIndex[index3];
        int length = this._keywordLength[index4];
        int num = index1 - length + 1;
        if (num >= 0)
        {
          int index5 = this._keywordIndex[index4];
          string matchKeyword = this._matchKeywords[index5];
          WordsSearchResult wordsSearchResult = new WordsSearchResult(text.Substring(num, length), num, index1, index5, matchKeyword);
          result.Add(wordsSearchResult);
        }
      }
      p = index2;
    }
  }

  public bool ContainsAny(string text)
  {
    int index1 = 0;
    for (int index2 = 0; index2 < text.Length; ++index2)
    {
      ushort key = this._dict[(int) text[index2]];
      if (key == (ushort) 0)
      {
        index1 = 0;
      }
      else
      {
        int index3;
        if (index1 == 0 || !this._nextIndex[index1].TryGetValue(key, out index3))
        {
          if (this._wildcard[index1] > 0 && this.ContainsAny(text, index2 + 1, this._wildcard[index1]))
            return true;
          index3 = this._firstIndex[(int) key];
        }
        if (index3 != 0 && this._end[index3] < this._end[index3 + 1])
          return true;
        index1 = index3;
      }
    }
    return false;
  }

  private bool ContainsAny(string text, int index, int p)
  {
    for (int index1 = index; index1 < text.Length; ++index1)
    {
      ushort key = this._dict[(int) text[index1]];
      if (key == (ushort) 0)
        return false;
      int index2;
      if (p == 0 || !this._nextIndex[p].TryGetValue(key, out index2))
        return this._wildcard[p] > 0 && this.ContainsAny(text, index1 + 1, this._wildcard[p]);
      int index3 = this._end[index2];
      if (index3 < this._end[index2 + 1])
      {
        int num = this._keywordLength[this._resultIndex[index3]];
        if (index1 - num + 1 >= 0)
          return true;
      }
      p = index2;
    }
    return false;
  }

  public string Replace(string text, char replaceChar = '*')
  {
    StringBuilder result = new StringBuilder(text);
    int index1 = 0;
    for (int index2 = 0; index2 < text.Length; ++index2)
    {
      ushort key = this._dict[(int) text[index2]];
      if (key == (ushort) 0)
      {
        index1 = 0;
      }
      else
      {
        int index3;
        if (index1 == 0 || !this._nextIndex[index1].TryGetValue(key, out index3))
        {
          if (this._wildcard[index1] > 0)
            this.Replace(text, index2 + 1, this._wildcard[index1], replaceChar, result);
          index3 = this._firstIndex[(int) key];
        }
        if (index3 != 0)
        {
          int index4 = this._end[index3];
          if (index4 < this._end[index3 + 1])
          {
            int num1 = this._keywordLength[this._resultIndex[index4]];
            int num2 = index2 + 1 - num1;
            if (num2 >= 0)
            {
              for (int index5 = num2; index5 <= index2; ++index5)
                result[index5] = replaceChar;
            }
          }
        }
        index1 = index3;
      }
    }
    return result.ToString();
  }

  private void Replace(string text, int index, int p, char replaceChar, StringBuilder result)
  {
    for (int index1 = index; index1 < text.Length; ++index1)
    {
      ushort key = this._dict[(int) text[index1]];
      if (key == (ushort) 0)
        break;
      int index2;
      if (p == 0 || !this._nextIndex[p].TryGetValue(key, out index2))
      {
        if (this._wildcard[p] <= 0)
          break;
        this.Replace(text, index1 + 1, this._wildcard[p], replaceChar, result);
        break;
      }
      int index3 = this._end[index2];
      if (index3 < this._end[index2 + 1])
      {
        int num1 = this._keywordLength[this._resultIndex[index3]];
        int num2 = index1 + 1 - num1;
        if (num2 >= 0)
        {
          for (int index4 = num2; index4 <= index1; ++index4)
            result[index4] = replaceChar;
        }
      }
      p = index2;
    }
  }
}
