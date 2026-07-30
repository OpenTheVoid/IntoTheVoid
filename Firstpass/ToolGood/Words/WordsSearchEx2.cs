// Decompiled with JetBrains decompiler
// Type: ToolGood.Words.WordsSearchEx2
// Assembly: Assembly-CSharp-firstpass, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: CB63CE68-BE6B-4FA2-B734-3D1FD32F0277
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp-firstpass.dll

using System.Collections.Generic;
using System.Text;
using ToolGood.Words.internals;

#nullable disable
namespace ToolGood.Words;

public class WordsSearchEx2 : BaseSearchEx2
{
  public List<WordsSearchResult> FindAll(string text)
  {
    List<WordsSearchResult> all = new List<WordsSearchResult>();
    int index1 = 0;
    for (int index2 = 0; index2 < text.Length; ++index2)
    {
      char ch = (char) this._dict[(int) text[index2]];
      if (ch == char.MinValue)
      {
        index1 = 0;
      }
      else
      {
        int index3 = this._next[index1] + (int) ch;
        bool flag = this._key[index3] == (int) ch;
        if (!flag && index1 != 0)
        {
          index1 = 0;
          index3 = this._next[0] + (int) ch;
          flag = this._key[index3] == (int) ch;
        }
        if (flag)
        {
          int index4 = this._check[index3];
          if (index4 > 0)
          {
            foreach (int index5 in this._guides[index4])
            {
              string keyword = this._keywords[index5];
              WordsSearchResult wordsSearchResult = new WordsSearchResult(keyword, index2 + 1 - keyword.Length, index2, index5);
              all.Add(wordsSearchResult);
            }
          }
          index1 = index3;
        }
      }
    }
    return all;
  }

  public WordsSearchResult FindFirst(string text)
  {
    int index1 = 0;
    int length = text.Length;
    for (int index2 = 0; index2 < length; ++index2)
    {
      char ch = (char) this._dict[(int) text[index2]];
      if (ch == char.MinValue)
      {
        index1 = 0;
      }
      else
      {
        int index3 = this._next[index1] + (int) ch;
        if (this._key[index3] == (int) ch)
        {
          int index4 = this._check[index3];
          if (index4 > 0)
          {
            string keyword = this._keywords[this._guides[index4][0]];
            return new WordsSearchResult(keyword, index2 + 1 - keyword.Length, index2, this._guides[index4][0]);
          }
          index1 = index3;
        }
        else
        {
          index1 = 0;
          int index5 = this._next[index1] + (int) ch;
          if (this._key[index5] == (int) ch)
          {
            int index6 = this._check[index5];
            if (index6 > 0)
            {
              string keyword = this._keywords[this._guides[index6][0]];
              return new WordsSearchResult(keyword, index2 + 1 - keyword.Length, index2, this._guides[index6][0]);
            }
            index1 = index5;
          }
        }
      }
    }
    return (WordsSearchResult) null;
  }

  public bool ContainsAny(string text)
  {
    int index1 = 0;
    foreach (int index2 in text)
    {
      char ch = (char) this._dict[index2];
      if (ch == char.MinValue)
      {
        index1 = 0;
      }
      else
      {
        int index3 = this._next[index1] + (int) ch;
        if (this._key[index3] == (int) ch)
        {
          if (this._check[index3] > 0)
            return true;
          index1 = index3;
        }
        else
        {
          index1 = 0;
          int index4 = this._next[index1] + (int) ch;
          if (this._key[index4] == (int) ch)
          {
            if (this._check[index4] > 0)
              return true;
            index1 = index4;
          }
        }
      }
    }
    return false;
  }

  public string Replace(string text, char replaceChar = '*')
  {
    StringBuilder stringBuilder = new StringBuilder(text);
    int index1 = 0;
    for (int index2 = 0; index2 < text.Length; ++index2)
    {
      char ch = (char) this._dict[(int) text[index2]];
      if (ch == char.MinValue)
      {
        index1 = 0;
      }
      else
      {
        int index3 = this._next[index1] + (int) ch;
        bool flag = this._key[index3] == (int) ch;
        if (!flag && index1 != 0)
        {
          index1 = 0;
          index3 = this._next[index1] + (int) ch;
          flag = this._key[index3] == (int) ch;
        }
        if (flag)
        {
          int index4 = this._check[index3];
          if (index4 > 0)
          {
            int length = this._keywords[this._guides[index4][0]].Length;
            for (int index5 = index2 + 1 - length; index5 <= index2; ++index5)
              stringBuilder[index5] = replaceChar;
          }
          index1 = index3;
        }
      }
    }
    return stringBuilder.ToString();
  }
}
