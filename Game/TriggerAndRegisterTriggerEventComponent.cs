// Decompiled with JetBrains decompiler
// Type: TriggerAndRegisterTriggerEventComponent
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using GameFramework;
using TPS.RunTime;
using UnityEngine;

#nullable disable
public class TriggerAndRegisterTriggerEventComponent : EntityComponentBase
{
  public CollisionType pCollisionType;
  public SharedPBool ForceUpdate;
  public SharedPInt interacterCount;
  public SharedPBool register;
  private TriggerEnterHandler triggerEnterHandler;

  public override void EditorInit()
  {
    this.ForceUpdate = SharedPBool.Acquire();
    this.ForceUpdate.Value = true;
    this.interacterCount = SharedPInt.Acquire();
    this.interacterCount.Value = 50;
    this.register = SharedPBool.Acquire();
    this.register.Value = true;
    this.pCollisionType.EditorInit();
  }

  public override void OnAwake(int uid)
  {
    this.pCollisionType.SafeSetReferenceID(uid);
    this.ForceUpdate?.SafeSetReferenceID(uid);
    this.interacterCount?.SafeSetReferenceID(uid);
    this.register?.SafeSetReferenceID(uid);
  }

  public override IComponent Copy()
  {
    TriggerAndRegisterTriggerEventComponent triggerEventComponent = ReferencePool.Acquire<TriggerAndRegisterTriggerEventComponent>();
    triggerEventComponent.pCollisionType = this.pCollisionType.Copy();
    triggerEventComponent.ForceUpdate = this.ForceUpdate?.Copy();
    triggerEventComponent.interacterCount = this.interacterCount?.Copy();
    triggerEventComponent.register = this.register?.Copy();
    return (IComponent) triggerEventComponent;
  }

  public override void Clear()
  {
    this.pCollisionType.Release();
    SharedPBool forceUpdate = this.ForceUpdate;
    if (forceUpdate != null)
      ((IReference) forceUpdate).Release();
    SharedPInt interacterCount = this.interacterCount;
    if (interacterCount != null)
      ((IReference) interacterCount).Release();
    SharedPBool register = this.register;
    if (register == null)
      return;
    ((IReference) register).Release();
  }

  public override bool OnEnter()
  {
    this.TriggerComponentOnEnter(this);
    this.RegisterTriggerEventComponentOnEnter(this);
    return base.OnEnter();
  }

  public override bool OnExit()
  {
    if ((Object) this.triggerEnterHandler != (Object) null)
      this.triggerEnterHandler.enable = false;
    return base.OnExit();
  }

  private void TriggerComponentOnEnter(TriggerAndRegisterTriggerEventComponent com)
  {
    if (com == null)
      LogManager.LogError($"Com == null {this.OwnerExcelID}");
    else if ((Object) com.m_EntityObj == (Object) null)
    {
      LogManager.LogError($"Com == null {this.OwnerExcelID}");
    }
    else
    {
      if ((Object) com.m_EntityObj.TriggerCollider != (Object) null)
      {
        if (this.ForceUpdate == null || !this.ForceUpdate.Value)
          return;
        Object.DestroyImmediate((Object) com.m_EntityObj.TriggerCollider);
      }
      EntityObject mEntityObj = com.m_EntityObj;
      CollisionType pCollisionType = com.pCollisionType;
      SharedPVector3 dynamicCenter = pCollisionType.dynamicCenter;
      Vector3 vector3 = dynamicCenter != null ? dynamicCenter.Value : pCollisionType.center;
      Collider collider;
      switch (pCollisionType.type)
      {
        case ColliderType.BoxCollider:
          collider = (Collider) mEntityObj.gameObject.SafeAddComponent<BoxCollider>();
          collider.enabled = true;
          collider.isTrigger = true;
          (collider as BoxCollider).center = vector3;
          (collider as BoxCollider).size = pCollisionType.Size;
          break;
        case ColliderType.CapsuleCollider:
          collider = (Collider) mEntityObj.gameObject.SafeAddComponent<CapsuleCollider>();
          collider.enabled = true;
          collider.isTrigger = true;
          (collider as CapsuleCollider).center = vector3;
          (collider as CapsuleCollider).radius = pCollisionType.radius;
          (collider as CapsuleCollider).height = pCollisionType.height.Value;
          (collider as CapsuleCollider).direction = pCollisionType.direction;
          break;
        case ColliderType.SphereCollider:
          collider = (Collider) mEntityObj.gameObject.SafeAddComponent<SphereCollider>();
          collider.enabled = true;
          collider.isTrigger = true;
          (collider as SphereCollider).center = vector3;
          (collider as SphereCollider).radius = pCollisionType.radius;
          break;
        default:
          return;
      }
      com.m_EntityObj.TriggerCollider = collider;
    }
  }

  private void RegisterTriggerEventComponentOnEnter(TriggerAndRegisterTriggerEventComponent com)
  {
    GameObject gameObject = com.m_EntityObj.gameObject;
    Collider[] components = gameObject.GetComponents<Collider>();
    if (components == null)
    {
      LogManager.ECLogError((EntityComponentBase) com, "[触发监听组件] ---> RegisterTriggerEventComponent <--- /n 配置错误, 缺少 Collider!");
    }
    else
    {
      bool flag = false;
      for (int index = 0; index < components.Length; ++index)
        flag |= components[index].isTrigger;
      if (!flag)
        LogManager.ECLogError((EntityComponentBase) com, "[触发监听组件] ---> RegisterTriggerEventComponent <--- /n 配置错误, 缺少 Collider 触发器!");
      this.triggerEnterHandler = gameObject.SafeAddComponent<TriggerEnterHandler>();
      this.triggerEnterHandler.enable = true;
      if (this.register != null)
        this.triggerEnterHandler.enable = this.register.Value;
      this.triggerEnterHandler.OnAttach(this.m_Entity);
      com.m_Entity.SetAttrValue(EntityAttr.AttrType.CurInteractCount, 0.0f);
      if (com.interacterCount == null)
        com.m_Entity.SetAttrValue(EntityAttr.AttrType.InteractCount, 1f);
      else
        com.m_Entity.SetAttrValue(EntityAttr.AttrType.InteractCount, (float) com.interacterCount.Value);
    }
  }
}
