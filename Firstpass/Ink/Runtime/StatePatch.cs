// Decompiled with JetBrains decompiler
// Type: Ink.Runtime.StatePatch
// Assembly: Assembly-CSharp-firstpass, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: CB63CE68-BE6B-4FA2-B734-3D1FD32F0277
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp-firstpass.dll

using System.Collections.Generic;

#nullable disable
namespace Ink.Runtime;

public class StatePatch
{
  private Dictionary<string, Object> _globals;
  private HashSet<string> _changedVariables = new HashSet<string>();
  private Dictionary<Container, int> _visitCounts = new Dictionary<Container, int>();
  private Dictionary<Container, int> _turnIndices = new Dictionary<Container, int>();

  public Dictionary<string, Object> globals => this._globals;

  public HashSet<string> changedVariables => this._changedVariables;

  public Dictionary<Container, int> visitCounts => this._visitCounts;

  public Dictionary<Container, int> turnIndices => this._turnIndices;

  public StatePatch(StatePatch toCopy)
  {
    if (toCopy != null)
    {
      this._globals = new Dictionary<string, Object>((IDictionary<string, Object>) toCopy._globals);
      this._changedVariables = new HashSet<string>((IEnumerable<string>) toCopy._changedVariables);
      this._visitCounts = new Dictionary<Container, int>((IDictionary<Container, int>) toCopy._visitCounts);
      this._turnIndices = new Dictionary<Container, int>((IDictionary<Container, int>) toCopy._turnIndices);
    }
    else
    {
      this._globals = new Dictionary<string, Object>();
      this._changedVariables = new HashSet<string>();
      this._visitCounts = new Dictionary<Container, int>();
      this._turnIndices = new Dictionary<Container, int>();
    }
  }

  public bool TryGetGlobal(string name, out Object value)
  {
    return this._globals.TryGetValue(name, out value);
  }

  public void SetGlobal(string name, Object value) => this._globals[name] = value;

  public void AddChangedVariable(string name) => this._changedVariables.Add(name);

  public bool TryGetVisitCount(Container container, out int count)
  {
    return this._visitCounts.TryGetValue(container, out count);
  }

  public void SetVisitCount(Container container, int count) => this._visitCounts[container] = count;

  public void SetTurnIndex(Container container, int index) => this._turnIndices[container] = index;

  public bool TryGetTurnIndex(Container container, out int index)
  {
    return this._turnIndices.TryGetValue(container, out index);
  }
}
