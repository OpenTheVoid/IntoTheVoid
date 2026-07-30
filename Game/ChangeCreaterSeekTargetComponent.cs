// Decompiled with JetBrains decompiler
// Type: ChangeCreaterSeekTargetComponent
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using GameFramework;
using Opsive.Shared.Events;
using TPS.RunTime;
using UnityEngine;

#nullable disable
public class ChangeCreaterSeekTargetComponent : BuffComponentBase
{
  public SharedPBeUnit targetUnit;

  public override void OnAwake(int uid) => this.targetUnit?.SafeSetReferenceID(uid);

  public override IComponent Copy()
  {
    ChangeCreaterSeekTargetComponent seekTargetComponent = ReferencePool.Acquire<ChangeCreaterSeekTargetComponent>();
    seekTargetComponent.targetUnit = this.targetUnit?.Copy();
    return (IComponent) seekTargetComponent;
  }

  public override void Clear()
  {
    SharedPBeUnit targetUnit = this.targetUnit;
    if (targetUnit == null)
      return;
    ((IReference) targetUnit).Release();
  }

  public override bool OnEnter()
  {
    if (!(bool) (Object) this.m_BuffTargetObj)
      return false;
    BeUnit beUnit = this.targetUnit?.Value;
    if ((Object) beUnit?.beObject != (Object) null)
      Opsive.Shared.Events.EventHandler.ExecuteEvent<BeObject>((object) this.m_BuffTargetObj, "ChangeUnitSeekTarget", beUnit.beObject);
    return false;
  }

  public override bool OnExit() => true;
}
