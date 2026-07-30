// Decompiled with JetBrains decompiler
// Type: PhysicalCollisionActiveCtrlComponent
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using GameFramework;
using TPS.RunTime;
using UnityEngine;

#nullable disable
public class PhysicalCollisionActiveCtrlComponent : EntityComponentBase
{
  public SharedPBool Active;

  public override void OnAwake(int uid) => this.Active?.SafeSetReferenceID(uid);

  public override IComponent Copy()
  {
    PhysicalCollisionActiveCtrlComponent activeCtrlComponent = ReferencePool.Acquire<PhysicalCollisionActiveCtrlComponent>();
    activeCtrlComponent.Active = this.Active?.Copy();
    return (IComponent) activeCtrlComponent;
  }

  public override void Clear()
  {
    SharedPBool active = this.Active;
    if (active == null)
      return;
    ((IReference) active).Release();
  }

  public override bool OnEnter()
  {
    if ((Object) this.m_EntityObj == (Object) null || (Object) this.m_EntityObj.PhysicalCollider == (Object) null)
      return false;
    Collider physicalCollider = this.m_EntityObj.PhysicalCollider;
    SharedPBool active = this.Active;
    int num = active != null ? (active.Value ? 1 : 0) : 0;
    physicalCollider.enabled = num != 0;
    return true;
  }

  public override bool OnExit() => true;
}
