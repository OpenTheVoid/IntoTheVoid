// Decompiled with JetBrains decompiler
// Type: ResetRigibodyRotationComponent
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using GameFramework;
using TPS.RunTime;
using UnityEngine;

#nullable disable
public class ResetRigibodyRotationComponent : SkillComponentBase
{
  public override void OnAwake(int uid)
  {
  }

  public override IComponent Copy()
  {
    return (IComponent) ReferencePool.Acquire<ResetRigibodyRotationComponent>();
  }

  public override void Clear()
  {
  }

  public override bool OnEnter()
  {
    if ((Object) this.m_Caster.beObject != (Object) null)
    {
      this.m_Caster.beObject.transform.localEulerAngles = this.m_Caster.beObject.transform.localEulerAngles.WithX(0.0f).WithZ(0.0f);
      Rigidbody component = this.m_Caster.beObject.transform.GetComponent<Rigidbody>();
      if ((Object) component != (Object) null)
        component.velocity = Vector3.zero;
    }
    return true;
  }

  public override bool OnExit() => true;
}
