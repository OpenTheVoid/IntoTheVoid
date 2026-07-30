// Decompiled with JetBrains decompiler
// Type: GetTrigerBeUnitComponent
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using GameFramework;
using Opsive.UltimateCharacterController.Game;
using RootMotion;
using System.Collections.Generic;
using TPS.RunTime;
using TPSData;
using Unity.Profiling;
using UnityEngine;

#nullable disable
public class GetTrigerBeUnitComponent : EntityComponentBase
{
  public GetTrigerBeUnitComponent.TriggerEvent m_TriggerEvent;
  public SharedPBeUnit R_TriggerBeUnit;
  public SharedPBeUnitList R_TriggerEntityUnit;
  public SharedPBeUnitList R_FitterBeUnitList;
  public SharedPBeUnitList R_TriggerBeUnitList;
  public SharedPGameObject R_TriggerGameObject;
  public SharedPGameObjectList R_FitterGameObjectList;
  public SharedPGameObjectList R_TriggerGameObjectList;
  public SharedPVector3 R_TriggerPosition;
  public GetTrigerBeUnitComponent.IFitterInterface Fitter;
  public MyLayerMask m_ImpactLayers = (MyLayerMask) LayerManager.Default;
  private static readonly ProfilerMarker s_PreparePerfMarker = new ProfilerMarker(nameof (GetTrigerBeUnitComponent));

  public override void EditorInit()
  {
    this.R_TriggerBeUnit = SharedPBeUnit.Acquire();
    this.R_FitterBeUnitList = SharedPBeUnitList.Acquire();
    this.R_TriggerBeUnitList = SharedPBeUnitList.Acquire();
    this.R_TriggerGameObject = SharedPGameObject.Acquire();
    this.R_FitterGameObjectList = SharedPGameObjectList.Acquire();
    this.R_TriggerGameObjectList = SharedPGameObjectList.Acquire();
    this.R_TriggerPosition = SharedPVector3.Acquire();
  }

  public override void OnAwake(int uid)
  {
    this.R_TriggerBeUnit?.SafeSetReferenceID(uid);
    this.R_TriggerGameObject?.SafeSetReferenceID(uid);
    this.R_TriggerPosition?.SafeSetReferenceID(uid);
    this.Fitter?.SafeSetReferenceID(uid);
    this.R_TriggerBeUnitList?.SafeSetReferenceID(uid);
    this.R_TriggerGameObjectList?.SafeSetReferenceID(uid);
    this.R_FitterBeUnitList?.SafeSetReferenceID(uid);
    this.R_FitterGameObjectList?.SafeSetReferenceID(uid);
    this.R_TriggerEntityUnit?.SafeSetReferenceID(uid);
  }

  public override IComponent Copy()
  {
    GetTrigerBeUnitComponent trigerBeUnitComponent = ReferencePool.Acquire<GetTrigerBeUnitComponent>();
    trigerBeUnitComponent.m_TriggerEvent = this.m_TriggerEvent;
    trigerBeUnitComponent.R_TriggerBeUnit = this.R_TriggerBeUnit?.Copy();
    trigerBeUnitComponent.R_TriggerGameObject = this.R_TriggerGameObject?.Copy();
    trigerBeUnitComponent.R_TriggerPosition = this.R_TriggerPosition?.Copy();
    trigerBeUnitComponent.Fitter = this.Fitter?.Copy();
    trigerBeUnitComponent.R_TriggerBeUnitList = this.R_TriggerBeUnitList?.Copy();
    trigerBeUnitComponent.R_TriggerGameObjectList = this.R_TriggerGameObjectList?.Copy();
    trigerBeUnitComponent.R_FitterBeUnitList = this.R_FitterBeUnitList?.Copy();
    trigerBeUnitComponent.R_FitterGameObjectList = this.R_FitterGameObjectList?.Copy();
    trigerBeUnitComponent.m_ImpactLayers = this.m_ImpactLayers;
    trigerBeUnitComponent.R_TriggerEntityUnit = this.R_TriggerEntityUnit?.Copy();
    return (IComponent) trigerBeUnitComponent;
  }

  public override void Clear()
  {
    SharedPBeUnit rTriggerBeUnit = this.R_TriggerBeUnit;
    if (rTriggerBeUnit != null)
      ((IReference) rTriggerBeUnit).Release();
    SharedPGameObject triggerGameObject = this.R_TriggerGameObject;
    if (triggerGameObject != null)
      ((IReference) triggerGameObject).Release();
    SharedPVector3 rTriggerPosition = this.R_TriggerPosition;
    if (rTriggerPosition != null)
      ((IReference) rTriggerPosition).Release();
    GetTrigerBeUnitComponent.IFitterInterface fitter = this.Fitter;
    if (fitter != null)
      ((IReference) fitter).Release();
    SharedPBeUnitList triggerBeUnitList = this.R_TriggerBeUnitList;
    if (triggerBeUnitList != null)
      ((IReference) triggerBeUnitList).Release();
    SharedPGameObjectList triggerGameObjectList = this.R_TriggerGameObjectList;
    if (triggerGameObjectList != null)
      ((IReference) triggerGameObjectList).Release();
    SharedPBeUnitList fitterBeUnitList = this.R_FitterBeUnitList;
    if (fitterBeUnitList != null)
      ((IReference) fitterBeUnitList).Release();
    SharedPGameObjectList fitterGameObjectList = this.R_FitterGameObjectList;
    if (fitterGameObjectList != null)
      ((IReference) fitterGameObjectList).Release();
    SharedPBeUnitList triggerEntityUnit = this.R_TriggerEntityUnit;
    if (triggerEntityUnit == null)
      return;
    ((IReference) triggerEntityUnit).Release();
  }

  public override bool OnEnter()
  {
    using (GetTrigerBeUnitComponent.s_PreparePerfMarker.Auto())
    {
      this.R_TriggerBeUnit?.SetValue((BeUnit) null);
      if (this.m_Entity == null || (Object) this.m_EntityObj == (Object) null)
        return false;
      BeUnit returnValue = (BeUnit) null;
      GameObject returnObj = (GameObject) null;
      Vector3 zero = Vector3.zero;
      List<BeUnit> fitterBeUnits = (List<BeUnit>) null;
      List<GameObject> fitterGameObjects = (List<GameObject>) null;
      List<BeUnit> allBeUnit = (List<BeUnit>) null;
      List<BeUnit> entityUnits = (List<BeUnit>) null;
      List<GameObject> allGameObjects = (List<GameObject>) null;
      bool tryGetEventArg = false;
      switch (this.m_TriggerEvent)
      {
        case GetTrigerBeUnitComponent.TriggerEvent.OnEnter:
        case GetTrigerBeUnitComponent.TriggerEvent.OnLeave:
          fitterBeUnits = this.TryGetBeUnits(tryGetEventArg, fitterBeUnits, ref fitterGameObjects, ref allBeUnit, ref entityUnits, ref allGameObjects, ref zero, ref returnValue, ref returnObj);
          break;
        case GetTrigerBeUnitComponent.TriggerEvent.OnCharacterEnter:
        case GetTrigerBeUnitComponent.TriggerEvent.OnCharacterExit:
          fitterBeUnits = this.TryGetCharacter(tryGetEventArg, fitterBeUnits, ref fitterGameObjects, ref allBeUnit, ref entityUnits, ref allGameObjects, ref zero, ref returnValue, ref returnObj);
          break;
        case GetTrigerBeUnitComponent.TriggerEvent.OnDropTrigger:
          fitterBeUnits = this.DropTryGetBeUnits(tryGetEventArg, fitterBeUnits, ref fitterGameObjects, ref allBeUnit, ref entityUnits, ref allGameObjects, ref zero, ref returnValue, ref returnObj);
          break;
      }
      this.R_TriggerGameObject?.SetValue(returnObj);
      this.R_TriggerBeUnit?.SetValue(returnValue);
      this.R_TriggerEntityUnit?.SetValue(entityUnits);
      this.R_FitterBeUnitList?.SetValue(fitterBeUnits);
      this.R_FitterGameObjectList?.SetValue(fitterGameObjects);
      this.R_TriggerBeUnitList?.SetValue(allBeUnit);
      this.R_TriggerGameObjectList?.SetValue(allGameObjects);
      this.R_TriggerPosition?.SetValue(zero);
    }
    return true;
  }

  private List<BeUnit> DropTryGetBeUnits(
    bool tryGetEventArg,
    List<BeUnit> fitterBeUnits,
    ref List<GameObject> fitterGameObjects,
    ref List<BeUnit> allBeUnit,
    ref List<BeUnit> entityUnits,
    ref List<GameObject> allGameObjects,
    ref Vector3 colliderPos,
    ref BeUnit returnValue,
    ref GameObject returnObj)
  {
    EventParams.OnDrop onDrop = new EventParams.OnDrop();
    tryGetEventArg = this.m_Entity.TryGetEventArg<EventParams.OnDrop>(EntityTriggerType.OnDropTriggerEnter, out onDrop);
    if (tryGetEventArg)
      returnValue = onDrop.Owner;
    return (List<BeUnit>) null;
  }

  private List<BeUnit> TryGetBeUnits(
    bool tryGetEventArg,
    List<BeUnit> fitterBeUnits,
    ref List<GameObject> fitterGameObjects,
    ref List<BeUnit> allBeUnit,
    ref List<BeUnit> entityUnits,
    ref List<GameObject> allGameObjects,
    ref Vector3 colliderPos,
    ref BeUnit returnValue,
    ref GameObject returnObj)
  {
    EventParams.OnTrigger onTrigger = new EventParams.OnTrigger();
    switch (this.m_TriggerEvent)
    {
      case GetTrigerBeUnitComponent.TriggerEvent.OnEnter:
        tryGetEventArg = this.m_Entity.TryGetEventArg<EventParams.OnTrigger>(EntityTriggerType.OnEnter, out onTrigger);
        break;
      case GetTrigerBeUnitComponent.TriggerEvent.OnLeave:
        tryGetEventArg = this.m_Entity.TryGetEventArg<EventParams.OnTrigger>(EntityTriggerType.OnLeave, out onTrigger);
        break;
    }
    if (tryGetEventArg && onTrigger.CacheColliders.Count > 0)
    {
      if (this.R_FitterBeUnitList != null)
        fitterBeUnits = new List<BeUnit>();
      if (this.R_FitterGameObjectList != null)
        fitterGameObjects = new List<GameObject>();
      if (this.R_TriggerBeUnitList != null)
        allBeUnit = new List<BeUnit>();
      if (this.R_TriggerEntityUnit != null)
        entityUnits = new List<BeUnit>();
      if (this.R_TriggerGameObjectList != null)
        allGameObjects = new List<GameObject>();
      foreach (Collider cacheCollider in onTrigger.CacheColliders)
      {
        if (!((Object) cacheCollider == (Object) null) && ((int) this.m_ImpactLayers == LayerManager.Default || LayerMaskExtensions.Contains((LayerMask) (int) this.m_ImpactLayers, cacheCollider.gameObject.layer)))
        {
          if (allGameObjects != null)
            allGameObjects.Add(cacheCollider.gameObject);
          BeUnit beUnit = cacheCollider.gameObject.TryGetBeUnit();
          if (allBeUnit != null && beUnit != null && !allBeUnit.Contains(beUnit))
            allBeUnit.Add(beUnit);
          Vector3 snapShotPos = this.GetSnapShotPos(cacheCollider, onTrigger.snapShotPos, this.m_Entity.beObject.transform.position);
          colliderPos = this.FitterCollider(cacheCollider, beUnit, snapShotPos, colliderPos, fitterGameObjects, fitterBeUnits, entityUnits, ref returnValue, ref returnObj);
        }
      }
    }
    return fitterBeUnits;
  }

  private List<BeUnit> TryGetCharacter(
    bool tryGetEventArg,
    List<BeUnit> fitterBeUnits,
    ref List<GameObject> fitterGameObjects,
    ref List<BeUnit> allBeUnit,
    ref List<BeUnit> entityUnits,
    ref List<GameObject> allGameObjects,
    ref Vector3 colliderPos,
    ref BeUnit returnValue,
    ref GameObject returnObj)
  {
    EventParams.CharacterUnitCache characterUnitCache = new EventParams.CharacterUnitCache();
    switch (this.m_TriggerEvent)
    {
      case GetTrigerBeUnitComponent.TriggerEvent.OnCharacterEnter:
        tryGetEventArg = this.m_Entity.TryGetEventArg<EventParams.CharacterUnitCache>(EntityTriggerType.OnCharacterEnter, out characterUnitCache);
        break;
      case GetTrigerBeUnitComponent.TriggerEvent.OnCharacterExit:
        tryGetEventArg = this.m_Entity.TryGetEventArg<EventParams.CharacterUnitCache>(EntityTriggerType.OnCharacterExit, out characterUnitCache);
        break;
    }
    if (tryGetEventArg)
    {
      if (characterUnitCache.Character == null || (Object) characterUnitCache.Character.beObject == (Object) null || (Object) characterUnitCache.Character.beObject.HurtBox == (Object) null || (Object) characterUnitCache.Character.beObject.HurtBox.hurtCollider == (Object) null)
        return (List<BeUnit>) null;
      if (1 > 0)
      {
        if (this.R_FitterBeUnitList != null)
          fitterBeUnits = new List<BeUnit>();
        if (this.R_FitterGameObjectList != null)
          fitterGameObjects = new List<GameObject>();
        if (this.R_TriggerBeUnitList != null)
          allBeUnit = new List<BeUnit>();
        if (this.R_TriggerEntityUnit != null)
          entityUnits = new List<BeUnit>();
        if (this.R_TriggerGameObjectList != null)
          allGameObjects = new List<GameObject>();
        Collider hurtCollider = characterUnitCache.Character.beObject.HurtBox.hurtCollider;
        if ((Object) hurtCollider != (Object) null)
        {
          if ((int) this.m_ImpactLayers == LayerManager.Default)
            this.SetValue(fitterBeUnits, fitterGameObjects, allBeUnit, entityUnits, allGameObjects, ref colliderPos, ref returnValue, ref returnObj, hurtCollider);
          else if (LayerMaskExtensions.Contains((LayerMask) (int) this.m_ImpactLayers, hurtCollider.gameObject.layer))
            this.SetValue(fitterBeUnits, fitterGameObjects, allBeUnit, entityUnits, allGameObjects, ref colliderPos, ref returnValue, ref returnObj, hurtCollider);
        }
      }
    }
    return fitterBeUnits;
  }

  private void SetValue(
    List<BeUnit> fitterBeUnits,
    List<GameObject> fitterGameObjects,
    List<BeUnit> allBeUnit,
    List<BeUnit> entityUnits,
    List<GameObject> allGameObjects,
    ref Vector3 colliderPos,
    ref BeUnit returnValue,
    ref GameObject returnObj,
    Collider collider)
  {
    allGameObjects?.Add(collider.gameObject);
    BeUnit beUnit = collider.gameObject.TryGetBeUnit();
    if (allBeUnit != null && beUnit != null && !allBeUnit.Contains(beUnit))
      allBeUnit.Add(beUnit);
    Vector3 position = collider.gameObject.transform.position;
    colliderPos = this.FitterCollider(collider, beUnit, position, colliderPos, fitterGameObjects, fitterBeUnits, entityUnits, ref returnValue, ref returnObj);
  }

  private Vector3 GetSnapShotPos(
    Collider collider,
    Dictionary<Collider, Vector3> snapShotPosMap,
    Vector3 defaultPos)
  {
    Vector3 vector3;
    return snapShotPosMap == null || !snapShotPosMap.TryGetValue(collider, out vector3) ? defaultPos : vector3;
  }

  private Vector3 GetColliderPosition(Collider collider, Vector3 shotPos)
  {
    switch (collider)
    {
      case TerrainCollider _:
        return collider.ClosestPointOnBounds(shotPos);
      case MeshCollider meshCollider:
        return !meshCollider.convex ? collider.ClosestPointOnBounds(shotPos) : collider.ClosestPoint(shotPos);
      default:
        return collider.ClosestPoint(shotPos);
    }
  }

  private Vector3 FitterCollider(
    Collider collider,
    BeUnit beUnit,
    Vector3 shotPos,
    Vector3 colliderPos,
    List<GameObject> objList,
    List<BeUnit> fitterBeUnits,
    List<BeUnit> entityList,
    ref BeUnit returnValue,
    ref GameObject returnObj)
  {
    objList?.Add(collider.gameObject);
    colliderPos = this.GetColliderPosition(collider, shotPos);
    if (beUnit == null)
    {
      returnObj = collider.gameObject;
      return colliderPos;
    }
    if (this.Fitter != null)
    {
      BeUnit beUnit1 = this.Fitter.Invoke(beUnit);
      if (beUnit1 != null)
      {
        returnObj = collider.gameObject;
        returnValue = beUnit1;
      }
      if (returnValue is EntityUnit entityUnit && entityList != null)
      {
        // ISSUE: explicit non-virtual call
        entityList.Add((BeUnit) entityUnit);
      }
    }
    else
    {
      if (beUnit is EntityUnit)
      {
        returnObj = collider.gameObject;
        returnValue = beUnit;
        return colliderPos;
      }
      returnObj = collider.gameObject;
      returnValue = beUnit;
      if (fitterBeUnits != null && !fitterBeUnits.Contains(beUnit))
        fitterBeUnits.Add(beUnit);
    }
    return colliderPos;
  }

  public interface IFitterInterface : 
    IDynamicReference,
    IDynamicCopy<GetTrigerBeUnitComponent.IFitterInterface>,
    IReference
  {
    BeUnit Invoke(BeUnit beUnit);
  }

  public class OtherBeUnitFitter : 
    GetTrigerBeUnitComponent.IFitterInterface,
    IDynamicReference,
    IDynamicCopy<GetTrigerBeUnitComponent.IFitterInterface>,
    IReference
  {
    public BeUnit Invoke(BeUnit beUnit)
    {
      EntityUnit entityUnit = beUnit as EntityUnit;
      return (BeUnit) null;
    }

    public void SafeSetReferenceID(int uid)
    {
    }

    public GetTrigerBeUnitComponent.IFitterInterface Copy()
    {
      return (GetTrigerBeUnitComponent.IFitterInterface) ReferencePool.Acquire<GetTrigerBeUnitComponent.OtherBeUnitFitter>();
    }

    public void Clear()
    {
    }
  }

  public class EntityFitter : 
    GetTrigerBeUnitComponent.IFitterInterface,
    IDynamicReference,
    IDynamicCopy<GetTrigerBeUnitComponent.IFitterInterface>,
    IReference
  {
    public BeUnit Invoke(BeUnit beUnit) => beUnit is EntityUnit ? beUnit : (BeUnit) null;

    public void SafeSetReferenceID(int uid)
    {
    }

    public GetTrigerBeUnitComponent.IFitterInterface Copy()
    {
      return (GetTrigerBeUnitComponent.IFitterInterface) ReferencePool.Acquire<GetTrigerBeUnitComponent.EntityFitter>();
    }

    public void Clear()
    {
    }
  }

  public class EntityFlagFitter : 
    GetTrigerBeUnitComponent.IFitterInterface,
    IDynamicReference,
    IDynamicCopy<GetTrigerBeUnitComponent.IFitterInterface>,
    IReference
  {
    public EntityFlag flag;

    public BeUnit Invoke(BeUnit beUnit)
    {
      return beUnit is EntityUnit entityUnit && entityUnit.HasEntityFlag(this.flag) ? (BeUnit) entityUnit : (BeUnit) null;
    }

    public void SafeSetReferenceID(int uid)
    {
    }

    public GetTrigerBeUnitComponent.IFitterInterface Copy()
    {
      GetTrigerBeUnitComponent.EntityFlagFitter entityFlagFitter = ReferencePool.Acquire<GetTrigerBeUnitComponent.EntityFlagFitter>();
      entityFlagFitter.flag = this.flag;
      return (GetTrigerBeUnitComponent.IFitterInterface) entityFlagFitter;
    }

    public void Clear()
    {
    }
  }

  public class EntityTagFitter : 
    GetTrigerBeUnitComponent.IFitterInterface,
    IDynamicReference,
    IDynamicCopy<GetTrigerBeUnitComponent.IFitterInterface>,
    IReference
  {
    public EntityTag Tag;

    public BeUnit Invoke(BeUnit beUnit)
    {
      return beUnit is EntityUnit entityUnit && entityUnit.HasEntityTag(this.Tag) ? (BeUnit) entityUnit : (BeUnit) null;
    }

    public void SafeSetReferenceID(int uid)
    {
    }

    public GetTrigerBeUnitComponent.IFitterInterface Copy()
    {
      GetTrigerBeUnitComponent.EntityTagFitter entityTagFitter = ReferencePool.Acquire<GetTrigerBeUnitComponent.EntityTagFitter>();
      entityTagFitter.Tag = this.Tag;
      return (GetTrigerBeUnitComponent.IFitterInterface) entityTagFitter;
    }

    public void Clear()
    {
    }
  }

  public class EntityOriginCreatorCampFitter : 
    GetTrigerBeUnitComponent.IFitterInterface,
    IDynamicReference,
    IDynamicCopy<GetTrigerBeUnitComponent.IFitterInterface>,
    IReference
  {
    public BeUnitCampRelation BeUnitCamp;
    public SharedPBeUnit m_beUnit;

    public BeUnit Invoke(BeUnit beUnit)
    {
      if (this.m_beUnit == null)
        return (BeUnit) null;
      return beUnit is EntityUnit entityUnit && BeUnitCampUtility.CheckRelation(this.BeUnitCamp, this.m_beUnit.Value.BeUnitCamp, entityUnit.OriginalCreator.BeUnitCamp) ? (BeUnit) entityUnit : (BeUnit) null;
    }

    public void SafeSetReferenceID(int uid) => this.m_beUnit?.SafeSetReferenceID(uid);

    public GetTrigerBeUnitComponent.IFitterInterface Copy()
    {
      GetTrigerBeUnitComponent.EntityOriginCreatorCampFitter creatorCampFitter = ReferencePool.Acquire<GetTrigerBeUnitComponent.EntityOriginCreatorCampFitter>();
      creatorCampFitter.BeUnitCamp = this.BeUnitCamp;
      creatorCampFitter.m_beUnit = this.m_beUnit.Copy();
      return (GetTrigerBeUnitComponent.IFitterInterface) creatorCampFitter;
    }

    public void Clear()
    {
      SharedPBeUnit beUnit = this.m_beUnit;
      if (beUnit == null)
        return;
      ((IReference) beUnit).Release();
    }
  }

  public enum TriggerEvent : byte
  {
    OnEnter,
    OnLeave,
    OnCharacterEnter,
    OnCharacterExit,
    OnDropTrigger,
  }
}
