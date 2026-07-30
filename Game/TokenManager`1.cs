// Decompiled with JetBrains decompiler
// Type: TokenManager`1
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using Opsive.Shared.Events;
using System;
using TPS.RunTime;
using TPS.RunTime.Battle;

#nullable disable
public abstract class TokenManager<T1> : BattleSingletonBase<T1> where T1 : class, new()
{
  public override void OnEnter()
  {
    Opsive.Shared.Events.EventHandler.RegisterEvent<EnemyUnit>("OnEnemyDieEvent", new Action<EnemyUnit>(this.OnEnemyDieEventFun));
  }

  protected override void OnExit()
  {
    Opsive.Shared.Events.EventHandler.UnregisterEvent<EnemyUnit>("OnEnemyDieEvent", new Action<EnemyUnit>(this.OnEnemyDieEventFun));
  }

  protected abstract void OnEnemyDieEventFun(EnemyUnit enemyUnit);
}
