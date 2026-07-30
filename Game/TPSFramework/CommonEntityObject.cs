// Decompiled with JetBrains decompiler
// Type: TPSFramework.CommonEntityObject
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using GameFramework;
using System.Diagnostics;
using TPS.RunTime;
using UnityEngine;

#nullable disable
namespace TPSFramework;

public class CommonEntityObject : BaseObject
{
  protected CommonEntityData entityData { get; set; }

  public int Id => this.Entity.Id;

  public Transform ParentTransform { get; private set; }

  protected internal override void OnInit(object userData)
  {
    base.OnInit(userData);
    this.ParentTransform = this.CachedTransform.parent;
  }

  protected internal override void OnRecycle()
  {
    this.OnObjectRecycle();
    CommonEntityData entityData = this.entityData;
    if (entityData != null)
      ((IReference) entityData).Release();
    this.entityData = (CommonEntityData) null;
  }

  protected override void OnDestroy()
  {
  }

  protected internal override void OnShow(object userData)
  {
    base.OnShow(userData);
    this.OnShowAfter(userData);
  }

  protected virtual void OnShowAfter(object userData)
  {
    if (!(userData is CommonEntityData commonEntityData))
      return;
    this.entityData = commonEntityData;
    commonEntityData.BeObject = this;
    this.CachedTransform.SetLocalPositionAndRotation(this.entityData.Position, this.entityData.Rotation);
    if (commonEntityData == null)
      return;
    CreateBeObjectSuccessCallback onShowEntity = commonEntityData.OnShowEntity;
    if (onShowEntity == null)
      return;
    onShowEntity(this);
  }

  [Conditional("ENABLE_LOG")]
  [Conditional("ENABLE_DEBUG_LOG")]
  [Conditional("ENABLE_DEBUG_AND_ABOVE_LOG")]
  public void SetName(int id)
  {
    this.Name = GameFramework.Utility.Text.Format<string>("[Entity {0}]", this.Id.ToString());
  }

  protected internal override void OnHide(bool isShutdown, object userData)
  {
    this.OnHideSetParent();
    base.OnHide(isShutdown, userData);
  }

  protected virtual void OnHideSetParent()
  {
    if (!((Object) this.ParentTransform != (Object) null) || !((Object) this.ParentTransform.gameObject != (Object) null) || !((Object) this.CachedTransform != (Object) null))
      return;
    this.CachedTransform.SetParent(this.ParentTransform);
  }

  public void HideOn() => EntityExtension.HideCommonEntity((BaseObject) this);
}
