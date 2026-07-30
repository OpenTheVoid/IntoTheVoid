// Decompiled with JetBrains decompiler
// Type: UnityGameFramework.Runtime.Entity
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using GameFramework;
using GameFramework.Entity;
using System;
using UnityEngine;

#nullable disable
namespace UnityGameFramework.Runtime;

public sealed class Entity : MonoBehaviour, IEntity
{
  private int m_Id;
  [SerializeField]
  private string m_EntityAssetName;
  private IEntityGroup m_EntityGroup;
  private EntityLogic m_EntityLogic;

  public int Id => this.m_Id;

  public string EntityAssetName => this.m_EntityAssetName;

  public object Handle => (object) this.gameObject;

  public IEntityGroup EntityGroup => this.m_EntityGroup;

  public EntityLogic Logic => this.m_EntityLogic;

  public void OnInit(
    int entityId,
    string entityAssetName,
    IEntityGroup entityGroup,
    bool isNewInstance,
    object userData)
  {
    this.m_Id = entityId;
    this.m_EntityAssetName = entityAssetName;
    if (isNewInstance)
      this.m_EntityGroup = entityGroup;
    else if (this.m_EntityGroup != entityGroup)
    {
      Log.Error("Entity group is inconsistent for non-new-instance entity.");
      return;
    }
    ShowEntityInfo showEntityInfo = (ShowEntityInfo) userData;
    System.Type entityLogicType = showEntityInfo.EntityLogicType;
    if (entityLogicType == (System.Type) null)
    {
      Log.Error("Entity logic type is invalid.");
    }
    else
    {
      if ((UnityEngine.Object) this.m_EntityLogic != (UnityEngine.Object) null)
      {
        if (this.m_EntityLogic.GetType() == entityLogicType)
        {
          this.m_EntityLogic.enabled = true;
          return;
        }
        UnityEngine.Object.Destroy((UnityEngine.Object) this.m_EntityLogic);
        this.m_EntityLogic = (EntityLogic) null;
      }
      this.m_EntityLogic = this.gameObject.GetComponent(entityLogicType) as EntityLogic;
      if ((UnityEngine.Object) this.m_EntityLogic == (UnityEngine.Object) null)
        this.m_EntityLogic = this.gameObject.AddComponent(entityLogicType) as EntityLogic;
      if ((UnityEngine.Object) this.m_EntityLogic == (UnityEngine.Object) null)
      {
        Log.Error<string>("Entity '{0}' can not add entity logic.", entityAssetName);
      }
      else
      {
        try
        {
          this.m_EntityLogic.OnInit(showEntityInfo.UserData);
        }
        catch (Exception ex)
        {
          Log.Error<int, string, Exception>("Entity '[{0}]{1}' OnInit with exception '{2}'.", this.m_Id, this.m_EntityAssetName, ex);
        }
      }
    }
  }

  public void OnPreLoad(object userData)
  {
    ShowEntityInfo showEntityInfo = (ShowEntityInfo) userData;
    try
    {
      this.m_EntityLogic.OnPreLoad(showEntityInfo.UserData);
    }
    catch (Exception ex)
    {
      Log.Error<int, string, Exception>("Entity '[{0}]{1}' OnShow with exception '{2}'.", this.m_Id, this.m_EntityAssetName, ex);
    }
  }

  public void OnRecycle()
  {
    try
    {
      this.m_EntityLogic.OnRecycle();
      this.m_EntityLogic.enabled = false;
    }
    catch (Exception ex)
    {
      Log.Error<int, string, Exception>("Entity '[{0}]{1}' OnRecycle with exception '{2}'.", this.m_Id, this.m_EntityAssetName, ex);
    }
    this.m_Id = 0;
  }

  public void OnShow(object userData)
  {
    ShowEntityInfo showEntityInfo = (ShowEntityInfo) userData;
    try
    {
      this.m_EntityLogic.OnShow(showEntityInfo.UserData);
    }
    catch (Exception ex)
    {
      Log.Error<int, string, Exception>("Entity '[{0}]{1}' OnShow with exception '{2}'.", this.m_Id, this.m_EntityAssetName, ex);
    }
  }

  public void OnShowNextFrame(object userData)
  {
    try
    {
      this.m_EntityLogic.OnShowNextFrame(userData);
    }
    catch (Exception ex)
    {
      Log.Error<int, string, Exception>("Entity '[{0}]{1}' OnShow with exception '{2}'.", this.m_Id, this.m_EntityAssetName, ex);
    }
  }

  public void OnHide(bool isShutdown, object userData)
  {
    try
    {
      this.m_EntityLogic.OnHide(isShutdown, userData);
    }
    catch (Exception ex)
    {
      Log.Error<int, string, Exception>("Entity '[{0}]{1}' OnHide with exception '{2}'.", this.m_Id, this.m_EntityAssetName, ex);
    }
  }

  public void OnAttached(IEntity childEntity, object userData)
  {
    AttachEntityInfo attachEntityInfo = (AttachEntityInfo) userData;
    try
    {
      this.m_EntityLogic.OnAttached(((UnityGameFramework.Runtime.Entity) childEntity).Logic, attachEntityInfo.ParentTransform, attachEntityInfo.UserData);
    }
    catch (Exception ex)
    {
      Log.Error<int, string, Exception>("Entity '[{0}]{1}' OnAttached with exception '{2}'.", this.m_Id, this.m_EntityAssetName, ex);
    }
  }

  public void OnDetached(IEntity childEntity, object userData)
  {
    try
    {
      this.m_EntityLogic.OnDetached(((UnityGameFramework.Runtime.Entity) childEntity).Logic, userData);
    }
    catch (Exception ex)
    {
      Log.Error<int, string, Exception>("Entity '[{0}]{1}' OnDetached with exception '{2}'.", this.m_Id, this.m_EntityAssetName, ex);
    }
  }

  public void OnAttachTo(IEntity parentEntity, object userData)
  {
    AttachEntityInfo attachEntityInfo = (AttachEntityInfo) userData;
    try
    {
      this.m_EntityLogic.OnAttachTo(((UnityGameFramework.Runtime.Entity) parentEntity).Logic, attachEntityInfo.ParentTransform, attachEntityInfo.UserData);
    }
    catch (Exception ex)
    {
      Log.Error<int, string, Exception>("Entity '[{0}]{1}' OnAttachTo with exception '{2}'.", this.m_Id, this.m_EntityAssetName, ex);
    }
    ReferencePool.Release((IReference) attachEntityInfo);
  }

  public void OnDetachFrom(IEntity parentEntity, object userData)
  {
    try
    {
      this.m_EntityLogic.OnDetachFrom(((UnityGameFramework.Runtime.Entity) parentEntity).Logic, userData);
    }
    catch (Exception ex)
    {
      Log.Error<int, string, Exception>("Entity '[{0}]{1}' OnDetachFrom with exception '{2}'.", this.m_Id, this.m_EntityAssetName, ex);
    }
  }

  public void OnUpdate(float elapseSeconds, float realElapseSeconds)
  {
    try
    {
      this.m_EntityLogic.OnUpdate(elapseSeconds, realElapseSeconds);
    }
    catch (Exception ex)
    {
      Log.Error<int, string, Exception>("Entity '[{0}]{1}' OnUpdate with exception '{2}'.", this.m_Id, this.m_EntityAssetName, ex);
    }
  }

  public void OnBeforeDestroy() => this.m_EntityLogic.OnBeforeDestroy();
}
