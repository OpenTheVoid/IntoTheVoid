// Decompiled with JetBrains decompiler
// Type: TPS.RunTime.TrainingUnit
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using GameFramework;
using Opsive.Shared.Events;
using System;
using UltimateSpawner.Spawning;

#nullable disable
namespace TPS.RunTime;

public class TrainingUnit : IReference
{
  public UltimateSpawner.Spawning.Spawner spawner;
  private BeUnit unit;
  private Action<TrainingUnit> _CallBack;

  public void Init(BeUnit _unit, UltimateSpawner.Spawning.Spawner _Spawners, Action<TrainingUnit> CallBack = null)
  {
    this.unit = _unit;
    this.spawner = _Spawners;
    this._CallBack = CallBack;
    Opsive.Shared.Events.EventHandler.RegisterEvent((object) this.unit, "OnDeath", new Action(this.DieEvent));
  }

  private void DieEvent()
  {
    Action<TrainingUnit> callBack = this._CallBack;
    if (callBack == null)
      return;
    callBack(this);
  }

  public void Clear()
  {
    Opsive.Shared.Events.EventHandler.UnregisterEvent((object) this.unit, "OnDeath", new Action(this.DieEvent));
    this.spawner   = (UltimateSpawner.Spawning.Spawner) null;
    this.unit      = (BeUnit) null;
    this._CallBack = (Action<TrainingUnit>) null;
  }
}
