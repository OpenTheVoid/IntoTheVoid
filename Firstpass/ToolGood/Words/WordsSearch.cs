// Decompiled with JetBrains decompiler
// Type: ToolGood.Words.WordsSearch
// Assembly: Assembly-CSharp-firstpass, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: CB63CE68-BE6B-4FA2-B734-3D1FD32F0277
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp-firstpass.dll

using System.Collections.Generic;
using System.Text;
using ToolGood.Words.internals;

#nullable disable
namespace ToolGood.Words;

public class WordsSearch : BaseSearch
{
  internal string[] _others;

  public bool ContainsAny(string text)
  {
    TrieNode2 trieNode2 = (TrieNode2) null;
    foreach (char c in text)
    {
      TrieNode2 node;
      if (trieNode2 == null)
        node = this._first[(int) c];
      else if (!trieNode2.TryGetValue(c, out node))
        node = this._first[(int) c];
      if (node != null && node.End)
        return true;
      trieNode2 = node;
    }
    return false;
  }

  public WordsSearchResult FindFirst(string text)
  {
    TrieNode2 trieNode2 = (TrieNode2) null;
    for (int index = 0; index < text.Length; ++index)
    {
      TrieNode2 node;
      if (trieNode2 == null)
        node = this._first[(int) text[index]];
      else if (!trieNode2.TryGetValue(text[index], out node))
        node = this._first[(int) text[index]];
      if (node != null && node.End)
      {
        int result = node.Results[0];
        string keyword = this._keywords[result];
        return new WordsSearchResult(keyword, index + 1 - keyword.Length, index, result);
      }
      trieNode2 = node;
    }
    return (WordsSearchResult) null;
  }

  public List<WordsSearchResult> FindAll(string text)
  {
    TrieNode2 trieNode2 = (TrieNode2) null;
    List<WordsSearchResult> all = new List<WordsSearchResult>();
    for (int index = 0; index < text.Length; ++index)
    {
      TrieNode2 node;
      if (trieNode2 == null)
        node = this._first[(int) text[index]];
      else if (!trieNode2.TryGetValue(text[index], out node))
        node = this._first[(int) text[index]];
      if (node != null && node.End)
      {
        foreach (int result in node.Results)
        {
          string keyword = this._keywords[result];
          all.Add(new WordsSearchResult(keyword, index + 1 - keyword.Length, index, result));
        }
      }
      trieNode2 = node;
    }
    return all;
  }

  public string Replace(string text, char replaceChar = '*')
  {
    StringBuilder stringBuilder = new StringBuilder(text);
    TrieNode2 trieNode2 = (TrieNode2) null;
    for (int index1 = 0; index1 < text.Length; ++index1)
    {
      TrieNode2 node;
      if (trieNode2 == null)
        node = this._first[(int) text[index1]];
      else if (!trieNode2.TryGetValue(text[index1], out node))
        node = this._first[(int) text[index1]];
      if (node != null && node.End)
      {
        int length = this._keywords[node.Results[0]].Length;
        for (int index2 = index1 + 1 - length; index2 <= index1; ++index2)
          stringBuilder[index2] = replaceChar;
      }
      trieNode2 = node;
    }
    return stringBuilder.ToString();
  }
}
