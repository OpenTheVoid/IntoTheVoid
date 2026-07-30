// Decompiled with JetBrains decompiler
// Type: LinkBase
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using MEC;
using Sirenix.Utilities;
using System.Collections.Generic;
using TPS.RunTime;
using TPSData;
using UnityEngine;

#nullable disable
public class LinkBase : IRayLinkData
{
  protected bool repeatNodeEffect;
  protected float dmgInterval;
  protected bool dmgForStartNode;
  protected float nodeEffectLifeTime;
  protected float lifeTime;
  protected float refreshUnitTime;
  protected SingleDamageComponent giveDmgComp;
  protected CommonBeUnitAddBaseAttrComponent attrComponent;
  protected List<BeUnit> beUnits;
  protected RayLinkType linkType;
  protected int linkEffectID;
  protected int nodeEffectID;
  protected Vector2 linkEffectScale;
  protected Vector3 nodeEffectScale;
  protected Quaternion nodeEffectRotation;
  protected BeUnit creator;
  protected CoroutineHandle timerHandle;
  protected TPSData.PointType headPointType;
  protected TPSData.PointType childPointType;
  protected float updateTimer;
  protected float MultipleDamage;
  protected float refreshTimer;
  protected Dictionary<BeUnit, (Collider, Vector3)> unitColliderDict;
  protected Dictionary<BeUnit, LaserCompentBase.LaserUtilDamage> utilDmgDict;
  public Vector3 startOffset = Vector3.zero;
  public MultiRayLinkComponent multiLinkCompent;
  protected bool refreshSnapshot;
  public MultiRayLinkComponent.NodeType nodeType;
  protected List<BeUnit> curUnits;

  protected virtual bool IsInvalid()
  {
    return this.multiLinkCompent?.Owner == null || !(bool) (Object) this.multiLinkCompent.Owner.beObject || !this.timerHandle.IsValid;
  }

  public virtual void OnExit()
  {
    this.updateTimer = 0.0f;
    this.refreshTimer = 0.0f;
    if (this.timerHandle.IsValid)
      Timing.KillCoroutines(this.timerHandle);
    if (this.unitColliderDict != null)
    {
      IDictionaryPool<BeUnit, (Collider, Vector3)>.Release(this.unitColliderDict);
      this.unitColliderDict = (Dictionary<BeUnit, (Collider, Vector3)>) null;
    }
    if (this.utilDmgDict != null)
    {
      IDictionaryPool<BeUnit, LaserCompentBase.LaserUtilDamage>.Release(this.utilDmgDict);
      this.utilDmgDict = (Dictionary<BeUnit, LaserCompentBase.LaserUtilDamage>) null;
    }
    if (this.beUnits != null)
    {
      IPool<BeUnit>.Release(this.beUnits);
      this.beUnits = (List<BeUnit>) null;
    }
    if (this.curUnits == null)
      return;
    IPool<BeUnit>.Release(this.curUnits);
    this.curUnits = (List<BeUnit>) null;
  }

  public virtual bool OnEnter(MultiRayLinkComponent component)
  {
    if (component == null)
      return false;
    if (this.beUnits == null)
      this.beUnits = IPool<BeUnit>.Get();
    this.beUnits.Clear();
    SharedPFloat unitIntervalTime = component.m_RefreshUnitIntervalTime;
    this.refreshUnitTime = (float) ((unitIntervalTime != null ? (double) unitIntervalTime.Value : 2000.0) / 1000.0);
    SharedPFloat lifeTime = component.m_LifeTime;
    this.lifeTime = lifeTime != null ? lifeTime.Value : float.MaxValue;
    this.lifeTime = (double) this.lifeTime < 0.0 ? float.MaxValue : (this.lifeTime /= 1000f);
    this.linkType = component.m_RayLinkType;
    this.linkEffectID = component.m_LineEffectId.Value;
    this.nodeEffectID = component.m_NodeEffectId.Value;
    SharedPVector2 linkEffectScale = component.m_LinkEffectScale;
    this.linkEffectScale = linkEffectScale != null ? linkEffectScale.Value : Vector2.one;
    SharedPVector3 nodeEffectScale = component.m_NodeEffectScale;
    this.nodeEffectScale = nodeEffectScale != null ? nodeEffectScale.Value : Vector3.one;
    this.nodeEffectRotation = component.m_NodeEffectDirection != null ? Quaternion.Euler(component.m_NodeEffectDirection.GetValue()) : Quaternion.identity;
    this.creator = component.Owner;
    this.giveDmgComp = component.SingleDamage;
    this.attrComponent = component.AttrComponent;
    SharedPBool refreshSnapshot = component.m_RefreshSnapshot;
    this.refreshSnapshot = refreshSnapshot != null && refreshSnapshot.Value;
    SharedPFloat multipleDamage = component.m_MultipleDamage;
    this.MultipleDamage = multipleDamage != null ? multipleDamage.Value : 0.0f;
    SharedPBool repeatNodeEffect = component.m_RepeatNodeEffect;
    this.repeatNodeEffect = repeatNodeEffect != null && repeatNodeEffect.Value;
    double num1;
    if (!this.repeatNodeEffect)
    {
      num1 = -1.0;
    }
    else
    {
      SharedPFloat nodeEffectLifeTime = component.m_NodeEffectLifeTime;
      num1 = (nodeEffectLifeTime != null ? (double) nodeEffectLifeTime.Value : 1000.0) / 1000.0;
    }
    this.nodeEffectLifeTime = (float) num1;
    double num2;
    if (!this.repeatNodeEffect)
    {
      num2 = 1.0;
    }
    else
    {
      SharedPFloat dmgInterval = component.m_DmgInterval;
      num2 = (dmgInterval != null ? (double) dmgInterval.Value : 1000.0) / 1000.0;
    }
    this.dmgInterval = (float) num2;
    SharedPBool startUnitInflictDmg = component.m_StartUnitInflictDmg;
    this.dmgForStartNode = startUnitInflictDmg != null && startUnitInflictDmg.Value;
    this.childPointType = component.m_PointType;
    SharedPBool setStartUnit1 = component.m_SetStartUnit;
    this.headPointType = (setStartUnit1 != null ? (setStartUnit1.Value ? 1 : 0) : 0) != 0 ? component.m_StartPointType : component.m_PointType;
    this.multiLinkCompent = component;
    SharedPVector3 startPosOffset = this.multiLinkCompent.m_StartPosOffset;
    this.startOffset = startPosOffset != null ? startPosOffset.Value : Vector3.zero;
    List<BeUnit> beUnitList = component.m_NodeUnitList?.Value;
    SharedPBool setStartUnit2 = component.m_SetStartUnit;
    if ((setStartUnit2 != null ? (setStartUnit2.Value ? 1 : 0) : 0) != 0)
    {
      BeUnit beUnit = component.m_StartUnit?.Value;
      if ((Object) beUnit?.beObject != (Object) null)
      {
        this.beUnits.Insert(0, beUnit);
        this.headPointType = component.m_StartPointType;
      }
    }
    if (beUnitList != null)
    {
      foreach (BeUnit beUnit in beUnitList)
      {
        if (beUnit != null && !beUnit.Invalid())
          this.beUnits.Add(beUnit);
      }
    }
    component.m_LaserTrigger?.Init();
    return this.beUnits.Count > 0;
  }

  protected bool IsRefreshCurrentUnits()
  {
    if (this.multiLinkCompent == null)
      return false;
    if (this.curUnits == null)
      this.curUnits = IPool<BeUnit>.Get();
    this.curUnits.Clear();
    List<BeUnit> beUnitList = this.multiLinkCompent.m_NodeUnitList?.Value;
    if (LinqExtensions.IsNullOrEmpty<BeUnit>((IList<BeUnit>) beUnitList))
      return true;
    foreach (BeUnit beUnit in beUnitList)
    {
      if (beUnit != null && !beUnit.Invalid())
        this.curUnits.Add(beUnit);
    }
    SharedPBool setStartUnit = this.multiLinkCompent.m_SetStartUnit;
    if ((setStartUnit != null ? (setStartUnit.Value ? 1 : 0) : 0) != 0 && (Object) this.multiLinkCompent.m_StartUnit?.Value?.beObject != (Object) null)
      this.curUnits.Insert(0, this.multiLinkCompent.m_StartUnit.Value);
    bool flag = false;
    if (!LinqExtensions.IsNullOrEmpty<BeUnit>((IList<BeUnit>) this.curUnits))
    {
      if (this.curUnits.Count != this.beUnits.Count)
      {
        flag = true;
      }
      else
      {
        foreach (BeUnit curUnit in this.curUnits)
        {
          if (!this.beUnits.Contains(curUnit))
          {
            flag = true;
            break;
          }
        }
        if (!flag)
        {
          foreach (BeUnit beUnit in this.beUnits)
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
    return flag;
  }

  protected bool IsRefreshEffect()
  {
    bool flag = false;
    SharedPInt lineEffectId = this.multiLinkCompent.m_LineEffectId;
    int num = lineEffectId != null ? lineEffectId.Value : 0;
    if (num > 0 && num != this.linkEffectID)
    {
      flag = true;
      this.linkEffectID = num;
    }
    return flag;
  }

  protected void CalculateAttr()
  {
    if (this.attrComponent == null)
      return;
    this.attrComponent?.OnEnter();
  }

  protected void CalculateDmg(BeUnit headUnit)
  {
    if (this.giveDmgComp == null || (Object) this.giveDmgComp.m_EntityObj == (Object) null)
      return;
    if (this.unitColliderDict == null)
      this.unitColliderDict = IDictionaryPool<BeUnit, (Collider, Vector3)>.Get();
    this.unitColliderDict.Clear();
    if (this.dmgForStartNode)
    {
      if (!(bool) (Object) headUnit.beObject.HurtBox)
      {
        LogManager.LogError($"Owner:{this.creator.ExcelID} Dont find HurtBox obj={headUnit.beObject.name}");
      }
      else
      {
        Collider hurtCollider = headUnit.beObject.HurtBox.hurtCollider;
        if (!(bool) (Object) hurtCollider)
        {
          LogManager.LogError($"Owner:{this.creator.ExcelID}  Dont find HurtBox.hurtCollider obj={headUnit.beObject.name}");
        }
        else
        {
          Vector3 vector3 = hurtCollider.bounds.ClosestPoint(headUnit.beObject.CachedTransform.position);
          this.unitColliderDict[headUnit] = (hurtCollider, vector3);
        }
      }
    }
    for (int index = this.beUnits.Count - 1; index >= 0; --index)
    {
      BeUnit beUnit = this.beUnits[index];
      if (beUnit != null && !beUnit.Invalid() && !beUnit.Equals((object) headUnit))
      {
        if (!(bool) (Object) beUnit.beObject.HurtBox)
        {
          LogManager.LogError($"Owner:{this.creator.ExcelID}  Dont find HurtBox obj={beUnit.beObject.name}");
        }
        else
        {
          Collider hurtCollider = beUnit.beObject.HurtBox.hurtCollider;
          if (!(bool) (Object) hurtCollider)
          {
            LogManager.LogError($"Owner:{this.creator.ExcelID} Dont find HurtBox.hurtCollider obj={beUnit.beObject.name}");
          }
          else
          {
            Vector3 vector3 = hurtCollider.bounds.ClosestPoint(beUnit.beObject.CachedTransform.position);
            this.unitColliderDict[beUnit] = (hurtCollider, vector3);
          }
        }
      }
    }
    if (this.utilDmgDict == null)
      this.utilDmgDict = IDictionaryPool<BeUnit, LaserCompentBase.LaserUtilDamage>.Get();
    if (this.unitColliderDict.Count <= 0)
      return;
    if (this.refreshSnapshot && this.creator is EntityUnit creator && creator.SnapShot != null)
      creator.SnapShot = BeUnitSnapShot.SnapShotAndUse(this.creator.OriginalCreator);
    if ((double) this.MultipleDamage == 0.0)
    {
      BeUnit originalCreator = this.creator.OriginalCreator;
      this.MultipleDamage = 1f;
      if (originalCreator != null && originalCreator is CharacterUnit)
      {
        int attrValue;
        float num = (float) (attrValue = (int) originalCreator.GetAttrValue(AttributeType.Shrapnel, AttributeStateType.Final, false)) - (float) attrValue;
        if ((double) num != 0.0 && (double) Random.Range(0, 100) <= (double) num * 100.0)
          ++attrValue;
        this.MultipleDamage = (float) attrValue;
      }
    }
    foreach (KeyValuePair<BeUnit, (Collider, Vector3)> keyValuePair in this.unitColliderDict)
    {
      LaserCompentBase.LaserUtilDamage laserUtilDamage;
      if (!this.utilDmgDict.TryGetValue(keyValuePair.Key, out laserUtilDamage))
      {
        laserUtilDamage = new LaserCompentBase.LaserUtilDamage();
        laserUtilDamage.Init(keyValuePair.Key, keyValuePair.Value.Item1, 0.0f, 0.0f, -1);
        this.utilDmgDict.Add(keyValuePair.Key, laserUtilDamage);
      }
      else
        laserUtilDamage.ResetHurtCollider(keyValuePair.Value.Item1);
      laserUtilDamage.GiveDamage(this.giveDmgComp, Time.time, keyValuePair.Value.Item2, this.MultipleDamage);
    }
  }
}
