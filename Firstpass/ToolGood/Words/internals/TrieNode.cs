// Decompiled with JetBrains decompiler
// Type: ToolGood.Words.internals.TrieNode
// Assembly: Assembly-CSharp-firstpass, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: CB63CE68-BE6B-4FA2-B734-3D1FD32F0277
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp-firstpass.dll

using System.Collections.Generic;

#nullable disable
namespace ToolGood.Words.internals;

public sealed class TrieNode
{
  public int Index;
  public int Layer;
  public char Char;
  public List<int> Results;
  public Dictionary<char, TrieNode> m_values;
  public TrieNode Failure;
  public TrieNode Parent;
  public bool IsWildcard;
  public int WildcardLayer;
  public bool HasWildcard;

  public bool End => this.Results != null;

  public TrieNode Add(char c)
  {
    if (this.m_values == null)
    {
      this.m_values = new Dictionary<char, TrieNode>();
    }
    else
    {
      TrieNode trieNode;
      if (this.m_values.TryGetValue(c, out trieNode))
        return trieNode;
    }
    TrieNode trieNode1 = new TrieNode();
    trieNode1.Parent = this;
    trieNode1.Char = c;
    this.m_values[c] = trieNode1;
    return trieNode1;
  }

  public void SetResults(int index)
  {
    if (this.Results == null)
      this.Results = new List<int>();
    this.Results.Add(index);
  }

  public void Dispose()
  {
    if (this.Results != null)
    {
      this.Results.Clear();
      this.Results = (List<int>) null;
    }
    if (this.m_values != null)
    {
      this.m_values.Clear();
      this.m_values = (Dictionary<char, TrieNode>) null;
    }
    this.Failure = (TrieNode) null;
    this.Parent = (TrieNode) null;
  }
}
