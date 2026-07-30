// Decompiled with JetBrains decompiler
// Type: TPS.RunTime.GameEvent.GameEventFrozen
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using UnityEngine;

#nullable disable
namespace TPS.RunTime.GameEvent;

public class GameEventFrozen : IGameEvent
{
  private BeUnit _beUnit;

  public override bool AllowMultiple => false;

  public override string GameEventTag => nameof (GameEventFrozen);

  public override void Init(BaseUnit baseUnit)
  {
    if (baseUnit == null)
      return;
    this._beUnit = baseUnit as BeUnit;
    base.Init(baseUnit);
    if (this._beUnit != null && (Object) this._beUnit.beObject != (Object) null)
      this._beUnit.beObject.AddMatIceProperty();
    this._beUnit.AddState(StateFlag.StopAITree);
    this._beUnit.AddState(StateFlag.BlockInputMove);
  }

  public override void UnInit()
  {
    if (this._beUnit == null || !((Object) this._beUnit.beObject != (Object) null))
      return;
    this._beUnit.beObject.RemoveMatIceProperty();
    this._beUnit.RemoveState(StateFlag.StopAITree);
    this._beUnit.RemoveState(StateFlag.BlockInputMove);
  }
}
