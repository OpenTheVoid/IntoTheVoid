// Decompiled with JetBrains decompiler
// Type: ToolGood.Words.StringMatch
// Assembly: Assembly-CSharp-firstpass, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: CB63CE68-BE6B-4FA2-B734-3D1FD32F0277
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp-firstpass.dll

using System;
using System.Collections.Generic;
using System.Text;
using ToolGood.Words.internals;

#nullable disable
namespace ToolGood.Words;

[Obsolete("WordsMatch是向正则方向探索的过渡版本，过渡版本慎用！")]
public class StringMatch : BaseMatch
{
  public string FindFirst(string text)
  {
    TrieNode3 trieNode3 = (TrieNode3) null;
    for (int index = 0; index < text.Length; ++index)
    {
      char c = text[index];
      TrieNode3 node;
      if (trieNode3 == null)
        node = this._first[(int) c];
      else if (!trieNode3.TryGetValue(c, out node))
      {
        if (trieNode3.HasWildcard)
        {
          string first = this.FindFirst(text, index + 1, trieNode3.WildcardNode);
          if (first != null)
            return first;
        }
        node = this._first[(int) c];
      }
      if (node != null && node.End)
      {
        int length = this._keywordLength[node.Results[0]];
        int startIndex = index - length + 1;
        if (startIndex >= 0)
          return text.Substring(startIndex, length);
      }
      trieNode3 = node;
    }
    return (string) null;
  }

  private string FindFirst(string text, int index, TrieNode3 ptr)
  {
    for (int index1 = index; index1 < text.Length; ++index1)
    {
      char c = text[index1];
      TrieNode3 node;
      if (!ptr.TryGetValue(c, out node))
      {
        if (ptr.HasWildcard)
        {
          string first = this.FindFirst(text, index1 + 1, ptr.WildcardNode);
          if (first != null)
            return first;
        }
        return (string) null;
      }
      if (node.End)
      {
        int length = this._keywordLength[node.Results[0]];
        int startIndex = index1 - length + 1;
        if (startIndex >= 0)
          return text.Substring(startIndex, length);
      }
      ptr = node;
    }
    return (string) null;
  }

  public List<string> FindAll(string text)
  {
    TrieNode3 trieNode3 = (TrieNode3) null;
    List<string> result1 = new List<string>();
    for (int index = 0; index < text.Length; ++index)
    {
      char c = text[index];
      TrieNode3 node;
      if (trieNode3 == null)
        node = this._first[(int) c];
      else if (!trieNode3.TryGetValue(c, out node))
      {
        if (trieNode3.HasWildcard)
          this.FindAll(text, index + 1, trieNode3.WildcardNode, result1);
        node = this._first[(int) c];
      }
      if (node != null && node.End)
      {
        foreach (int result2 in node.Results)
        {
          int length = this._keywordLength[result2];
          int startIndex = index - length + 1;
          if (startIndex >= 0)
          {
            string str = text.Substring(startIndex, length);
            result1.Add(str);
          }
        }
      }
      trieNode3 = node;
    }
    return result1;
  }

  private void FindAll(string text, int index, TrieNode3 ptr, List<string> result)
  {
    for (int index1 = index; index1 < text.Length; ++index1)
    {
      char c = text[index1];
      TrieNode3 node;
      if (!ptr.TryGetValue(c, out node))
      {
        if (!ptr.HasWildcard)
          break;
        this.FindAll(text, index1 + 1, ptr.WildcardNode, result);
        break;
      }
      if (node.End)
      {
        foreach (int result1 in node.Results)
        {
          int length = this._keywordLength[result1];
          int startIndex = index1 - length + 1;
          if (startIndex >= 0)
          {
            string str = text.Substring(startIndex, length);
            result.Add(str);
          }
        }
      }
      ptr = node;
    }
  }

  public bool ContainsAny(string text)
  {
    TrieNode3 trieNode3 = (TrieNode3) null;
    for (int index = 0; index < text.Length; ++index)
    {
      char c = text[index];
      TrieNode3 node;
      if (trieNode3 == null)
        node = this._first[(int) c];
      else if (!trieNode3.TryGetValue(c, out node))
      {
        if (trieNode3.HasWildcard && this.ContainsAny(text, index + 1, trieNode3.WildcardNode))
          return true;
        node = this._first[(int) c];
      }
      if (node != null && node.End)
      {
        int num = this._keywordLength[node.Results[0]];
        if (index - num + 1 >= 0)
          return true;
      }
      trieNode3 = node;
    }
    return false;
  }

  private bool ContainsAny(string text, int index, TrieNode3 ptr)
  {
    for (int index1 = index; index1 < text.Length; ++index1)
    {
      char c = text[index1];
      TrieNode3 node;
      if (!ptr.TryGetValue(c, out node))
        return ptr.HasWildcard && this.ContainsAny(text, index1 + 1, ptr.WildcardNode);
      if (node.End)
      {
        int num = this._keywordLength[node.Results[0]];
        if (index1 - num + 1 >= 0)
          return true;
      }
      ptr = node;
    }
    return false;
  }

  public string Replace(string text, char replaceChar = '*')
  {
    StringBuilder result = new StringBuilder(text);
    TrieNode3 trieNode3 = (TrieNode3) null;
    for (int index1 = 0; index1 < text.Length; ++index1)
    {
      TrieNode3 node;
      if (trieNode3 == null)
        node = this._first[(int) text[index1]];
      else if (!trieNode3.TryGetValue(text[index1], out node))
      {
        if (trieNode3.HasWildcard)
          this.Replace(text, index1 + 1, trieNode3.WildcardNode, replaceChar, result);
        node = this._first[(int) text[index1]];
      }
      if (node != null && node.End)
      {
        int num1 = this._keywordLength[node.Results[0]];
        int num2 = index1 + 1 - num1;
        if (num2 >= 0)
        {
          for (int index2 = num2; index2 <= index1; ++index2)
            result[index2] = replaceChar;
        }
      }
      trieNode3 = node;
    }
    return result.ToString();
  }

  private void Replace(
    string text,
    int index,
    TrieNode3 ptr,
    char replaceChar,
    StringBuilder result)
  {
    for (int index1 = index; index1 < text.Length; ++index1)
    {
      char c = text[index1];
      TrieNode3 node;
      if (!ptr.TryGetValue(c, out node))
      {
        if (!ptr.HasWildcard)
          break;
        this.Replace(text, index1 + 1, ptr.WildcardNode, replaceChar, result);
        break;
      }
      if (node.End)
      {
        int num1 = this._keywordLength[node.Results[0]];
        int num2 = index1 + 1 - num1;
        if (num2 >= 0)
        {
          for (int index2 = num2; index2 <= index1; ++index2)
            result[index2] = replaceChar;
        }
      }
      ptr = node;
    }
  }
}
