// Decompiled with JetBrains decompiler
// Type: CreateDecalComponent
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using GameFramework;
using TPS.RunTime;
using UnityEngine;

#nullable disable
public class CreateDecalComponent : EntityComponentBase
{
  public SharedPInt m_Prefab;
  public SharedPVector3 pos;
  public SharedPVector3 normal;
  public SharedPGameObject collider;

  public override void EditorInit()
  {
    this.m_Prefab = SharedPInt.Acquire();
    this.pos = SharedPVector3.Acquire();
    this.normal = SharedPVector3.Acquire();
    this.collider = SharedPGameObject.Acquire();
  }

  public override void OnAwake(int uid)
  {
    this.m_Prefab?.SafeSetReferenceID(uid);
    this.normal?.SafeSetReferenceID(uid);
    this.collider?.SafeSetReferenceID(uid);
    this.pos?.SafeSetReferenceID(uid);
  }

  public override IComponent Copy()
  {
    CreateDecalComponent createDecalComponent = ReferencePool.Acquire<CreateDecalComponent>();
    createDecalComponent.m_Prefab = this.m_Prefab?.Copy();
    createDecalComponent.normal = this.normal?.Copy();
    createDecalComponent.collider = this.collider?.Copy();
    createDecalComponent.pos = this.pos?.Copy();
    return (IComponent) createDecalComponent;
  }

  public override void Clear()
  {
    SharedPInt prefab = this.m_Prefab;
    if (prefab != null)
      ((IReference) prefab).Release();
    SharedPVector3 normal = this.normal;
    if (normal != null)
      ((IReference) normal).Release();
    SharedPGameObject collider = this.collider;
    if (collider != null)
      ((IReference) collider).Release();
    SharedPVector3 pos = this.pos;
    if (pos == null)
      return;
    ((IReference) pos).Release();
  }

  public override bool OnEnter()
  {
    if (this.collider != null && this.m_Entity != null && (Object) this.m_Entity.beObject != (Object) null && (Object) this.m_Entity.beObject.gameObject != (Object) null)
    {
      SurfaceManager instance = Singleton<SurfaceManager>.instance;
      SharedPInt prefab = this.m_Prefab;
      int surfaceID = prefab != null ? prefab.Value : 0;
      Vector3 position = this.pos.Value;
      Vector3 normal = this.normal.Value;
      GameObject collider = this.collider.Value;
      GameObject gameObject = this.m_Entity.beObject.gameObject;
      instance.SpawnEffect(surfaceID, position, normal, collider, gameObject);
    }
    return true;
  }

  public override bool OnExit() => true;
}
