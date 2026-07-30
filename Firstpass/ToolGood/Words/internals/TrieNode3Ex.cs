// Decompiled with JetBrains decompiler
// Type: ToolGood.Words.internals.TrieNode3Ex
// Assembly: Assembly-CSharp-firstpass, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: CB63CE68-BE6B-4FA2-B734-3D1FD32F0277
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp-firstpass.dll

using System.Collections.Generic;

#nullable disable
namespace ToolGood.Words.internals;

public sealed class TrieNode3Ex
{
  public int Index;
  public List<int> Results;
  public Dictionary<char, TrieNode3Ex> m_values;
  public ushort minflag = ushort.MaxValue;
  public ushort maxflag;
  public bool HasWildcard;
  public TrieNode3Ex WildcardNode;

  public bool End => this.Results != null;

  public void Add(char c, TrieNode3Ex node3)
  {
    if ((int) this.minflag > (int) c)
      this.minflag = (ushort) c;
    if ((int) this.maxflag < (int) c)
      this.maxflag = (ushort) c;
    if (this.m_values == null)
      this.m_values = new Dictionary<char, TrieNode3Ex>();
    this.m_values.Add(c, node3);
  }

  public void SetResults(int index)
  {
    if (this.Results == null)
      this.Results = new List<int>();
    if (this.Results.Contains(index))
      return;
    this.Results.Add(index);
  }

  public bool HasKey(char c) => this.m_values != null && this.m_values.ContainsKey(c);
}
