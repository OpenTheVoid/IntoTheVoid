// Decompiled with JetBrains decompiler
// Type: CommonGetAttachPointComponent
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using GameFramework;
using System;
using System.Collections.Generic;
using TPS.RunTime;
using UnityEngine;

#nullable disable
public class CommonGetAttachPointComponent : CommonComponentBase
{
  public CommonGetAttachPointComponent.GetPointType T_GetAttachPointType;
  public SharedPBeUnit BeUnit;
  public SharedPBeUnitList BeUnitList;
  public CommonGetAttachPointComponent.IGetAttachPoint GetAttachPointFunc;
  public SharedPGameObject R_AttachPoint;
  public SharedPGameObjectList R_AttachPointList;

  public override void EditorInit()
  {
    this.BeUnit = SharedPBeUnit.Acquire();
    this.BeUnitList = SharedPBeUnitList.Acquire();
    this.R_AttachPoint = SharedPGameObject.Acquire();
    this.R_AttachPointList = SharedPGameObjectList.Acquire();
  }

  public override void OnAwake(int uid)
  {
    this.BeUnit?.SafeSetReferenceID(uid);
    this.BeUnitList?.SafeSetReferenceID(uid);
    this.R_AttachPointList?.SafeSetReferenceID(uid);
    this.GetAttachPointFunc?.SafeSetReferenceID(uid);
    this.R_AttachPoint?.SafeSetReferenceID(uid);
  }

  public override IComponent Copy()
  {
    CommonGetAttachPointComponent attachPointComponent = ReferencePool.Acquire<CommonGetAttachPointComponent>();
    attachPointComponent.BeUnit = this.BeUnit?.Copy();
    attachPointComponent.BeUnitList = this.BeUnitList?.Copy();
    attachPointComponent.R_AttachPointList = this.R_AttachPointList?.Copy();
    attachPointComponent.GetAttachPointFunc = this.GetAttachPointFunc?.Copy();
    attachPointComponent.R_AttachPoint = this.R_AttachPoint?.Copy();
    attachPointComponent.T_GetAttachPointType = this.T_GetAttachPointType;
    return (IComponent) attachPointComponent;
  }

  public override void Clear()
  {
    SharedPBeUnit beUnit = this.BeUnit;
    if (beUnit != null)
      ((IReference) beUnit).Release();
    SharedPBeUnitList beUnitList = this.BeUnitList;
    if (beUnitList != null)
      ((IReference) beUnitList).Release();
    SharedPGameObjectList rAttachPointList = this.R_AttachPointList;
    if (rAttachPointList != null)
      ((IReference) rAttachPointList).Release();
    CommonGetAttachPointComponent.IGetAttachPoint getAttachPointFunc = this.GetAttachPointFunc;
    if (getAttachPointFunc != null)
      ((IReference) getAttachPointFunc).Release();
    SharedPGameObject rAttachPoint = this.R_AttachPoint;
    if (rAttachPoint == null)
      return;
    ((IReference) rAttachPoint).Release();
  }

  public override bool OnEnter()
  {
    this.R_AttachPoint?.SetValue((GameObject) null);
    this.R_AttachPointList?.SetValue((List<GameObject>) null);
    TPS.RunTime.BeUnit unit = this.BeUnit?.GetValue();
    List<TPS.RunTime.BeUnit> units = this.BeUnitList?.GetValue();
    if (unit == null && units == null)
      return true;
    switch (this.T_GetAttachPointType)
    {
      case CommonGetAttachPointComponent.GetPointType.OneToOne:
        this.HandleOneToOne(unit);
        break;
      case CommonGetAttachPointComponent.GetPointType.ListToList:
        this.HandleListToList(units);
        break;
      case CommonGetAttachPointComponent.GetPointType.OneToAll:
        this.HandleOneToAll(unit);
        break;
      case CommonGetAttachPointComponent.GetPointType.ListToAll:
        this.HandleListToAll(units);
        break;
    }
    return true;
  }

  private void HandleOneToOne(TPS.RunTime.BeUnit unit)
  {
    if (this.GetAttachPointFunc == null || unit == null)
      return;
    this.R_AttachPoint?.SetValue(this.GetAttachPointFunc.Invoke(unit));
  }

  private void HandleListToList(List<TPS.RunTime.BeUnit> units)
  {
    if (units == null || units.Count == 0 || this.GetAttachPointFunc == null)
      return;
    List<GameObject> gameObjectList = new List<GameObject>(units.Count);
    foreach (TPS.RunTime.BeUnit unit in units)
    {
      if (unit != null)
      {
        GameObject gameObject = this.GetAttachPointFunc.Invoke(unit) ?? unit?.beObject?.HurtBox?.gameObject;
        if (gameObject != null)
          gameObjectList.Add(gameObject);
      }
    }
    this.R_AttachPointList?.SetValue(gameObjectList);
  }

  private void HandleOneToAll(TPS.RunTime.BeUnit unit)
  {
    if (unit == null)
      return;
    BeAttachPointUnit[] weaknessGroup = CommonGetAttachPointComponent.GetWeaknessGroup(unit);
    if (weaknessGroup == null)
      return;
    this.R_AttachPointList?.SetValue(this.CollectValidGameObjects(weaknessGroup));
  }

  private void HandleListToAll(List<TPS.RunTime.BeUnit> units)
  {
    if (units == null)
      return;
    List<GameObject> gameObjectList = new List<GameObject>();
    foreach (TPS.RunTime.BeUnit unit in units)
    {
      if (unit != null)
      {
        BeAttachPointUnit[] weaknessGroup = CommonGetAttachPointComponent.GetWeaknessGroup(unit);
        if (weaknessGroup != null)
          gameObjectList.AddRange((IEnumerable<GameObject>) this.CollectValidGameObjects(weaknessGroup));
      }
    }
    this.R_AttachPointList?.SetValue(gameObjectList);
  }

  public static BeAttachPointUnit[] GetWeaknessGroup(TPS.RunTime.BeUnit unit)
  {
    BeAttachPointUnit[] weaknessGroup;
    switch (unit)
    {
      case EnemyUnit enemyUnit:
        weaknessGroup = enemyUnit.GetAttachPoints();
        break;
      case InteractiveUnit interactiveUnit:
        weaknessGroup = interactiveUnit.GetAttachPoints();
        break;
      default:
        weaknessGroup = (BeAttachPointUnit[]) null;
        break;
    }
    return weaknessGroup;
  }

  private List<GameObject> CollectValidGameObjects(BeAttachPointUnit[] weaknesses)
  {
    List<GameObject> gameObjectList = new List<GameObject>();
    foreach (BeAttachPointUnit weakness in weaknesses)
    {
      if (weakness != null && weakness.BeHitBox.hurtCollider.enabled)
      {
        GameObject gameObject = weakness.GetGameObject();
        if (gameObject != null)
          gameObjectList.Add(gameObject);
      }
    }
    return gameObjectList;
  }

  public override bool OnExit() => true;

  public enum GetPointType
  {
    OneToOne,
    ListToList,
    OneToAll,
    ListToAll,
  }

  public interface IGetAttachPoint : 
    IDynamicReference,
    IDynamicCopy<CommonGetAttachPointComponent.IGetAttachPoint>,
    IReference
  {
    GameObject Invoke(TPS.RunTime.BeUnit beUnit);
  }

  public class GetAttachPointByPointType : 
    CommonGetAttachPointComponent.IGetAttachPoint,
    IDynamicReference,
    IDynamicCopy<CommonGetAttachPointComponent.IGetAttachPoint>,
    IReference
  {
    public TPSData.PointType PointType;

    public void SafeSetReferenceID(int uid)
    {
    }

    public CommonGetAttachPointComponent.IGetAttachPoint Copy()
    {
      CommonGetAttachPointComponent.GetAttachPointByPointType pointByPointType = ReferencePool.Acquire<CommonGetAttachPointComponent.GetAttachPointByPointType>();
      pointByPointType.PointType = this.PointType;
      return (CommonGetAttachPointComponent.IGetAttachPoint) pointByPointType;
    }

    public void Clear()
    {
    }

    public GameObject Invoke(TPS.RunTime.BeUnit beUnit)
    {
      return beUnit?.beObject?.GetPointGameObject(this.PointType);
    }
  }

  public class GetAttachPointByID : 
    CommonGetAttachPointComponent.IGetAttachPoint,
    IDynamicReference,
    IDynamicCopy<CommonGetAttachPointComponent.IGetAttachPoint>,
    IReference
  {
    public SharedPInt ID;

    public void SafeSetReferenceID(int uid) => this.ID?.SafeSetReferenceID(uid);

    public CommonGetAttachPointComponent.IGetAttachPoint Copy()
    {
      CommonGetAttachPointComponent.GetAttachPointByID getAttachPointById = ReferencePool.Acquire<CommonGetAttachPointComponent.GetAttachPointByID>();
      getAttachPointById.ID = this.ID?.Copy();
      return (CommonGetAttachPointComponent.IGetAttachPoint) getAttachPointById;
    }

    public void Clear()
    {
      SharedPInt id = this.ID;
      if (id == null)
        return;
      ((IReference) id).Release();
    }

    public GameObject Invoke(TPS.RunTime.BeUnit beUnit)
    {
      if (beUnit == null || this.ID == null)
        return (GameObject) null;
      BeAttachPointUnit[] weaknessGroup = CommonGetAttachPointComponent.GetWeaknessGroup(beUnit);
      if (weaknessGroup == null)
        return (GameObject) null;
      return Array.Find<BeAttachPointUnit>(weaknessGroup, (Predicate<BeAttachPointUnit>) (w => w != null && w.ExcelID == this.ID.Value))?.GetGameObject();
    }
  }

  public class GetHurtBoxByPointType : 
    CommonGetAttachPointComponent.IGetAttachPoint,
    IDynamicReference,
    IDynamicCopy<CommonGetAttachPointComponent.IGetAttachPoint>,
    IReference
  {
    public TPSData.PointType PointType;

    public void SafeSetReferenceID(int uid)
    {
    }

    public CommonGetAttachPointComponent.IGetAttachPoint Copy()
    {
      CommonGetAttachPointComponent.GetHurtBoxByPointType hurtBoxByPointType = ReferencePool.Acquire<CommonGetAttachPointComponent.GetHurtBoxByPointType>();
      hurtBoxByPointType.PointType = this.PointType;
      return (CommonGetAttachPointComponent.IGetAttachPoint) hurtBoxByPointType;
    }

    public void Clear()
    {
    }

    private GameObject GetAttachPointCore(TPS.RunTime.BeUnit beUnit, Func<BeAttachPointUnit, bool> predicate)
    {
      if (beUnit == null)
        return (GameObject) null;
      BeAttachPointUnit[] weaknessGroup = CommonGetAttachPointComponent.GetWeaknessGroup(beUnit);
      if (weaknessGroup == null)
        return (GameObject) null;
      return Array.Find<BeAttachPointUnit>(weaknessGroup, (Predicate<BeAttachPointUnit>) (w => w != null && w.BeHitBox != null && predicate(w)))?.GetGameObject();
    }

    public GameObject Invoke(TPS.RunTime.BeUnit beUnit)
    {
      return this.GetAttachPointCore(beUnit, (Func<BeAttachPointUnit, bool>) (w => w.BeHitBox.name.Equals(this.PointType.ToString())));
    }
  }
}
