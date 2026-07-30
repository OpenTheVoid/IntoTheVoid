// Decompiled with JetBrains decompiler
// Type: ToolGood.Words.internals.TrieNodeEx
// Assembly: Assembly-CSharp-firstpass, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: CB63CE68-BE6B-4FA2-B734-3D1FD32F0277
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp-firstpass.dll

using System;
using System.Collections.Generic;
using System.Linq;

#nullable disable
namespace ToolGood.Words.internals;

internal sealed class TrieNodeEx
{
  internal int Char;
  internal int Index;
  internal List<int> Results;
  internal Dictionary<int, TrieNodeEx> m_values;
  private int minflag = int.MaxValue;
  private int maxflag;
  internal int Next;
  public int Count;

  public bool End => this.Results != null;

  public void Add(int c, TrieNodeEx node3)
  {
    if (this.minflag > c)
      this.minflag = c;
    if (this.maxflag < c)
      this.maxflag = c;
    if (this.m_values == null)
      this.m_values = new Dictionary<int, TrieNodeEx>();
    this.m_values.Add(c, node3);
    ++this.Count;
  }

  public void SetResults(int text)
  {
    if (this.Results == null)
      this.Results = new List<int>();
    if (this.Results.Contains(text))
      return;
    this.Results.Add(text);
  }

  public bool HasKey(int c) => this.m_values != null && this.m_values.ContainsKey(c);

  public int Rank(ref int oneStart, ref int start, bool[] seats, bool[] seats2, int[] has)
  {
    if (this.maxflag == 0)
      return 0;
    if (this.minflag == this.maxflag)
    {
      this.RankOne(ref oneStart, seats, has);
      return 0;
    }
    List<int> list = this.m_values.Select<KeyValuePair<int, TrieNodeEx>, int>((Func<KeyValuePair<int, TrieNodeEx>, int>) (q => q.Key)).OrderByDescending<int, int>((Func<int, int>) (q => q)).ToList<int>();
    int num = list.Count - 1;
    int[] numArray = new int[list.Count - 1];
    for (int index = 1; index < list.Count; ++index)
      numArray[index - 1] = this.maxflag - list[index];
    while (has[start] != 0)
      ++start;
    int next = (start < this.minflag ? this.minflag : start) - this.minflag;
    for (int index1 = next + this.maxflag; index1 < has.Length; ++index1)
    {
      if (!seats2[index1] && !seats[next])
      {
        bool flag = true;
        for (int index2 = 0; index2 < list.Count; ++index2)
        {
          int index3 = next + list[index2];
          if (has[index3] > 0)
          {
            for (int index4 = 0; index4 < num; ++index4)
              seats2[index3 + numArray[index4]] = true;
            flag = false;
            break;
          }
        }
        if (flag)
        {
          this.SetSeats(next, seats, has);
          start += list.Count / 2;
          Array.Clear((Array) seats2, start, index1 + this.maxflag - start + 1);
          return next;
        }
      }
      ++next;
    }
    throw new Exception("");
  }

  private void RankOne(ref int start, bool[] seats, int[] has)
  {
    while (has[start] != 0)
      ++start;
    for (int index = start < this.minflag ? this.minflag : start; index < has.Length; ++index)
    {
      if (has[index] == 0)
      {
        int next = index - this.minflag;
        if (!seats[next])
        {
          this.SetSeats(next, seats, has);
          break;
        }
      }
    }
    ++start;
  }

  private void SetSeats(int next, bool[] seats, int[] has)
  {
    this.Next = next;
    seats[next] = true;
    if (this.m_values == null)
      return;
    foreach (KeyValuePair<int, TrieNodeEx> keyValuePair in this.m_values)
    {
      int index = next + keyValuePair.Key;
      has[index] = keyValuePair.Value.Index;
    }
  }
}
