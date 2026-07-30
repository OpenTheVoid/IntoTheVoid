// Decompiled with JetBrains decompiler
// Type: CondTriggerLayer
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using GameFramework;
using Opsive.UltimateCharacterController.Game;
using RootMotion;
using System.Collections.Generic;
using TPS.RunTime;
using UnityEngine;

#nullable disable
public class CondTriggerLayer : ConditionBase
{
  public MyLayerMask m_ImpactLayers = (MyLayerMask) LayerManager.Enemy;
  public CondTriggerLayer.TriggerType Trigger;
  public BeUnitCampRelation BeUnitCampRelation;

  public override bool IsStateless => true;

  public override IConditionComponent Copy()
  {
    CondTriggerLayer condTriggerLayer = ReferencePool.Acquire<CondTriggerLayer>();
    condTriggerLayer.m_ImpactLayers = this.m_ImpactLayers;
    condTriggerLayer.Trigger = this.Trigger;
    condTriggerLayer.BeUnitCampRelation = this.BeUnitCampRelation;
    return (IConditionComponent) condTriggerLayer;
  }

  public override bool OnCondition(BaseUnit unit)
  {
    if (!(unit is EntityUnit entityUnit))
      return false;
    int mask = (int) this.m_ImpactLayers;
    if (this.BeUnitCampRelation != BeUnitCampRelation.None)
    {
      if (mask != 0)
        mask &= unit.OriginalCreator.GetLayerMask(this.BeUnitCampRelation);
      else
        mask = unit.OriginalCreator.GetLayerMask(this.BeUnitCampRelation);
    }
    if (((int) this.m_ImpactLayers & 1 << LayerManager.MovingPlatform) != 0)
      mask |= 1 << LayerManager.MovingPlatform;
    if (((int) this.m_ImpactLayers & 1 << LayerManager.Wall) != 0)
      mask |= 1 << LayerManager.Wall;
    HashSet<Collider> colliderSet = (HashSet<Collider>) null;
    switch (this.Trigger)
    {
      case CondTriggerLayer.TriggerType.OnEnter:
        EventParams.OnTrigger onTrigger1;
        if (entityUnit.TryGetEventArg<EventParams.OnTrigger>(EntityTriggerType.OnEnter, out onTrigger1))
        {
          colliderSet = onTrigger1.CacheColliders;
          break;
        }
        break;
      case CondTriggerLayer.TriggerType.OnLeave:
        EventParams.OnTrigger onTrigger2;
        if (entityUnit.TryGetEventArg<EventParams.OnTrigger>(EntityTriggerType.OnLeave, out onTrigger2))
        {
          colliderSet = onTrigger2.CacheColliders;
          break;
        }
        break;
      case CondTriggerLayer.TriggerType.OnStay:
        EventParams.OnTrigger onTrigger3;
        if (entityUnit.TryGetEventArg<EventParams.OnTrigger>(EntityTriggerType.OnStay, out onTrigger3))
        {
          colliderSet = onTrigger3.CacheColliders;
          break;
        }
        break;
      default:
        EventParams.OnTrigger onTrigger4;
        if (entityUnit.TryGetEventArg<EventParams.OnTrigger>(EntityTriggerType.OnEnter, out onTrigger4))
        {
          colliderSet = onTrigger4.CacheColliders;
          break;
        }
        break;
    }
    if (colliderSet == null)
      return false;
    foreach (Collider collider in colliderSet)
    {
      if (!((Object) collider == (Object) null) && !((Object) collider.gameObject == (Object) null) && LayerMaskExtensions.Contains((LayerMask) mask, collider.gameObject.layer))
      {
        BeUnit beUnitByCollider = collider.TryGetBeUnitByCollider();
        if (beUnitByCollider == null)
          return true;
        BeUnit ownerFromUnit = ConditionBase.GetOwnerFromUnit(unit);
        BeUnit beUnit = beUnitByCollider;
        if (beUnitByCollider is EntityUnit)
        {
          if (beUnitByCollider.OriginalCreator != null)
            beUnit = beUnitByCollider.OriginalCreator;
          else
            continue;
        }
        if (this.BeUnitCampRelation == BeUnitCampRelation.None)
          return true;
        if (!BeUnitCampUtility.CheckSelf(this.BeUnitCampRelation))
        {
          if ((!BeUnitCampUtility.CheckTeam(this.BeUnitCampRelation) || ownerFromUnit != beUnit) && BeUnitCampUtility.CheckRelation(this.BeUnitCampRelation, ownerFromUnit.BeUnitCamp, beUnit.BeUnitCamp))
            return true;
        }
        else if (ownerFromUnit == beUnit || BeUnitCampUtility.CheckRelation(this.BeUnitCampRelation, ownerFromUnit.BeUnitCamp, beUnit.BeUnitCamp))
          return true;
      }
    }
    return false;
  }

  public override bool OnCondition() => this.OnCondition(this.beUnit);

  public enum TriggerType
  {
    OnEnter,
    OnLeave,
    OnStay,
  }
}
