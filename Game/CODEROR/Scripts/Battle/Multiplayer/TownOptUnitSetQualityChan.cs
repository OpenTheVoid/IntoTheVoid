// Decompiled with JetBrains decompiler
// Type: CODEROR.Scripts.Battle.Multiplayer.TownOptUnitSetQualityChan
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System.Collections.Generic;

#nullable disable
namespace CODEROR.Scripts.Battle.Multiplayer;

public class TownOptUnitSetQualityChan
{
  private HashSet<TownOptUnit> _dict = new HashSet<TownOptUnit>();
  public Queue<TownOptUnit> _queue = new Queue<TownOptUnit>();

  public void Add(TownOptUnit unit)
  {
    if (this._dict.Contains(unit))
      return;
    this._dict.Add(unit);
    this._queue.Enqueue(unit);
  }

  private TownOptUnit TakeUntilValid()
  {
    if (!this._queue.TryDequeue(out TownOptUnit untilValid))
      return (TownOptUnit) null;
    if (!this._dict.Contains(untilValid))
      return this.TakeUntilValid();
    this._dict.Remove(untilValid);
    return untilValid;
  }

  public TownOptUnit Take() => this.TakeUntilValid();
}
