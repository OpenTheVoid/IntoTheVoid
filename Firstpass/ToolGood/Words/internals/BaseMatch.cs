// Decompiled with JetBrains decompiler
// Type: ToolGood.Words.internals.BaseMatch
// Assembly: Assembly-CSharp-firstpass, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: CB63CE68-BE6B-4FA2-B734-3D1FD32F0277
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp-firstpass.dll

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

#nullable disable
namespace ToolGood.Words.internals;

public abstract class BaseMatch
{
  protected TrieNode3[] _first;
  protected internal int[] _keywordLength;
  protected internal int[] _keywordIndex;
  protected internal string[] _matchKeywords;

  protected List<TrieNode> BuildFirstLayerTrieNode(List<string> keywords)
  {
    TrieNode trieNode1 = new TrieNode();
    Dictionary<int, List<TrieNode>> dictionary = new Dictionary<int, List<TrieNode>>();
    for (int index1 = 0; index1 < keywords.Count; ++index1)
    {
      string keyword = keywords[index1];
      TrieNode trieNode2 = trieNode1;
      int index2 = 0;
      while (keyword[index2] == char.MinValue)
        ++index2;
      for (int index3 = index2; index3 < keyword.Length; ++index3)
      {
        trieNode2 = trieNode2.Add(keyword[index3]);
        if (trieNode2.Layer == 0)
        {
          trieNode2.Layer = index3 + 1 - index2;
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
    for (int index4 = 0; index4 < keywords.Count; ++index4)
    {
      string keyword = keywords[index4];
      if (keyword.Contains(char.MinValue))
      {
        int index5 = 0;
        while (keyword[index5] == char.MinValue)
          ++index5;
        List<TrieNode> trieNodeList1 = new List<TrieNode>()
        {
          trieNode1
        };
        for (int index6 = index5; index6 < keyword.Length; ++index6)
        {
          List<TrieNode> trieNodeList2 = new List<TrieNode>();
          char c = keyword[index6];
          if (c == char.MinValue)
          {
            foreach (TrieNode trieNode3 in trieNodeList1)
              trieNodeList2.AddRange((IEnumerable<TrieNode>) trieNode3.m_values.Values);
          }
          else
          {
            foreach (TrieNode trieNode4 in trieNodeList1)
            {
              TrieNode trieNode5 = trieNode4.Add(c);
              if (trieNode5.Layer == 0)
              {
                trieNode5.Layer = index6 + 1 - index5;
                List<TrieNode> trieNodeList3;
                if (!dictionary.TryGetValue(trieNode5.Layer, out trieNodeList3))
                {
                  trieNodeList3 = new List<TrieNode>();
                  dictionary[trieNode4.Layer] = trieNodeList3;
                }
                trieNodeList3.Add(trieNode5);
              }
              trieNodeList2.Add(trieNode5);
            }
          }
          trieNodeList1 = trieNodeList2;
        }
        foreach (TrieNode trieNode6 in trieNodeList1)
          trieNode6.SetResults(index4);
      }
    }
    List<TrieNode> trieNodeList4 = new List<TrieNode>();
    trieNodeList4.Add(trieNode1);
    foreach (KeyValuePair<int, List<TrieNode>> keyValuePair in dictionary)
    {
      foreach (TrieNode trieNode7 in keyValuePair.Value)
        trieNodeList4.Add(trieNode7);
    }
    dictionary.Clear();
    for (int index = 1; index < trieNodeList4.Count; ++index)
    {
      TrieNode trieNode8 = trieNodeList4[index];
      trieNode8.Index = index;
      TrieNode failure = trieNode8.Parent.Failure;
      char key = trieNode8.Char;
      while (failure != null && (failure.m_values == null || !failure.m_values.ContainsKey(key)))
        failure = failure.Failure;
      if (failure == null)
      {
        trieNode8.Failure = trieNode1;
      }
      else
      {
        trieNode8.Failure = failure.m_values[key];
        if (trieNode8.Failure.Results != null)
        {
          foreach (int result in trieNode8.Failure.Results)
            trieNode8.SetResults(result);
        }
      }
    }
    for (int index = 1; index < trieNodeList4.Count; ++index)
    {
      TrieNode trieNode9 = trieNodeList4[index];
      if (trieNode9.Layer != 1)
      {
        if (trieNode9.m_values != null && trieNode9.m_values.ContainsKey(char.MinValue))
          trieNode9.HasWildcard = true;
        if (trieNode9.Failure.HasWildcard)
          trieNode9.HasWildcard = true;
        if (trieNode9.Char == char.MinValue)
          trieNode9.IsWildcard = true;
        else if (trieNode9.Parent.IsWildcard)
        {
          trieNode9.IsWildcard = true;
          trieNode9.WildcardLayer = trieNode9.Parent.WildcardLayer + 1;
          if (trieNode9.Failure != trieNode1 && trieNode9.Failure.Layer <= trieNode9.WildcardLayer)
            trieNode9.Failure = trieNode1;
        }
      }
    }
    trieNode1.Failure = trieNode1;
    return trieNodeList4;
  }

  protected bool HasMatch(string keyword)
  {
    for (int index = 0; index < keyword.Length; ++index)
    {
      switch (keyword[index])
      {
        case '(':
        case '.':
        case '?':
        case '[':
        case '\\':
          return true;
        default:
          continue;
      }
    }
    return false;
  }

  protected List<string> MatchKeywordBuild(string keyword)
  {
    StringBuilder stringBuilder = new StringBuilder();
    Dictionary<int, List<string>> parameterDict = new Dictionary<int, List<string>>();
    BaseMatch.SeparateParameters(keyword, stringBuilder, parameterDict);
    if (parameterDict.Count == 0)
      return new List<string>() { stringBuilder.ToString() };
    List<string> result = new List<string>();
    BaseMatch.KeywordBuild(parameterDict, 0, parameterDict.Keys.Count - 1, "", result);
    string format = stringBuilder.ToString();
    HashSet<string> source = new HashSet<string>();
    foreach (string str in result)
      source.Add(string.Format(format, (object[]) str.Split('\u0001', StringSplitOptions.None)));
    return source.ToList<string>();
  }

  private static void SeparateParameters(
    string keyword,
    StringBuilder stringBuilder,
    Dictionary<int, List<string>> parameterDict)
  {
    int index1 = 0;
    int key = 0;
    while (index1 < keyword.Length)
    {
      char ch = keyword[index1];
      switch (ch)
      {
        case '(':
          int index2 = index1 + 1;
          List<string> stringList1 = new List<string>();
          string str = "";
          while (index2 < keyword.Length)
          {
            ch = keyword[index2];
            switch (ch)
            {
              case ')':
                goto label_28;
              case '\\':
                if (index2 + 1 < keyword.Length)
                {
                  str += keyword[index2 + 1].ToString();
                  index2 += 2;
                  continue;
                }
                continue;
              case '|':
                stringList1.Add(str);
                str = "";
                ++index2;
                continue;
              default:
                str += ch.ToString();
                ++index2;
                continue;
            }
          }
label_28:
          stringList1.Add(str);
          if (ch != ')')
            throw new Exception($"【{keyword}】出错了，最后一位不为)");
          if (index2 + 1 < keyword.Length && keyword[index2 + 1] == '?')
          {
            stringList1.Insert(0, "");
            parameterDict[key] = stringList1;
            stringBuilder.Append($"{{{key.ToString()}}}");
            ++key;
            index1 = index2 + 2;
            continue;
          }
          parameterDict[key] = stringList1;
          stringBuilder.Append($"{{{key.ToString()}}}");
          ++key;
          index1 = index2 + 1;
          continue;
        case '.':
          if (index1 + 1 < keyword.Length && keyword[index1 + 1] == '?')
          {
            parameterDict[key] = new List<string>()
            {
              "",
              char.MinValue.ToString()
            };
            stringBuilder.Append($"{{{key.ToString()}}}");
            ++key;
            index1 += 2;
            continue;
          }
          stringBuilder.Append(char.MinValue);
          ++index1;
          continue;
        case '[':
          int index3 = index1 + 1;
          List<string> stringList2 = new List<string>();
          while (index3 < keyword.Length)
          {
            ch = keyword[index3];
            switch (ch)
            {
              case '\\':
                if (index3 + 1 < keyword.Length)
                {
                  stringList2.Add(keyword[index3 + 1].ToString());
                  index3 += 2;
                  continue;
                }
                continue;
              case ']':
                goto label_16;
              default:
                stringList2.Add(ch.ToString());
                ++index3;
                continue;
            }
          }
label_16:
          if (ch != ']')
            throw new Exception($"【{keyword}】出错了，最后一位不为]");
          if (index3 + 1 < keyword.Length && keyword[index3 + 1] == '?')
          {
            stringList2.Insert(0, "");
            parameterDict[key] = stringList2;
            stringBuilder.Append($"{{{key.ToString()}}}");
            ++key;
            index1 = index3 + 2;
            continue;
          }
          parameterDict[key] = stringList2;
          stringBuilder.Append($"{{{key.ToString()}}}");
          ++key;
          index1 = index3 + 1;
          continue;
        case '\\':
          if (index1 + 2 < keyword.Length && keyword[index1 + 2] == '?')
          {
            parameterDict[key] = new List<string>()
            {
              "",
              keyword[index1 + 1].ToString()
            };
            stringBuilder.Append($"{{{key.ToString()}}}");
            ++key;
            index1 += 3;
            continue;
          }
          if (index1 + 1 >= keyword.Length)
            throw new Exception($"【{keyword}】出错了，最后一位为\\");
          stringBuilder.Append(keyword[index1 + 1]);
          index1 += 2;
          continue;
        default:
          if (index1 + 1 < keyword.Length && keyword[index1 + 1] == '?')
          {
            parameterDict[key] = new List<string>()
            {
              "",
              ch.ToString()
            };
            stringBuilder.Append($"{{{key.ToString()}}}");
            ++key;
            index1 += 2;
            continue;
          }
          switch (ch)
          {
            case '{':
              stringBuilder.Append("{{");
              break;
            case '}':
              stringBuilder.Append("}}");
              break;
            default:
              stringBuilder.Append(ch);
              break;
          }
          ++index1;
          continue;
      }
    }
  }

  private static void KeywordBuild(
    Dictionary<int, List<string>> parameterDict,
    int index,
    int end,
    string keyword,
    List<string> result)
  {
    List<string> stringList = parameterDict[index];
    if (index == end)
    {
      foreach (string str in stringList)
        result.Add($"{keyword}\u0001{str}".Substring(1));
    }
    else
    {
      foreach (string str in stringList)
        BaseMatch.KeywordBuild(parameterDict, index + 1, end, $"{keyword}\u0001{str}", result);
    }
  }

  public virtual void SetKeywords(ICollection<string> keywords)
  {
    this._matchKeywords = keywords.ToArray<string>();
    List<string> keywords1 = new List<string>();
    List<int> intList1 = new List<int>();
    List<int> intList2 = new List<int>();
    int num = 0;
    foreach (string keyword in (IEnumerable<string>) keywords)
    {
      if (!this.HasMatch(keyword))
      {
        keywords1.Add(keyword);
        intList1.Add(keyword.Length);
        intList2.Add(num);
      }
      else
      {
        foreach (string str in this.MatchKeywordBuild(keyword))
        {
          keywords1.Add(str);
          intList1.Add(str.Length);
          intList2.Add(num);
        }
      }
      ++num;
    }
    this._keywordLength = intList1.ToArray();
    this._keywordIndex = intList2.ToArray();
    this.SetKeywords2(keywords1);
  }

  protected virtual void SetKeywords2(List<string> keywords)
  {
    List<TrieNode> trieNodeList = this.BuildFirstLayerTrieNode(keywords);
    TrieNode trieNode1 = trieNodeList[0];
    List<TrieNode3> trieNode3List = new List<TrieNode3>();
    for (int index = 0; index < trieNodeList.Count; ++index)
      trieNode3List.Add(new TrieNode3());
    for (int index1 = trieNode3List.Count - 1; index1 >= 0; --index1)
    {
      TrieNode trieNode2 = trieNodeList[index1];
      TrieNode3 trieNode3 = trieNode3List[index1];
      if (trieNode2.m_values != null)
      {
        foreach (KeyValuePair<char, TrieNode> keyValuePair in trieNode2.m_values)
        {
          char key = keyValuePair.Key;
          int index2 = keyValuePair.Value.Index;
          if (key == char.MinValue)
          {
            trieNode3.HasWildcard = true;
            trieNode3.WildcardNode = trieNode3List[index2];
          }
          else
            trieNode3.Add(key, trieNode3List[index2]);
        }
      }
      if (trieNode2.Results != null)
      {
        foreach (int result in trieNode2.Results)
        {
          if (trieNode2.IsWildcard)
          {
            if (keywords[result].Length > trieNode2.WildcardLayer)
              trieNode3.SetResults(result);
          }
          else
            trieNode3.SetResults(result);
        }
      }
      for (TrieNode failure = trieNode2.Failure; failure != trieNode1 && (!trieNode2.IsWildcard || failure.Layer > trieNode2.WildcardLayer); failure = failure.Failure)
      {
        if (failure.m_values != null)
        {
          foreach (KeyValuePair<char, TrieNode> keyValuePair in failure.m_values)
          {
            char key = keyValuePair.Key;
            int index3 = keyValuePair.Value.Index;
            if (key == char.MinValue)
            {
              trieNode3.HasWildcard = true;
              if (trieNode3.WildcardNode == null)
                trieNode3.WildcardNode = trieNode3List[index3];
            }
            else if (!trieNode3.HasKey(key))
              trieNode3.Add(key, trieNode3List[index3]);
          }
        }
        if (failure.Results != null)
        {
          foreach (int result in failure.Results)
          {
            if (trieNode2.IsWildcard)
            {
              if (keywords[result].Length > trieNode2.WildcardLayer)
                trieNode3.SetResults(result);
            }
            else
              trieNode3.SetResults(result);
          }
        }
      }
      trieNodeList[index1].Dispose();
    }
    trieNodeList.Clear();
    TrieNode3[] trieNode3Array = new TrieNode3[65536 /*0x010000*/];
    foreach (KeyValuePair<char, TrieNode3> keyValuePair in trieNode3List[0].m_values)
      trieNode3Array[(int) keyValuePair.Key] = keyValuePair.Value;
    this._first = trieNode3Array;
  }
}
