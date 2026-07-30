// Decompiled with JetBrains decompiler
// Type: ObjectLinkBase
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using MEC;
using Opsive.Shared.Game;
using Sirenix.Utilities;
using System;
using System.Collections.Generic;
using TPS.RunTime;
using TPSData;
using TPSFramework;
using UnityEngine;

#nullable disable
public class ObjectLinkBase : IObjectRayLinkData
{
  protected bool repeatNodeEffect;
  protected float dmgInterval;
  protected bool dmgForStartNode;
  protected float nodeEffectLifeTime;
  protected float lifeTime;
  protected float refreshUnitTime;
  protected SingleDamageComponent giveDmgComp;
  protected List<HurtBox> beUnits;
  protected RayLinkType linkType;
  protected int linkEffectID;
  protected int nodeEffectID;
  protected Vector2 linkEffectScale;
  protected Vector3 nodeEffectScale;
  protected EntityUnit creator;
  protected CoroutineHandle timerHandle;
  protected float updateTimer;
  protected float MultipleDamage;
  protected float refreshTimer;
  protected Dictionary<HurtBox, (Collider, Vector3)> unitColliderDict;
  protected Dictionary<HurtBox, LaserCompentBase.LaserUtilDamage> utilDmgDict;
  public Vector3 startOffset = Vector3.zero;
  protected bool refreshSnapshot;
  public MultiObjectRayLinkComponent multiLinkCompent;
  protected CommonBeUnitAddBaseAttrComponent attrComponent;
  protected List<HurtBox> curUnits;

  public virtual void OnExit()
  {
    this.updateTimer = 0.0f;
    this.refreshTimer = 0.0f;
    this.beUnits?.Clear();
    if (this.timerHandle.IsValid)
      Timing.KillCoroutines(this.timerHandle);
    this.unitColliderDict?.Clear();
    this.utilDmgDict?.Clear();
    this.unitColliderDict = (Dictionary<HurtBox, (Collider, Vector3)>) null;
    this.utilDmgDict = (Dictionary<HurtBox, LaserCompentBase.LaserUtilDamage>) null;
    this.curUnits?.Clear();
  }

  public virtual void OnEnter(MultiObjectRayLinkComponent compent)
  {
    if (compent == null)
      return;
    if (this.beUnits == null)
      this.beUnits = new List<HurtBox>();
    this.beUnits.Clear();
    SharedPFloat unitIntervalTime = compent.m_RefreshUnitIntervalTime;
    this.refreshUnitTime = (float) ((unitIntervalTime != null ? (double) unitIntervalTime.Value : 2000.0) / 1000.0);
    SharedPFloat lifeTime = compent.m_LifeTime;
    this.lifeTime = lifeTime != null ? lifeTime.Value : float.MaxValue;
    if ((double) Math.Abs(this.lifeTime - -1f) < 1.0 / 1000.0)
      this.lifeTime = float.MaxValue;
    this.lifeTime /= 1000f;
    this.linkType = compent.m_RayLinkType;
    this.linkEffectID = compent.m_LineEffectId.Value;
    this.nodeEffectID = compent.m_NodeEffectId.Value;
    SharedPVector2 linkEffectScale = compent.m_LinkEffectScale;
    this.linkEffectScale = linkEffectScale != null ? linkEffectScale.Value : Vector2.one;
    SharedPVector3 nodeEffectScale = compent.m_NodeEffectScale;
    this.nodeEffectScale = nodeEffectScale != null ? nodeEffectScale.Value : Vector3.one;
    this.creator = compent.m_Entity;
    this.giveDmgComp = compent.SingleDamage;
    this.attrComponent = compent.AttrComponent;
    SharedPBool refreshSnapshot = compent.m_RefreshSnapshot;
    this.refreshSnapshot = refreshSnapshot != null && refreshSnapshot.Value;
    SharedPFloat multipleDamage = compent.m_MultipleDamage;
    this.MultipleDamage = multipleDamage != null ? multipleDamage.Value : 0.0f;
    SharedPBool repeatNodeEffect = compent.m_RepeatNodeEffect;
    this.repeatNodeEffect = repeatNodeEffect != null && repeatNodeEffect.Value;
    double num;
    if (!this.repeatNodeEffect)
    {
      num = -1.0;
    }
    else
    {
      SharedPFloat nodeEffectLifeTime = compent.m_NodeEffectLifeTime;
      num = (nodeEffectLifeTime != null ? (double) nodeEffectLifeTime.Value : 1000.0) / 1000.0;
    }
    this.nodeEffectLifeTime = (float) num;
    SharedPFloat dmgInterval = compent.m_DmgInterval;
    this.dmgInterval = (float) ((dmgInterval != null ? (double) dmgInterval.Value : 1000.0) / 1000.0);
    SharedPBool startUnitInflictDmg = compent.m_StartUnitInflictDmg;
    this.dmgForStartNode = startUnitInflictDmg != null && startUnitInflictDmg.Value;
    this.multiLinkCompent = compent;
    SharedPVector3 startPosOffset = this.multiLinkCompent.m_StartPosOffset;
    this.startOffset = startPosOffset != null ? startPosOffset.Value : Vector3.zero;
    List<GameObject> gameObjectList = compent.m_NodeObjList?.Value ?? (List<GameObject>) null;
    SharedPBool setStartObj = compent.m_SetStartObj;
    if ((setStartObj != null ? (setStartObj.Value ? 1 : 0) : 0) != 0 && (UnityEngine.Object) compent.m_StartObj?.Value != (UnityEngine.Object) null)
    {
      HurtBox cachedComponent = GameObjectExtensions.GetCachedComponent<HurtBox>(compent.m_StartObj.Value);
      if ((bool) (UnityEngine.Object) cachedComponent)
        this.beUnits.Insert(0, cachedComponent);
    }
    // ISSUE: explicit non-virtual call
    if (gameObjectList != null && (gameObjectList.Count) > 0)
    {
      for (int index = 0; index < gameObjectList.Count; ++index)
      {
        if ((bool) (UnityEngine.Object) gameObjectList[index])
        {
          HurtBox cachedComponent = GameObjectExtensions.GetCachedComponent<HurtBox>(gameObjectList[index]);
          if (this.HurtBoxIsValid(cachedComponent))
            this.beUnits.Add(cachedComponent);
        }
      }
    }
    if (!LinqExtensions.IsNullOrEmpty<HurtBox>((IList<HurtBox>) this.beUnits))
      return;
    LogManager.ECLogError((EntityComponentBase) compent, "@策划 连接单位为空");
  }

  protected void CalculateAttr()
  {
    if (this.attrComponent == null)
      return;
    this.attrComponent?.OnEnter();
  }

  protected bool HurtBoxIsValid(HurtBox hurtBox)
  {
    if (!(bool) (UnityEngine.Object) hurtBox || !(bool) (UnityEngine.Object) hurtBox.TryGetOwnerBeObject() || hurtBox.TryGetOwnerBeObject().beUnit.Invalid())
      return false;
    if (hurtBox.TryGetOwnerBeObject().beUnit is CharacterUnit)
      return true;
    BeAttachPointUnit attachPointUnit = hurtBox.AttachPointUnit;
    return ((attachPointUnit?.attachPointSht?.ShowUIBlood ?? default ? 1 : 0) & (attachPointUnit != null ? (attachPointUnit.IsBroken ? 1 : 0) : (false ? 1 : 0))) == 0;
  }

  protected bool IsRefreshCurrentUnits()
  {
    if (this.multiLinkCompent == null)
      return false;
    if (this.curUnits == null)
      this.curUnits = new List<HurtBox>();
    this.curUnits.Clear();
    List<GameObject> gameObjectList = this.multiLinkCompent.m_NodeObjList?.Value ?? (List<GameObject>) null;
    bool flag = false;
    // ISSUE: explicit non-virtual call
    if (gameObjectList != null && (gameObjectList.Count) > 0)
    {
      for (int index = 0; index < gameObjectList.Count; ++index)
      {
        if ((bool) (UnityEngine.Object) gameObjectList[index])
        {
          HurtBox cachedComponent = GameObjectExtensions.GetCachedComponent<HurtBox>(gameObjectList[index]);
          if (this.HurtBoxIsValid(cachedComponent))
            this.curUnits.Add(cachedComponent);
        }
      }
      SharedPBool setStartObj = this.multiLinkCompent.m_SetStartObj;
      if ((setStartObj != null ? (setStartObj.Value ? 1 : 0) : 0) != 0 && (bool) (UnityEngine.Object) this.multiLinkCompent.m_StartObj?.Value)
      {
        SharedPGameObject startObj = this.multiLinkCompent.m_StartObj;
        HurtBox cachedComponent = startObj != null ? GameObjectExtensions.GetCachedComponent<HurtBox>(startObj.Value) : (HurtBox) null;
        if ((bool) (UnityEngine.Object) cachedComponent)
          this.curUnits.Insert(0, cachedComponent);
      }
    }
    else
      flag = true;
    if (!LinqExtensions.IsNullOrEmpty<HurtBox>((IList<HurtBox>) this.curUnits))
    {
      if (this.curUnits.Count != this.beUnits.Count)
      {
        flag = true;
      }
      else
      {
        foreach (HurtBox curUnit in this.curUnits)
        {
          if (!this.beUnits.Contains(curUnit))
          {
            flag = true;
            break;
          }
        }
        if (!flag)
        {
          foreach (HurtBox beUnit in this.beUnits)
          {
            if (!this.curUnits.Contains(beUnit))
            {
              flag = true;
              break;
            }
          }
        }
      }
    }
    SharedPInt lineEffectId = this.multiLinkCompent.m_LineEffectId;
    int num = lineEffectId != null ? lineEffectId.Value : 0;
    if (num > 0 && num != this.linkEffectID)
    {
      flag = true;
      this.linkEffectID = num;
    }
    return flag;
  }

  protected void CalculateDmg(HurtBox headBox)
  {
    if (this.giveDmgComp == null || !(bool) (UnityEngine.Object) this.giveDmgComp.m_EntityObj)
      return;
    this.unitColliderDict = this.unitColliderDict ?? new Dictionary<HurtBox, (Collider, Vector3)>();
    this.unitColliderDict.Clear();
    if (this.dmgForStartNode)
    {
      HurtBox hurtBox = headBox;
      if (!(bool) (UnityEngine.Object) hurtBox)
      {
        LogManager.LogError("Dont find HurtBox obj=" + headBox.name);
      }
      else
      {
        Collider hurtCollider = hurtBox.hurtCollider;
        if (!(bool) (UnityEngine.Object) hurtCollider)
        {
          LogManager.LogError("Dont find HurtBox.hurtCollider obj=" + hurtBox.TryGetOwnerBeObject().name);
        }
        else
        {
          Vector3 vector3 = hurtCollider.bounds.ClosestPoint(hurtBox.transform.position);
          this.unitColliderDict[headBox] = (hurtCollider, vector3);
        }
      }
    }
    for (int index = this.beUnits.Count - 1; index >= 0; --index)
    {
      HurtBox beUnit = this.beUnits[index];
      if ((bool) (UnityEngine.Object) beUnit && !beUnit.Equals((object) headBox))
      {
        Collider hurtCollider = beUnit.hurtCollider;
        if (!(bool) (UnityEngine.Object) hurtCollider)
        {
          if (index != 0)
            LogManager.LogError("Dont find HurtBox.hurtCollider obj=" + beUnit.name);
        }
        else
        {
          Vector3 vector3 = hurtCollider.bounds.ClosestPoint(beUnit.transform.position);
          this.unitColliderDict[beUnit] = (hurtCollider, vector3);
        }
      }
    }
    if (this.utilDmgDict == null)
      this.utilDmgDict = new Dictionary<HurtBox, LaserCompentBase.LaserUtilDamage>();
    if (this.unitColliderDict.Count <= 0)
      return;
    if (this.refreshSnapshot && this.creator?.SnapShot != null)
      this.creator.SnapShot = BeUnitSnapShot.SnapShotAndUse(this.creator.OriginalCreator);
    if ((double) this.MultipleDamage == 0.0)
    {
      BeUnit originalCreator = this.creator.OriginalCreator;
      this.MultipleDamage = 1f;
      if (originalCreator != null && originalCreator is CharacterUnit)
      {
        int attrValue;
        float num = (float) (attrValue = (int) originalCreator.GetAttrValue(AttributeType.Shrapnel, AttributeStateType.Final, false)) - (float) attrValue;
        if ((double) num != 0.0 && (double) UnityEngine.Random.Range(0, 100) <= (double) num * 100.0)
          ++attrValue;
        this.MultipleDamage = (float) attrValue;
      }
    }
    foreach (KeyValuePair<HurtBox, (Collider, Vector3)> keyValuePair in this.unitColliderDict)
    {
      LaserCompentBase.LaserUtilDamage laserUtilDamage;
      if (!this.utilDmgDict.TryGetValue(keyValuePair.Key, out laserUtilDamage))
      {
        laserUtilDamage = new LaserCompentBase.LaserUtilDamage();
        laserUtilDamage.Init(keyValuePair.Key.TryGetOwnerBeObject().beUnit, keyValuePair.Value.Item1, 0.0f, 0.0f, -1);
        this.utilDmgDict.Add(keyValuePair.Key, laserUtilDamage);
      }
      else
        laserUtilDamage.ResetHurtCollider(keyValuePair.Value.Item1);
      laserUtilDamage.GiveDamage(this.giveDmgComp, Time.time, keyValuePair.Value.Item2, this.MultipleDamage);
    }
  }

  public class NodeBase
  {
    public HurtBox hurtBox;
    public EffectData linkEffect;
    public List<EffectData> nodeEffects;
    public LineRendererGroup lineRenderGroup;
    public TPSData.PointType pointType;

    public Vector3 GetPos() => this.hurtBox.transform.position;

    public GameObject GetPointObj() => this.hurtBox.gameObject;
  }
}
