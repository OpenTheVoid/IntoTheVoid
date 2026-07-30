// Decompiled with JetBrains decompiler
// Type: TPS.RunTime.GameEvent.GameEventModifyEffect
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using MEC;
using Opsive.Shared.Events;
using Sirenix.Utilities;
using System;
using System.Collections.Generic;
using TPS.RunTime.Battle;

#nullable disable
namespace TPS.RunTime.GameEvent;

public class GameEventModifyEffect : IGameEvent
{
  private CharacterUnit _characterUnit;
  private EffectChildData[] _effectChild;
  private BuffUnit _buffUnit;
  private CoroutineHandle handle;

  public override string GameEventTag => nameof (GameEventModifyEffect);

  public override bool AllowMultiple => false;

  public override void Init(BaseUnit baseUnit)
  {
    this.target = baseUnit;
    this._characterUnit = baseUnit as CharacterUnit;
    if (this._characterUnit == null)
      return;
    Opsive.Shared.Events.EventHandler.RegisterEvent<BuffUnit, EffectChildData[]>((object) this._characterUnit, nameof (GameEventModifyEffect), new Action<BuffUnit, EffectChildData[]>(this.InitData));
    this.handle = Timing.CallContinuously((float) int.MaxValue, new Action(this.LateUpdate), MEC.Segment.LateUpdate);
  }

  public override void UnInit()
  {
    if (this._characterUnit != null)
      Opsive.Shared.Events.EventHandler.UnregisterEvent<BuffUnit, EffectChildData[]>((object) this._characterUnit, nameof (GameEventModifyEffect), new Action<BuffUnit, EffectChildData[]>(this.InitData));
    this.UnInitEffectChild();
    Timing.KillCoroutines(this.handle);
    this._characterUnit = (CharacterUnit) null;
    this._effectChild = (EffectChildData[]) null;
  }

  private void InitData(BuffUnit buffUnit, EffectChildData[] effectChild)
  {
    this._buffUnit = buffUnit;
    this._effectChild = effectChild;
  }

  private void UnInitEffectChild()
  {
    if (LinqExtensions.IsNullOrEmpty<EffectChildData>((IList<EffectChildData>) this._effectChild))
      return;
    foreach (EffectChildData effectChildData in this._effectChild)
      effectChildData.UnInit();
    this._effectChild = (EffectChildData[]) null;
  }

  private void LateUpdate()
  {
    if (LinqExtensions.IsNullOrEmpty<EffectChildData>((IList<EffectChildData>) this._effectChild))
      return;
    foreach (EffectChildData effectChildData in this._effectChild)
      effectChildData.Invoke(this._characterUnit, this._buffUnit);
  }
}
