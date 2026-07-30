// Decompiled with JetBrains decompiler
// Type: Ink.Runtime.ProfileNode
// Assembly: Assembly-CSharp-firstpass, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: CB63CE68-BE6B-4FA2-B734-3D1FD32F0277
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp-firstpass.dll

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

#nullable disable
namespace Ink.Runtime;

public class ProfileNode
{
  public readonly string key;
  public bool openInUI;
  private Dictionary<string, ProfileNode> _nodes;
  private double _selfMillisecs;
  private double _totalMillisecs;
  private int _selfSampleCount;
  private int _totalSampleCount;

  public bool hasChildren => this._nodes != null && this._nodes.Count > 0;

  public int totalMillisecs => (int) this._totalMillisecs;

  public ProfileNode()
  {
  }

  public ProfileNode(string key) => this.key = key;

  public void AddSample(string[] stack, double duration) => this.AddSample(stack, -1, duration);

  private void AddSample(string[] stack, int stackIdx, double duration)
  {
    ++this._totalSampleCount;
    this._totalMillisecs += duration;
    if (stackIdx == stack.Length - 1)
    {
      ++this._selfSampleCount;
      this._selfMillisecs += duration;
    }
    if (stackIdx + 1 >= stack.Length)
      return;
    this.AddSampleToNode(stack, stackIdx + 1, duration);
  }

  private void AddSampleToNode(string[] stack, int stackIdx, double duration)
  {
    string key = stack[stackIdx];
    if (this._nodes == null)
      this._nodes = new Dictionary<string, ProfileNode>();
    ProfileNode profileNode;
    if (!this._nodes.TryGetValue(key, out profileNode))
    {
      profileNode = new ProfileNode(key);
      this._nodes[key] = profileNode;
    }
    profileNode.AddSample(stack, stackIdx, duration);
  }

  public IEnumerable<KeyValuePair<string, ProfileNode>> descendingOrderedNodes
  {
    get
    {
      return this._nodes == null ? (IEnumerable<KeyValuePair<string, ProfileNode>>) null : (IEnumerable<KeyValuePair<string, ProfileNode>>) this._nodes.OrderByDescending<KeyValuePair<string, ProfileNode>, double>((Func<KeyValuePair<string, ProfileNode>, double>) (keyNode => keyNode.Value._totalMillisecs));
    }
  }

  private void PrintHierarchy(StringBuilder sb, int indent)
  {
    this.Pad(sb, indent);
    sb.Append(this.key);
    sb.Append(": ");
    sb.AppendLine(this.ownReport);
    if (this._nodes == null)
      return;
    foreach (KeyValuePair<string, ProfileNode> descendingOrderedNode in this.descendingOrderedNodes)
      descendingOrderedNode.Value.PrintHierarchy(sb, indent + 1);
  }

  public string ownReport
  {
    get
    {
      StringBuilder stringBuilder = new StringBuilder();
      stringBuilder.Append("total ");
      stringBuilder.Append(Profiler.FormatMillisecs(this._totalMillisecs));
      stringBuilder.Append(", self ");
      stringBuilder.Append(Profiler.FormatMillisecs(this._selfMillisecs));
      stringBuilder.Append(" (");
      stringBuilder.Append(this._selfSampleCount);
      stringBuilder.Append(" self samples, ");
      stringBuilder.Append(this._totalSampleCount);
      stringBuilder.Append(" total)");
      return stringBuilder.ToString();
    }
  }

  private void Pad(StringBuilder sb, int spaces)
  {
    for (int index = 0; index < spaces; ++index)
      sb.Append("   ");
  }

  public override string ToString()
  {
    StringBuilder sb = new StringBuilder();
    this.PrintHierarchy(sb, 0);
    return sb.ToString();
  }
}
