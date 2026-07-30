// Decompiled with JetBrains decompiler
// Type: ToolGood.Words.internals.TrieNode3
// Assembly: Assembly-CSharp-firstpass, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: CB63CE68-BE6B-4FA2-B734-3D1FD32F0277
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp-firstpass.dll

using System.Collections.Generic;

#nullable disable
namespace ToolGood.Words.internals;

public sealed class TrieNode3
{
  public bool HasWildcard;
  public List<int> Results;
  public Dictionary<char, TrieNode3> m_values;
  private uint minflag = uint.MaxValue;
  private uint maxflag;
  public TrieNode3 WildcardNode;

  public bool End => this.Results != null;

  public void Add(char c, TrieNode3 node3)
  {
    if (this.minflag > (uint) c)
      this.minflag = (uint) c;
    if (this.maxflag < (uint) c)
      this.maxflag = (uint) c;
    if (this.m_values == null)
      this.m_values = new Dictionary<char, TrieNode3>();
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

  public bool TryGetValue(char c, out TrieNode3 node)
  {
    if (this.minflag <= (uint) c && this.maxflag >= (uint) c)
      return this.m_values.TryGetValue(c, out node);
    node = (TrieNode3) null;
    return false;
  }
}
