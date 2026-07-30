// Decompiled with JetBrains decompiler
// Type: MapUIGuidComponent
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using GameFramework;
using System;
using System.Collections.Generic;
using TPS.RunTime;
using UnityEngine;

#nullable disable
public class MapUIGuidComponent : EntityComponentBase
{
  public SharedPInt ResID;
  public TextDestroyType destroyType = TextDestroyType.OnCharacterEnter;
  public MapUIGuidComponent.ArrowUIType arrowType;
  public SharedPBool IsOffsetRelatedToEntity;
  public SharedPVector3 Offset;
  private ITextDestroyHandler _destroyHandler;

  public override void OnAwake(int uid)
  {
    this.ResID?.SafeSetReferenceID(uid);
    this.Offset?.SafeSetReferenceID(uid);
    this.IsOffsetRelatedToEntity?.SafeSetReferenceID(uid);
  }

  public override IComponent Copy()
  {
    MapUIGuidComponent mapUiGuidComponent = ReferencePool.Acquire<MapUIGuidComponent>();
    mapUiGuidComponent.ResID = this.ResID?.Copy();
    mapUiGuidComponent.destroyType = this.destroyType;
    mapUiGuidComponent.IsOffsetRelatedToEntity = this.IsOffsetRelatedToEntity;
    mapUiGuidComponent.Offset = this.Offset?.Copy();
    mapUiGuidComponent.arrowType = this.arrowType;
    return (IComponent) mapUiGuidComponent;
  }

  public override void Clear()
  {
    SharedPInt resId = this.ResID;
    if (resId != null)
      ((IReference) resId).Release();
    SharedPVector3 offset = this.Offset;
    if (offset == null)
      return;
    ((IReference) offset).Release();
  }

  public UIArrowGuid _uiGuid { private set; get; }

  public override bool OnEnter()
  {
    if ((UnityEngine.Object) this.m_EntityObj == (UnityEngine.Object) null)
      return false;
    SharedPInt resId = this.ResID;
    int resID = resId != null ? resId.Value : 0;
    string path = (string) null;
    ref string local = ref path;
    ResourceSheetMananger.GetPath(resID, ref local);
    SharedPVector3 offset1 = this.Offset;
    Vector3 offset2 = offset1 != null ? offset1.Value : Vector3.zero;
    SharedPBool offsetRelatedToEntity = this.IsOffsetRelatedToEntity;
    if ((offsetRelatedToEntity != null ? (offsetRelatedToEntity.Value ? 1 : 0) : 0) != 0)
      offset2 = offset2.x * this.m_EntityObj.transform.right + offset2.y * this.m_EntityObj.transform.up + offset2.z * this.m_EntityObj.transform.forward;
    List<IUIArrowGuidExt> arrowDisplayExts = (List<IUIArrowGuidExt>) null;
    if ((this.arrowType & MapUIGuidComponent.ArrowUIType.Progress) == MapUIGuidComponent.ArrowUIType.Progress)
    {
      if (arrowDisplayExts == null)
        arrowDisplayExts = new List<IUIArrowGuidExt>();
      arrowDisplayExts.Add((IUIArrowGuidExt) new UIProgressArrowGuid(this.m_Entity));
    }
    if ((this.arrowType & MapUIGuidComponent.ArrowUIType.CountDown) == MapUIGuidComponent.ArrowUIType.CountDown)
    {
      if (arrowDisplayExts == null)
        arrowDisplayExts = new List<IUIArrowGuidExt>();
      arrowDisplayExts.Add((IUIArrowGuidExt) new UICountdownArrowGuid(this.m_Entity));
    }
    this._uiGuid = Singleton<UIGuidManager>.GetInstance().AddGuid(this.m_EntityObj.transform, path, offset2, arrowDisplayExts);
    this._uiGuid.UpdateFunc += (Action) (() =>
    {
      if ((UnityEngine.Object) this._uiGuid.Arrows == (UnityEngine.Object) null)
        return;
      int des = this.GetDes();
      if (des == -1)
        return;
      this._uiGuid.UpdateDistance (GameFramework.Utility.Text.Format<string>("{0}米", des.ToString()));
    });
    if (this._destroyHandler == null)
      this._destroyHandler = (ITextDestroyHandler) new TextDestroyHandler();
    this._destroyHandler.RegisterDestroyEvents(this.destroyType, this.m_Entity, this.m_EntityGO);
    this._destroyHandler.OnEntityTriggerEvent += new Action(this.OnEntityHideUI);
    this._destroyHandler.CharacterTriggerEvent += new Action(this.OnCharacterInteract);
    return true;
  }

  private int GetDes()
  {
    return this.m_Entity == null || (UnityEngine.Object) this.m_Entity.beObject == (UnityEngine.Object) null || Singleton<CharacterManager>.instance.Character == null || Singleton<CharacterManager>.instance.Character.Invalid() ? -1 : (int) Mathf.Abs(Vector3.Distance(this.m_Entity.beObject.transform.position, Singleton<CharacterManager>.instance.Character.beObject.gameObject.transform.position));
  }

  public override bool OnExit()
  {
    if (this._uiGuid != null)
      Singleton<UIGuidManager>.GetInstance().RemoveGuid(this._uiGuid);
    this.RemoveEvent();
    return true;
  }

  private void RemoveEvent()
  {
    if (this._destroyHandler == null)
      return;
    this._destroyHandler.UnregisterDestroyEvents(this.destroyType, this.m_Entity, this.m_EntityGO);
    this._destroyHandler.OnEntityTriggerEvent -= new Action(this.OnEntityHideUI);
    this._destroyHandler.CharacterTriggerEvent -= new Action(this.OnCharacterInteract);
    this._destroyHandler = (ITextDestroyHandler) null;
  }

  private void OnCharacterInteract()
  {
    if (this._uiGuid != null)
      Singleton<UIGuidManager>.GetInstance().RemoveGuid(this._uiGuid);
    this.RemoveEvent();
  }

  private void OnEntityHideUI()
  {
    if (this._uiGuid != null)
      Singleton<UIGuidManager>.GetInstance().RemoveGuid(this._uiGuid);
    if ((bool) (UnityEngine.Object) this.m_Entity?.beObject)
    {
      this.m_Entity.beObject.showInMap = false;
      this.m_Entity.beObject.showInMaxMap = false;
    }
    this.RemoveEvent();
  }

  [Flags]
  public enum ArrowUIType : byte
  {
    Default = 0,
    Progress = 1,
    CountDown = 2,
  }
}
