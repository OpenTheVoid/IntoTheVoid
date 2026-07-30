// Decompiled with JetBrains decompiler
// Type: ToolGood.Words.internals.BaseSearch
// Assembly: Assembly-CSharp-firstpass, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: CB63CE68-BE6B-4FA2-B734-3D1FD32F0277
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp-firstpass.dll

using System.Collections.Generic;
using System.Linq;

#nullable disable
namespace ToolGood.Words.internals;

public abstract class BaseSearch
{
  protected internal TrieNode2[] _first = new TrieNode2[65536 /*0x010000*/];
  protected internal string[] _keywords;

  public virtual void SetKeywords(ICollection<string> keywords)
  {
    this._keywords = keywords.ToArray<string>();
    this.SetKeywords();
  }

  protected void SetKeywords()
  {
    TrieNode trieNode1 = new TrieNode();
    Dictionary<int, List<TrieNode>> dictionary = new Dictionary<int, List<TrieNode>>();
    for (int index1 = 0; index1 < this._keywords.Length; ++index1)
    {
      string keyword = this._keywords[index1];
      TrieNode trieNode2 = trieNode1;
      for (int index2 = 0; index2 < keyword.Length; ++index2)
      {
        trieNode2 = trieNode2.Add(keyword[index2]);
        if (trieNode2.Layer == 0)
        {
          trieNode2.Layer = index2 + 1;
          List<TrieNode> trieNodeList;
          if (!dictionary.TryGetValue(trieNode2.Layer, out trieNodeList))
          {
            trieNodeList = new List<TrieNode>();
            dictionary[trieNode2.Layer] = trieNodeList;
          }
          trieNodeList.Add(trieNode2);
        }
      }
      trieNode2.SetResults(index1);
    }
    List<TrieNode> trieNodeList1 = new List<TrieNode>();
    trieNodeList1.Add(trieNode1);
    foreach (KeyValuePair<int, List<TrieNode>> keyValuePair in dictionary)
    {
      foreach (TrieNode trieNode3 in keyValuePair.Value)
        trieNodeList1.Add(trieNode3);
    }
    for (int index = 1; index < trieNodeList1.Count; ++index)
    {
      TrieNode trieNode4 = trieNodeList1[index];
      trieNode4.Index = index;
      TrieNode failure = trieNode4.Parent.Failure;
      char key = trieNode4.Char;
      while (failure != null && (failure.m_values == null || !failure.m_values.ContainsKey(key)))
        failure = failure.Failure;
      if (failure == null)
      {
        trieNode4.Failure = trieNode1;
      }
      else
      {
        trieNode4.Failure = failure.m_values[key];
        if (trieNode4.Failure.Results != null)
        {
          foreach (int result in trieNode4.Failure.Results)
            trieNode4.SetResults(result);
        }
      }
    }
    trieNode1.Failure = trieNode1;
    List<TrieNode2> trieNode2List = new List<TrieNode2>();
    for (int index = 0; index < trieNodeList1.Count; ++index)
      trieNode2List.Add(new TrieNode2());
    for (int index3 = trieNode2List.Count - 1; index3 >= 0; --index3)
    {
      TrieNode trieNode5 = trieNodeList1[index3];
      TrieNode2 trieNode2 = trieNode2List[index3];
      if (trieNode5.m_values != null)
      {
        foreach (KeyValuePair<char, TrieNode> keyValuePair in trieNode5.m_values)
        {
          char key = keyValuePair.Key;
          int index4 = keyValuePair.Value.Index;
          trieNode2.Add(key, trieNode2List[index4]);
        }
      }
      if (trieNode5.Results != null)
      {
        foreach (int result in trieNode5.Results)
          trieNode2.SetResults(result);
      }
      for (TrieNode failure = trieNode5.Failure; failure != trieNode1; failure = failure.Failure)
      {
        if (failure.m_values != null)
        {
          foreach (KeyValuePair<char, TrieNode> keyValuePair in failure.m_values)
          {
            char key = keyValuePair.Key;
            int index5 = keyValuePair.Value.Index;
            if (!trieNode2.HasKey(key))
              trieNode2.Add(key, trieNode2List[index5]);
          }
        }
        if (failure.Results != null)
        {
          foreach (int result in failure.Results)
            trieNode2.SetResults(result);
        }
      }
      trieNodeList1[index3].Dispose();
    }
    trieNodeList1.Clear();
    TrieNode2[] trieNode2Array = new TrieNode2[65536 /*0x010000*/];
    foreach (KeyValuePair<char, TrieNode2> keyValuePair in trieNode2List[0].m_values)
      trieNode2Array[(int) keyValuePair.Key] = keyValuePair.Value;
    this._first = trieNode2Array;
  }
}
