// Decompiled with JetBrains decompiler
// Type: RigidbodyEnableComponent
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using GameFramework;
using TPS.RunTime;
using UnityEngine;

#nullable disable
public class RigidbodyEnableComponent : EntityComponentBase
{
  public SharedPBool isOpen;
  private Rigidbody rigibody;

  public override void OnAwake(int uid) => this.isOpen?.SafeSetReferenceID(uid);

  public override IComponent Copy()
  {
    RigidbodyEnableComponent rigidbodyEnableComponent = ReferencePool.Acquire<RigidbodyEnableComponent>();
    rigidbodyEnableComponent.isOpen = this.isOpen?.Copy();
    return (IComponent) rigidbodyEnableComponent;
  }

  public override void Clear()
  {
    SharedPBool isOpen = this.isOpen;
    if (isOpen == null)
      return;
    ((IReference) isOpen).Release();
  }

  public override bool OnEnter()
  {
    if (!(bool) (Object) this.m_EntityObj || this.isOpen == null)
      return false;
    if (!(bool) (Object) this.rigibody)
      this.rigibody = this.m_EntityObj.GetComponent<Rigidbody>();
    if ((bool) (Object) this.rigibody)
      this.rigibody.isKinematic = !this.isOpen.Value;
    else
      LogManager.LogError("策划 实体没有挂载刚体组件,无法进行控制");
    return true;
  }
}
