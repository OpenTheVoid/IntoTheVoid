// Decompiled with JetBrains decompiler
// Type: GetCurrObjRotationComponent
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using GameFramework;
using TPS.RunTime;
using UnityEngine;

#nullable disable
public class GetCurrObjRotationComponent : EntityComponentBase
{
  public SharedPVector3 rotation;

  public override void EditorInit() => this.rotation = SharedPVector3.Acquire();

  public override void OnAwake(int uid) => this.rotation?.SafeSetReferenceID(uid);

  public override IComponent Copy()
  {
    GetCurrObjRotationComponent rotationComponent = ReferencePool.Acquire<GetCurrObjRotationComponent>();
    rotationComponent.rotation = this.rotation?.Copy();
    return (IComponent) rotationComponent;
  }

  public override void Clear()
  {
    SharedPVector3 rotation = this.rotation;
    if (rotation == null)
      return;
    ((IReference) rotation).Release();
  }

  public override bool OnEnter()
  {
    Vector3 eulerAngles = this.m_EntityGO.transform.eulerAngles;
    this.rotation.SetValue(new Vector3(eulerAngles.x, eulerAngles.y, eulerAngles.z));
    return true;
  }

  public override bool OnExit() => true;
}
