// Decompiled with JetBrains decompiler
// Type: LinkLineComponent
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using GameFramework;
using MEC;
using Opsive.Shared.Events;
using System;
using System.Collections.Generic;
using System.Linq;
using TPS.RunTime;
using TPSFramework;
using UnityEngine;

#nullable disable
public class LinkLineComponent : EntityComponentBase
{
  public SharedPBeUnit m_Node1Unit;
  public SharedPVector3 m_Node1Pos;
  public TPSData.PointType m_Node1Point;
  public SharedPBeUnit m_Node2Unit;
  public SharedPVector3 m_Node2Pos;
  public SharedPBeUnitList m_Node2UnitList;
  public TPSData.PointType m_Node2Point;
  public SharedPFloat m_LineMaxLenght;
  public SharedPBool m_ReLinkAfterOutOfMaxLength;
  public SharedPFloat m_LifeTime;
  public SharedPInt m_Node1EffectId;
  public SharedPInt m_Node2EffectId;
  public SharedPInt m_LineEffectId;
  public MyLayerMask m_ImpactLayer;
  public SharedPFloat m_LineTriggerRadius;
  public SharedPFloat m_DamageInterval;
  public SingleDamageComponent SingleDamage;
  private Dictionary<int, LinkLineComponent.LinkLineInfo> _linkLineInfos;
  private CoroutineHandle _timer;

  public override void EditorInit()
  {
    this.m_Node1Unit = SharedPBeUnit.Acquire();
    this.m_Node1Pos = SharedPVector3.Acquire();
    this.m_Node2Unit = SharedPBeUnit.Acquire();
    this.m_Node2Pos = SharedPVector3.Acquire();
    this.m_Node2UnitList = SharedPBeUnitList.Acquire();
    this.m_LineMaxLenght = SharedPFloat.Acquire();
    this.m_ReLinkAfterOutOfMaxLength = SharedPBool.Acquire();
    this.m_LifeTime = SharedPFloat.Acquire();
    this.m_Node1EffectId = SharedPInt.Acquire();
    this.m_Node2EffectId = SharedPInt.Acquire();
    this.m_LineEffectId = SharedPInt.Acquire();
    this.m_LineTriggerRadius = SharedPFloat.Acquire();
    this.m_DamageInterval = SharedPFloat.Acquire();
    this.SingleDamage = ReferencePool.Acquire<SingleDamageComponent>();
  }

  public override void OnAwake(int uid)
  {
    this.m_Node1Unit?.SafeSetReferenceID(uid);
    this.m_Node1Pos?.SafeSetReferenceID(uid);
    this.m_Node2Unit?.SafeSetReferenceID(uid);
    this.m_Node2Pos?.SafeSetReferenceID(uid);
    this.m_Node2UnitList?.SafeSetReferenceID(uid);
    this.m_LineMaxLenght?.SafeSetReferenceID(uid);
    this.m_ReLinkAfterOutOfMaxLength?.SafeSetReferenceID(uid);
    this.m_LifeTime?.SafeSetReferenceID(uid);
    this.m_Node1EffectId?.SafeSetReferenceID(uid);
    this.m_Node2EffectId?.SafeSetReferenceID(uid);
    this.m_LineEffectId?.SafeSetReferenceID(uid);
    this.m_LineTriggerRadius?.SafeSetReferenceID(uid);
    this.m_DamageInterval?.SafeSetReferenceID(uid);
    if (this.SingleDamage == null)
      return;
    this.SingleDamage.UID = uid;
    this.SingleDamage.OwnerExcelID = this.OwnerExcelID;
    this.SingleDamage.OnAwake(uid);
  }

  public override IComponent Copy()
  {
    LinkLineComponent linkLineComponent = ReferencePool.Acquire<LinkLineComponent>();
    linkLineComponent.m_Node1Unit = this.m_Node1Unit?.Copy();
    linkLineComponent.m_Node1Pos = this.m_Node1Pos?.Copy();
    linkLineComponent.m_Node1Point = this.m_Node1Point;
    linkLineComponent.m_Node2Unit = this.m_Node2Unit?.Copy();
    linkLineComponent.m_Node2Pos = this.m_Node2Pos?.Copy();
    linkLineComponent.m_Node2UnitList = this.m_Node2UnitList?.Copy();
    linkLineComponent.m_Node2Point = this.m_Node2Point;
    linkLineComponent.m_LineMaxLenght = this.m_LineMaxLenght?.Copy();
    linkLineComponent.m_ReLinkAfterOutOfMaxLength = this.m_ReLinkAfterOutOfMaxLength?.Copy();
    linkLineComponent.m_LifeTime = this.m_LifeTime?.Copy();
    linkLineComponent.m_Node1EffectId = this.m_Node1EffectId?.Copy();
    linkLineComponent.m_Node2EffectId = this.m_Node2EffectId?.Copy();
    linkLineComponent.m_LineEffectId = this.m_LineEffectId?.Copy();
    linkLineComponent.m_ImpactLayer = this.m_ImpactLayer;
    linkLineComponent.m_LineTriggerRadius = this.m_LineTriggerRadius?.Copy();
    linkLineComponent.m_DamageInterval = this.m_DamageInterval?.Copy();
    linkLineComponent.SingleDamage = (SingleDamageComponent) this.SingleDamage?.Copy();
    return (IComponent) linkLineComponent;
  }

  public override void Clear()
  {
    SharedPBeUnit node1Unit = this.m_Node1Unit;
    if (node1Unit != null)
      ((IReference) node1Unit).Release();
    SharedPVector3 node1Pos = this.m_Node1Pos;
    if (node1Pos != null)
      ((IReference) node1Pos).Release();
    SharedPBeUnit node2Unit = this.m_Node2Unit;
    if (node2Unit != null)
      ((IReference) node2Unit).Release();
    SharedPVector3 node2Pos = this.m_Node2Pos;
    if (node2Pos != null)
      ((IReference) node2Pos).Release();
    SharedPBeUnitList node2UnitList = this.m_Node2UnitList;
    if (node2UnitList != null)
      ((IReference) node2UnitList).Release();
    SharedPFloat lineMaxLenght = this.m_LineMaxLenght;
    if (lineMaxLenght != null)
      ((IReference) lineMaxLenght).Release();
    SharedPBool afterOutOfMaxLength = this.m_ReLinkAfterOutOfMaxLength;
    if (afterOutOfMaxLength != null)
      ((IReference) afterOutOfMaxLength).Release();
    SharedPFloat lifeTime = this.m_LifeTime;
    if (lifeTime != null)
      ((IReference) lifeTime).Release();
    SharedPInt node1EffectId = this.m_Node1EffectId;
    if (node1EffectId != null)
      ((IReference) node1EffectId).Release();
    SharedPInt node2EffectId = this.m_Node2EffectId;
    if (node2EffectId != null)
      ((IReference) node2EffectId).Release();
    SharedPInt lineEffectId = this.m_LineEffectId;
    if (lineEffectId != null)
      ((IReference) lineEffectId).Release();
    SharedPFloat lineTriggerRadius = this.m_LineTriggerRadius;
    if (lineTriggerRadius != null)
      ((IReference) lineTriggerRadius).Release();
    SharedPFloat damageInterval = this.m_DamageInterval;
    if (damageInterval != null)
      ((IReference) damageInterval).Release();
    SingleDamageComponent singleDamage = this.SingleDamage;
    if (singleDamage == null)
      return;
    ((IReference) singleDamage).Release();
  }

  public override bool OnEnter()
  {
    this._linkLineInfos = new Dictionary<int, LinkLineComponent.LinkLineInfo>();
    SharedPFloat lifeTime = this.m_LifeTime;
    this._timer = Timing.CallContinuously(lifeTime != null ? lifeTime.Value : 3.40282343E+35f, new Action(this.OnUpdate));
    return base.OnEnter();
  }

  public override bool OnExit()
  {
    this.Dispose();
    return base.OnExit();
  }

  private void Dispose()
  {
    if (this._linkLineInfos == null)
      return;
    Timing.KillCoroutines(this._timer);
    foreach (KeyValuePair<int, LinkLineComponent.LinkLineInfo> linkLineInfo1 in this._linkLineInfos)
    {
      LinkLineComponent.LinkLineInfo linkLineInfo2 = linkLineInfo1.Value;
      EntityExtension.HideEntityWithLoading(linkLineInfo2.Node1Effect.Id);
      EntityExtension.HideEntityWithLoading(linkLineInfo2.Node2Effect.Id);
      EntityExtension.HideEntityWithLoading(linkLineInfo2.LineEffect.Id);
      linkLineInfo2.Node1Effect = (CommonEntityData) null;
      linkLineInfo2.Node2Effect = (CommonEntityData) null;
      linkLineInfo2.LineEffect = (CommonEntityData) null;
      linkLineInfo2.LineRendererGroup = (LineRendererGroup) null;
    }
    this._linkLineInfos = (Dictionary<int, LinkLineComponent.LinkLineInfo>) null;
  }

  private void OnUpdate()
  {
    foreach (BeUnit unit2 in this.EnumeratorUnit2())
    {
      if (unit2 == null)
      {
        Timing.KillCoroutines(this._timer);
        break;
      }
      int uid = unit2.UID;
      if (!this._linkLineInfos.ContainsKey(uid))
        this._linkLineInfos[uid] = new LinkLineComponent.LinkLineInfo();
      Vector3 node1;
      Vector3 node2;
      bool canLink;
      if (this.m_Node1Pos != null && this.m_Node2Pos != null)
      {
        node1 = this.m_Node1Pos.Value;
        node2 = this.m_Node2Pos.Value;
        canLink = this.CanLinkLineByPos(uid, ref node1, ref node2);
      }
      else
        canLink = this.CalLinkLine(uid, this.m_Node1Unit.Value, unit2, out node1, out node2);
      this.ReDrawLinkLine(uid, canLink, node1, node2);
      this.LinkLineDamage(uid, canLink, node1, node2);
    }
  }

  private IEnumerable<BeUnit> EnumeratorUnit2()
  {
    if (this.m_Node2Unit?.Value != null)
      yield return this.m_Node2Unit.Value;
    foreach (BeUnit beUnit in (IEnumerable<BeUnit>) this.m_Node2UnitList?.Value ?? Enumerable.Empty<BeUnit>())
      yield return beUnit;
  }

  private bool CalLinkLine(
    int token,
    BeUnit unit1,
    BeUnit unit2,
    out Vector3 node1,
    out Vector3 node2)
  {
    node1 = Vector3.zero;
    node2 = Vector3.zero;
    if (unit1.IsDead || unit1.isDestroyed || unit2.IsDead || unit2.isDestroyed)
      return false;
    node1 = unit1.beObject.GetPointPos(this.m_Node1Point);
    node2 = unit2.beObject.GetPointPos(this.m_Node2Point);
    return this.CanLinkLineByPos(token, ref node1, ref node2);
  }

  private bool CanLinkLineByPos(int token, ref Vector3 node1, ref Vector3 node2)
  {
    LinkLineComponent.LinkLineInfo linkLineInfo = this._linkLineInfos[token];
    bool flag = (double) (node2 - node1).sqrMagnitude <= (double) this.m_LineMaxLenght.Value * (double) this.m_LineMaxLenght.Value;
    if (!flag)
      linkLineInfo.LineHasBeenOutOfMaxLength = true;
    else if (linkLineInfo.LineHasBeenOutOfMaxLength)
    {
      SharedPBool afterOutOfMaxLength = this.m_ReLinkAfterOutOfMaxLength;
      if ((afterOutOfMaxLength != null ? (!afterOutOfMaxLength.Value ? 1 : 0) : 0) != 0)
        return false;
    }
    return flag;
  }

  private void ReDrawLinkLine(int token, bool canLink, Vector3 node1, Vector3 node2)
  {
    LinkLineComponent.LinkLineInfo info = this._linkLineInfos[token];
    Vector3 node2ToNode1Dir = node2 - node1;
    if (info.Node1Effect == null)
      info.Node1Effect = EntityExtension.ShowCommonEntity(this.m_Node1EffectId.Value, (TPSFramework.CreateBeObjectSuccessCallback) (node1Effect =>
      {
        if (node2ToNode1Dir == Vector3.zero)
          node2ToNode1Dir = new Vector3(0.0f, 0.0f, 0.0001f);
        node1Effect.CachedTransform.forward = node2ToNode1Dir;
        node1Effect.CachedTransform.position = node1;
        node1Effect.gameObject.CustomActive(canLink);
      }));
    else if ((bool) (UnityEngine.Object) info.Node1Effect.BeObject)
    {
      if (node2ToNode1Dir == Vector3.zero)
        node2ToNode1Dir = new Vector3(0.0f, 0.0f, 0.0001f);
      info.Node1Effect.BeObject.CachedTransform.forward = node2ToNode1Dir;
      info.Node1Effect.BeObject.CachedTransform.position = node1;
      info.Node1Effect.BeObject.gameObject.CustomActive(canLink);
    }
    if (info.Node2Effect == null)
      info.Node2Effect = EntityExtension.ShowCommonEntity(this.m_Node2EffectId.Value, (TPSFramework.CreateBeObjectSuccessCallback) (node2Effect =>
      {
        node2Effect.CachedTransform.forward = -node2ToNode1Dir;
        node2Effect.CachedTransform.position = node2;
        node2Effect.gameObject.CustomActive(canLink);
      }));
    else if ((bool) (UnityEngine.Object) info.Node2Effect.BeObject)
    {
      info.Node2Effect.BeObject.CachedTransform.forward = -node2ToNode1Dir;
      info.Node2Effect.BeObject.CachedTransform.position = node2;
      info.Node2Effect.BeObject.gameObject.CustomActive(canLink);
    }
    if (info.LineEffect == null)
    {
      info.LineEffect = EntityExtension.ShowCommonEntity(this.m_LineEffectId.Value, (TPSFramework.CreateBeObjectSuccessCallback) (lineEffect =>
      {
        info.LineRendererGroup = lineEffect.GetComponent<LineRendererGroup>();
        info.LineRendererGroup.SetPositions(new Vector3[2]
        {
          node1,
          node2
        });
        lineEffect.gameObject.CustomActive(canLink);
      }));
    }
    else
    {
      if (!(bool) (UnityEngine.Object) info.LineEffect.BeObject)
        return;
      info.LineRendererGroup.SetPositions(new Vector3[2]
      {
        node1,
        node2
      });
      info.LineEffect.BeObject.gameObject.CustomActive(canLink);
    }
  }

  private void LinkLineDamage(int token, bool canLink, Vector3 node1, Vector3 node2)
  {
    LinkLineComponent.LinkLineInfo linkLineInfo = this._linkLineInfos[token];
    if (canLink && (double) linkLineInfo.DamageTimer == 0.0)
    {
      Vector3 vector3 = node2 - node1;
      RaycastHit[] results = new RaycastHit[100];
      if (Physics.SphereCastNonAlloc(node1, this.m_LineTriggerRadius.Value, vector3.normalized, results, vector3.magnitude, (int) this.m_ImpactLayer, QueryTriggerInteraction.Ignore) == 0)
        return;
      List<BeUnit> beUnitList = new List<BeUnit>();
      for (int index = 0; index < results.Length; ++index)
      {
        RaycastHit raycastHit = results[index];
        if (!((UnityEngine.Object) raycastHit.collider == (UnityEngine.Object) null))
        {
          BeUnit beUnit = raycastHit.collider.gameObject.TryGetBeUnit();
          if (beUnit != null)
            beUnitList.Add(beUnit);
        }
      }
      if (!(this.SingleDamage.SingleDamage is SingleDamageComponent.BeUnitListSingleDamage singleDamage))
      {
        LogManager.LogError("@策划 LinkLineComponent的伤害组件需要使用BeUnitListSingleDamage");
        return;
      }
      singleDamage.BeUnitList.SetValue(beUnitList);
      this.SingleDamage.OnEnter();
      foreach (RaycastHit raycastHit in results)
        Opsive.Shared.Events.EventHandler.ExecuteEvent<Collider, Vector3, Vector3>((object) this.m_EntityGO, "OnEntityCollision", raycastHit.collider, raycastHit.point, Vector3.zero);
    }
    if (canLink)
    {
      linkLineInfo.DamageTimer += Time.deltaTime * 1000f;
      if ((double) linkLineInfo.DamageTimer <= (double) this.m_DamageInterval.Value)
        return;
      linkLineInfo.DamageTimer = 0.0f;
    }
    else
      linkLineInfo.DamageTimer = 0.0f;
  }

  private class LinkLineInfo
  {
    public CommonEntityData Node1Effect;
    public CommonEntityData Node2Effect;
    public CommonEntityData LineEffect;
    public LineRendererGroup LineRendererGroup;
    public bool LineHasBeenOutOfMaxLength;
    public float DamageTimer;
  }
}
