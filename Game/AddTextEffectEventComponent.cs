// Decompiled with JetBrains decompiler
// Type: AddTextEffectEventComponent
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using GameFramework;
using Opsive.Shared.Events;
using TPS.RunTime;
using TPS.RunTime.Battle;
using TPS.RunTime.GameEvent;

#nullable disable
public class AddTextEffectEventComponent : BuffComponentBase
{
  public TPS.RunTime.Battle.EffectChildData[] EffectChildData;

  public override void OnAwake(int uid)
  {
    TPS.RunTime.Battle.EffectChildData[] effectChildData = this.EffectChildData;
    if (effectChildData == null)
      return;
    effectChildData.SafeSetReferenceID(uid);
  }

  public override IComponent Copy()
  {
    AddTextEffectEventComponent effectEventComponent = ReferencePool.Acquire<AddTextEffectEventComponent>();
    TPS.RunTime.Battle.EffectChildData[] effectChildData = this.EffectChildData;
    effectEventComponent.EffectChildData = effectChildData != null ? effectChildData.Copy() : (TPS.RunTime.Battle.EffectChildData[]) null;
    return (IComponent) effectEventComponent;
  }

  public override void Clear()
  {
    TPS.RunTime.Battle.EffectChildData[] effectChildData = this.EffectChildData;
    if (effectChildData == null)
      return;
    effectChildData.Release();
  }

  public override bool OnEnter()
  {
    GameEventManager.AddGameEvent<GameEventModifyEffect>((BaseUnit) this.m_BuffTarget);
    Opsive.Shared.Events.EventHandler.ExecuteEvent<BuffUnit, TPS.RunTime.Battle.EffectChildData[]>((object) this.m_BuffTarget, "GameEventModifyEffect", this.m_Buff, this.EffectChildData);
    return true;
  }

  public override bool OnExit()
  {
    GameEventManager.RemoveGameEvent<GameEventModifyEffect>((BaseUnit) this.m_BuffTarget);
    return true;
  }
}
