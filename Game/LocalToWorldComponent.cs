// Decompiled with JetBrains decompiler
// Type: LocalToWorldComponent
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using GameFramework;
using TPS.RunTime;
using UnityEngine;

#nullable disable
public class LocalToWorldComponent : SkillComponentBase
{
  public SharedPVector3 LocalPosition;
  public SharedPVector3 Euler;
  public SharedPVector3 R_WorldPosition;

  public override void OnAwake(int uid)
  {
    this.LocalPosition?.SafeSetReferenceID(uid);
    this.Euler?.SafeSetReferenceID(uid);
    this.R_WorldPosition?.SafeSetReferenceID(uid);
  }

  public override IComponent Copy()
  {
    LocalToWorldComponent toWorldComponent = ReferencePool.Acquire<LocalToWorldComponent>();
    toWorldComponent.LocalPosition = this.LocalPosition?.Copy();
    toWorldComponent.Euler = this.Euler?.Copy();
    toWorldComponent.R_WorldPosition = this.R_WorldPosition?.Copy();
    return (IComponent) toWorldComponent;
  }

  public override void Clear()
  {
    SharedPVector3 localPosition = this.LocalPosition;
    if (localPosition != null)
      ((IReference) localPosition).Release();
    SharedPVector3 euler = this.Euler;
    if (euler != null)
      ((IReference) euler).Release();
    SharedPVector3 rWorldPosition = this.R_WorldPosition;
    if (rWorldPosition == null)
      return;
    ((IReference) rWorldPosition).Release();
  }

  public override bool OnEnter()
  {
    if (this.LocalPosition == null || this.Euler == null)
      return false;
    Vector3 vector3 = this.LocalPosition.GetValue();
    this.R_WorldPosition?.SetValue(Quaternion.Euler(this.Euler.GetValue()) * vector3);
    return true;
  }

  public override bool OnExit() => true;
}
