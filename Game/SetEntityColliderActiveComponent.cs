// Decompiled with JetBrains decompiler
// Type: SetEntityColliderActiveComponent
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using GameFramework;
using TPS.RunTime;
using UnityEngine;

#nullable disable
public class SetEntityColliderActiveComponent : EntityComponentBase
{
  public SharedPBool Active;

  public override void OnAwake(int uid) => this.Active?.SafeSetReferenceID(uid);

  public override IComponent Copy()
  {
    SetEntityColliderActiveComponent colliderActiveComponent = ReferencePool.Acquire<SetEntityColliderActiveComponent>();
    colliderActiveComponent.Active = this.Active?.Copy();
    return (IComponent) colliderActiveComponent;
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
    if ((Object) this.m_EntityObj == (Object) null || this.Active == null)
      return false;
    foreach (Collider component in this.m_EntityObj.gameObject.GetComponents<Collider>())
      component.enabled = this.Active.Value;
    return true;
  }

  public override bool OnExit() => true;
}
