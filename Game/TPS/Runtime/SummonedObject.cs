// Decompiled with JetBrains decompiler
// Type: TPS.RunTime.SummonedObject
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using CODEROR.Scripts.Battle.Multiplayer;
using Opsive.Shared.Events;
using Opsive.UltimateCharacterController.Utility;
using System;
using TPS.RunTime.Battle;
using TPSFramework;
using UnityEngine;

#nullable disable
namespace TPS.RunTime;

public class SummonedObject : BeAIObject
{
  private EntityUnit _linkEntityUnit;
  private Follower followScript;
  private bool hasRegisterEvent;

  public SummonedUnit beUnit
  {
    get => (SummonedUnit) base.beUnit;
    set => base.beUnit = (BeAIUnit) value;
  }

  protected internal override void OnInit(object userData)
  {
    base.OnInit(userData);
    if ((bool) (UnityEngine.Object) this.HurtBox)
      this.HurtBox.gameObject.CustomActive(true);
    this.followScript = this.gameObject.SafeAddComponent<Follower>();
  }

  public override void OnDead()
  {
    this._linkEntityUnit?.SetDestroyed();
    base.OnDead();
  }

  protected internal override void OnShow(object userData)
  {
    this.RefreshBeUnit(userData);
    base.OnShow(userData);
    this.OnObjectCreate();
    this.transform.SetPositionAndRotation(this.beUnit.BornPos, this.beUnit.BornQuaternion);
    this.transform.localScale = this.beUnit.BornSize;
    this.beUnit.OnShowCallBack((BeObject) this);
    this.CreateEntity();
    this.HurtBox.EnableCollider(true);
  }

  private void RefreshBeUnit(object userData)
  {
    this.beUnit = userData as SummonedUnit;
    this.beUnit.beObject = this;
    this.beUnit.OnInit();
    this.beUnit.OnCreate();
  }

  private void SetName()
  {
    if (this.gameObject.name.Contains("@"))
      return;
    this.gameObject.name = $"[Summoned]@{this.beUnit.ExcelID}@{this.beUnit?.UID}";
  }

  private void CreateEntity()
  {
    int relationEntity = this.beUnit.SummonedSht.RelationEntity;
    if (relationEntity <= 0)
      return;
    this._linkEntityUnit = Singleton<EntityManager>.GetInstance().CreateEntityAsync(relationEntity, this.transform.position, this.transform.rotation, (BeObject) this, callBack: (CreateBeObjectSuccessCallback) (beObject =>
    {
      this.followScript.SetFollow(beObject.transform);
      this.followScript.constraintActive = true;
      if (!(beObject.beUnit is EntityUnit beUnit2))
        return;
      beUnit2.SharedDestParamsArray = SharedParamsArray.New(this.beUnit.LinkEntityDestParamsArray);
      beUnit2.SharedDestParamsArray.Use();
    }));
    BeUnitSnapShot.SnapShotAndUse((BeUnit) this._linkEntityUnit);
    Opsive.Shared.Events.EventHandler.RegisterEvent<EntityUnit>((object) this.beUnit, "OnEntityDestroy", new Action<EntityUnit>(this.OnLinkEntityUnitDestroy));
    this.hasRegisterEvent = true;
  }

  private void OnLinkEntityUnitDestroy(EntityUnit entityUnit)
  {
    if (entityUnit != this._linkEntityUnit)
      return;
    this.beUnit.SetDead();
  }

  public override void OnObjectRecycle()
  {
    base.OnObjectRecycle();
    if (this.Entity.Id > 0)
      EntityExtension.HideEntityWithLoading(this.Entity.Id);
    if (!this.hasRegisterEvent)
      return;
    Opsive.Shared.Events.EventHandler.UnregisterEvent<EntityUnit>((object) this.beUnit, "OnEntityDestroy", new Action<EntityUnit>(this.OnLinkEntityUnitDestroy));
    this.hasRegisterEvent = false;
  }

  protected override void CheckHeightPerformance(int type)
  {
    if (RoomManagerDemo.IsInMultiplayerGameOrWaiting())
    {
      int networkedId = Singleton<RoomManagerDemo>.instance.GetNetworkedId((BeUnit) this.beUnit);
      if (networkedId != 0)
        RoomManagerDemo.DelaySendDamage(networkedId, 1073741823 /*0x3FFFFFFF*/);
      else
        this.beUnit.SetDead();
    }
    else
      this.beUnit.SetDead();
  }

  public override bool SingleCast(
    Vector3 direction,
    Vector3 offset,
    int layers,
    ref RaycastHit hitInfo,
    QueryTriggerInteraction triggerInteraction = QueryTriggerInteraction.Ignore)
  {
    CapsuleCollider hurtCollider = this.HurtBox.hurtCollider as CapsuleCollider;
    Vector3 firstEndCap;
    Vector3 secondEndCap;
    MathUtility.CapsuleColliderEndCaps(hurtCollider, this.transform.position, this.transform.rotation, out firstEndCap, out secondEndCap);
    float radius = hurtCollider.radius * MathUtility.ColliderRadiusMultiplier((Collider) hurtCollider);
    return Physics.CapsuleCast(firstEndCap + offset, secondEndCap + offset, radius, direction.normalized, out hitInfo, direction.magnitude, layers, triggerInteraction);
  }

  public override string GetVisualPath()
  {
    return $"Data/VisualData/VisualGraphs/Summoned/RuntimeData/Visual_{this.beUnit.ExcelID}";
  }
}
