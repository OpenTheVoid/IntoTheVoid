// Decompiled with JetBrains decompiler
// Type: BuffModifyEnemyScaleComponent
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using GameFramework;
using TPS.RunTime;
using UnityEngine;

#nullable disable
public class BuffModifyEnemyScaleComponent : BuffComponentBase
{
  public DynSharedPFixedVector3 targetScale = new DynSharedPFixedVector3();
  public SharedPBool isRecover;
  private Vector3 oriScale = Vector3.back;

  public override void OnAwake(int uid)
  {
    this.targetScale?.SafeSetReferenceID(uid);
    this.isRecover?.SafeSetReferenceID(uid);
  }

  public override IComponent Copy()
  {
    BuffModifyEnemyScaleComponent enemyScaleComponent = ReferencePool.Acquire<BuffModifyEnemyScaleComponent>();
    enemyScaleComponent.targetScale = (DynSharedPFixedVector3) this.targetScale?.Copy();
    enemyScaleComponent.isRecover = this.isRecover?.Copy();
    return (IComponent) enemyScaleComponent;
  }

  public override void Clear()
  {
    DynSharedPFixedVector3 targetScale = this.targetScale;
    if (targetScale != null)
      ((IReference) targetScale).Release();
    SharedPBool isRecover = this.isRecover;
    if (isRecover == null)
      return;
    ((IReference) isRecover).Release();
  }

  public override bool OnEnter()
  {
    if (this.m_BuffTarget != null && (Object) this.m_BuffTarget.beObject != (Object) null && this.m_BuffTarget is EnemyUnit)
    {
      if (this.oriScale == Vector3.back)
        this.oriScale = this.m_BuffTarget.beObject.transform.localScale;
      this.m_BuffTarget.beObject.SetLocalScale(this.targetScale.Value);
    }
    return true;
  }

  public override bool OnExit()
  {
    if (this.isRecover.Value && this.oriScale != Vector3.back && this.m_BuffTarget != null && (Object) this.m_BuffTarget.beObject != (Object) null)
      this.m_BuffTarget.beObject.SetLocalScale(this.oriScale);
    return true;
  }
}
