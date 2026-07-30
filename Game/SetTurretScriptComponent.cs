// Decompiled with JetBrains decompiler
// Type: SetTurretScriptComponent
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using CommonInterface;
using GameFramework;
using RootMotion.Demos;
using TPS.RunTime;
using UnityEngine;

#nullable disable
public class SetTurretScriptComponent : EntityComponentBase
{
  public SharedPBeUnit TurretUnit;
  public ITransform TargetUnit;
  public IPoint Point;

  public override void OnAwake(int uid)
  {
    this.TurretUnit?.SafeSetReferenceID(uid);
    this.TargetUnit?.SafeSetReferenceID(uid);
    this.Point?.SafeSetReferenceID(uid);
  }

  public override IComponent Copy()
  {
    SetTurretScriptComponent turretScriptComponent = ReferencePool.Acquire<SetTurretScriptComponent>();
    turretScriptComponent.TurretUnit = this.TurretUnit?.Copy();
    turretScriptComponent.TargetUnit = this.TargetUnit?.Copy();
    turretScriptComponent.Point = this.Point?.Copy();
    return (IComponent) turretScriptComponent;
  }

  public override void Clear()
  {
    SharedPBeUnit turretUnit = this.TurretUnit;
    if (turretUnit != null)
      ((IReference) turretUnit).Release();
    ITransform targetUnit = this.TargetUnit;
    if (targetUnit != null)
      ((IReference) targetUnit).Release();
    IPoint point = this.Point;
    if (point == null)
      return;
    ((IReference) point).Release();
  }

  public override bool OnEnter()
  {
    BeUnit beUnit = this.TurretUnit?.GetValue() ?? this.m_Entity.OriginalCreator;
    if ((Object) beUnit.beObject == (Object) null)
    {
      LogManager.LogError($"炮台{beUnit}没有beObject");
      return false;
    }
    Turret component = beUnit.beObject.GetComponent<Turret>();
    if (!(bool) (Object) component)
    {
      LogManager.LogError($"炮台{beUnit.beObject.name}上找不到Turret脚本");
      return false;
    }
    component.targetTransform = this.TargetUnit?.GetValue();
    Turret turret = component;
    IPoint point = this.Point;
    Vector3 vector3 = point != null ? point.GetValue() : Vector3.zero;
    turret.targetPoint = vector3;
    return true;
  }

  public override bool OnExit() => true;
}
