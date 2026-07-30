// Decompiled with JetBrains decompiler
// Type: GetBreakAttachPointComponent
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using GameFramework;
using System;
using TPS.RunTime;
using UnityEngine;

#nullable disable
public class GetBreakAttachPointComponent : BuffComponentBase
{
  public SharedPGameObject R_AttackPoint;
  public SharedPVector3 R_Position;
  public SharedPVector3 R_Rotation;

  public override void OnAwake(int uid)
  {
    this.R_AttackPoint?.SafeSetReferenceID(uid);
    this.R_Position?.SafeSetReferenceID(uid);
    this.R_Rotation?.SafeSetReferenceID(uid);
  }

  public override IComponent Copy()
  {
    GetBreakAttachPointComponent attachPointComponent = ReferencePool.Acquire<GetBreakAttachPointComponent>();
    attachPointComponent.R_AttackPoint = this.R_AttackPoint?.Copy();
    attachPointComponent.R_Position = this.R_Position?.Copy();
    attachPointComponent.R_Rotation = this.R_Rotation?.Copy();
    return (IComponent) attachPointComponent;
  }

  public override void Clear()
  {
    SharedPGameObject rAttackPoint = this.R_AttackPoint;
    if (rAttackPoint != null)
      ((IReference) rAttackPoint).Release();
    SharedPVector3 rPosition = this.R_Position;
    if (rPosition != null)
      ((IReference) rPosition).Release();
    SharedPVector3 rRotation = this.R_Rotation;
    if (rRotation == null)
      return;
    ((IReference) rRotation).Release();
  }

  public override bool OnEnter()
  {
    EventParams.AttachPointUnitCache attachPointUnitCache;
    if (!this.m_Buff.TryGetEventArg<EventParams.AttachPointUnitCache>(BuffTriggerEventType.OnBreakAttachPoint, out attachPointUnitCache))
    {
      LogManager.UnitLogError((BaseUnit) this.m_Buff, $"@策划 获取{(Enum) BuffTriggerEventType.OnBreakAttachPoint}参数失败，请检查配置");
      return false;
    }
    BeAttachPointUnit attachPointUnit = attachPointUnitCache.AttachPointUnit;
    GameObject gameObject = attachPointUnit.GetGameObject();
    Vector3 position = attachPointUnit.GetPosition();
    Vector3 rotation = attachPointUnit.GetRotation();
    this.R_AttackPoint?.SetValue(gameObject);
    this.R_Position?.SetValue(position);
    this.R_Rotation?.SetValue(rotation);
    return true;
  }

  public override bool OnExit() => true;
}
