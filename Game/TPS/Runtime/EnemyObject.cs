// Decompiled with JetBrains decompiler
// Type: TPS.RunTime.EnemyObject
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using BehaviorDesigner.Runtime;
using CODEROR.Scripts.Battle.Multiplayer;
using MEC;
using Opsive.UltimateCharacterController.Character;
using Opsive.UltimateCharacterController.Game;
using Opsive.UltimateCharacterController.Utility;
using Pathfinding;
using RootMotion.FinalIK;
using Sirenix.Utilities;
using System;
using System.Collections;
using System.Collections.Generic;
using TPSData;
using TPSFramework;
using UnityEngine;

#nullable disable
namespace TPS.RunTime;

public class EnemyObject : BeAIObject, IAxisOfRotUnitPoint, IBeObjectConfig<EnemyAsset>
{
  private const float c_ColliderSpacing = 1f;
  private AxisOfRotPointCtrl axisOfRotPointCtrl;
  private bool isHitCoolDown;
  private int m_behaviourConfID;
  private readonly List<NodeLink2> prevLinks = new List<NodeLink2>();

  public EnemyAsset ObjectConfig { get; set; }

  public override ScriptableObject objectAsset => (ScriptableObject) this.ObjectConfig;

  public EnemyUnit beUnit
  {
    get => (EnemyUnit) base.beUnit;
    set => base.beUnit = (BeAIUnit) value;
  }

  public HitReaction hitReaction { get; private set; }

  public string AssetPath => AssetPathUtility.GetEnemyAssetPath(this.beUnit.ExcelID);

  public void OnLoadAsset(EnemyAsset asset)
  {
    if ((UnityEngine.Object) this.transform == (UnityEngine.Object) null)
      return;
    this.ObjectConfig = asset;
    this.SetLocalScale(this.ObjectConfig.scale * this.transform.localScale);
    if ((UnityEngine.Object) this.AI != (UnityEngine.Object) null)
    {
      this.AI.radius = this.ObjectConfig.richAIData.Radius;
      this.AI.height = this.ObjectConfig.richAIData.Height;
      this.AI.wallDist = this.ObjectConfig.richAIData.Radius + 0.5f;
      this.AI.PerFrame = this.ObjectConfig.richAIData.PerFrame;
      this.AI.wallForce = 100f;
    }
    this.CapsuleRadius = this.AI.radius;
    if ((UnityEngine.Object) this.rvo != (UnityEngine.Object) null)
    {
      this.rvo.priority = this.ObjectConfig.RVOCtrlData.priority;
      this.rvo.maxNeighbours = this.ObjectConfig.RVOCtrlData.maxNeighbours;
      this.rvo.layer = this.ObjectConfig.RVOCtrlData.layer;
      this.rvo.collidesWith = this.ObjectConfig.RVOCtrlData.collidesWith;
      this.rvo.agentTimeHorizon = this.ObjectConfig.RVOCtrlData.AgentTimeHorizon;
      this.rvo.obstacleTimeHorizon = this.ObjectConfig.RVOCtrlData.ObstacleTimeHorizon;
    }
    this.axisOfRotPointCtrl = new AxisOfRotPointCtrl((IAxisOfRotUnitPoint) this);
  }

  protected internal override void OnInit(object userData)
  {
    base.OnInit(userData);
    this.RefreshBeUnit(userData);
  }

  private void RefreshBeUnit(object userData)
  {
    this.beUnit = userData as EnemyUnit;
    this.beUnit.beObject = this;
  }

  protected override void FindComponent()
  {
    base.FindComponent();
    this.hitReaction = this.gameObject.GetComponent<HitReaction>();
    this.SetGrounderIKEnable(false);
  }

  protected internal override void OnPreLoad(object userData)
  {
    base.OnPreLoad(userData);
    this.RefreshBeUnit(userData);
    this.PreLoadAnim();
    this.PreLoadBehaviorTree();
  }

  private async void PreLoadBehaviorTree()
  {
    EnemyObject enemyObject = this;
    string behaviorPath;
    EnemyLevelSht enemyLevelSht;
    if (enemyObject.beUnit == null)
    {
      behaviorPath = (string) null;
      enemyLevelSht = (EnemyLevelSht) null;
    }
    else if (enemyObject.beUnit.EnemyLevelID == EnvironmentManager.EnvironmentLevelID)
    {
      behaviorPath = (string) null;
      enemyLevelSht = (EnemyLevelSht) null;
    }
    else
    {
      int behaviourConfID = 0;
      behaviorPath = "";
      enemyLevelSht = Singleton<ExcelDataLoader>.GetInstance().Get<EnemyLevelSht>(enemyObject.beUnit.EnemyLevelID);
      if (enemyLevelSht == null)
      {
        LogManager.LogError($"[PreLoadBehaviorTree]  {enemyObject.beUnit.EnemyLevelID} error");
        behaviorPath = (string) null;
        enemyLevelSht = (EnemyLevelSht) null;
      }
      else
      {
        enemyObject.PreloadBehaviourID = enemyObject.beUnit.GetBehaviourID();
        behaviourConfID = enemyObject.beUnit.GetBehaviourConfigID();
        ExternalBehavior data = Singleton<EnemyManager>.GetInstance().GetBehaviorData(enemyLevelSht.BehaviorID);
        if ((UnityEngine.Object) data == (UnityEngine.Object) null)
        {
          ResourceSheetMananger.GetPath(enemyLevelSht.BehaviorID, ref behaviorPath);
          behaviorPath = AssetPathUtility.GetScriptableObjectAsset(behaviorPath);
          data = await ResourceManager.LoadAssetsAsync<ExternalBehavior>(behaviorPath);
          if ((UnityEngine.Object) data != (UnityEngine.Object) null)
            Singleton<EnemyManager>.GetInstance().AddBehaviorData(enemyLevelSht.BehaviorID, data);
        }
        if ((UnityEngine.Object) data == (UnityEngine.Object) null)
        {
          LogManager.LogError("@策划 行为树路径错误" + behaviorPath);
          behaviorPath = (string) null;
          enemyLevelSht = (EnemyLevelSht) null;
        }
        else if (enemyObject.beUnit == null)
        {
          behaviorPath = (string) null;
          enemyLevelSht = (EnemyLevelSht) null;
        }
        else if ((UnityEngine.Object) enemyObject.beUnit.beObject == (UnityEngine.Object) null)
        {
          behaviorPath = (string) null;
          enemyLevelSht = (EnemyLevelSht) null;
        }
        else
        {
          enemyObject.behaviorTree.DisableBehavior();
          enemyObject.behaviorTree.OnBehaviorRestarted();
          enemyObject.behaviorTree.RestartWhenComplete = true;
          enemyObject.behaviorTree.StartWhenEnabled = false;
          enemyObject.behaviorTree.AsynchronousLoad = false;
          if ((UnityEngine.Object) enemyObject.behaviorTree.ExternalBehavior != (UnityEngine.Object) data)
            enemyObject.behaviorTree.ExternalBehavior = data;
          enemyObject.m_behaviourConfID = behaviourConfID;
          enemyObject.behaviorTree.OnBehaviorStart -= new Behavior.BehaviorHandler(enemyObject.OnBehaviorStart);
          enemyObject.behaviorTree.OnBehaviorStart += new Behavior.BehaviorHandler(enemyObject.OnBehaviorStart);
          if (!((UnityEngine.Object) BehaviorManager.instance == (UnityEngine.Object) null))
          {
            behaviorPath = (string) null;
            enemyLevelSht = (EnemyLevelSht) null;
          }
          else
          {
            Behavior.CreateBehaviorManager();
            behaviorPath = (string) null;
            enemyLevelSht = (EnemyLevelSht) null;
          }
        }
      }
    }
  }

  private void OnBehaviorStart(Behavior behaviourTree)
  {
    GameEventEnemyAITree.SetBehaviorConfig(behaviourTree, this.m_behaviourConfID);
  }

  protected internal override void OnShow(object userData)
  {
    this.RefreshBeUnit(userData);
    base.OnShow(userData);
    if ((bool) (UnityEngine.Object) this.cRigidbody)
    {
      this.cRigidbody.useGravity = false;
      this.cRigidbody.isKinematic = true;
    }
    this.beUnit.OnInit();
    this.HurtBox.EnableCollider(true);
    if ((bool) (UnityEngine.Object) this.Colliders)
      this.Colliders.SetLayerRecursively(this.CollidersLayer);
    if ((bool) (UnityEngine.Object) this.Blocks)
      this.Blocks.SetLayerRecursively(this.BlocksLayer);
    if ((UnityEngine.Object) this.AI != (UnityEngine.Object) null)
      this.AI.canMove = true;
    this.OnObjectCreate();
    this.beUnit.OnCreate();
    this.transform.SetPositionAndRotation(this.beUnit.BornPos, Quaternion.identity);
    this.beUnit.OnShowCallBack((BeObject) this);
    if ((UnityEngine.Object) this.AnimStateController != (UnityEngine.Object) null)
      this.AnimStateController.Resume();
    if ((UnityEngine.Object) this.Colliders != (UnityEngine.Object) null)
      this.Colliders.gameObject.CustomActive(true);
    if (this.beUnit.EnemyLevelID != EnvironmentManager.EnvironmentLevelID)
    {
      this.UpdateMoveSpd(this.beUnit.CalculateMoveSpd());
      if ((UnityEngine.Object) this.behaviorTree != (UnityEngine.Object) null)
        this.behaviorTree.enabled = false;
      this.SetAStart();
      Singleton<LevelManager>.instance.AddLevelEmyBuff(this.beUnit);
    }
    this.InitRimMccColorListenerAndInvoke();
  }

  private void SetName()
  {
    if (this.gameObject.name.Contains("@"))
      return;
    this.gameObject.name = $"{this.name}@{this.beUnit.ExcelID}@{this.beUnit?.UID}";
  }

  protected override void SetAStart()
  {
    base.SetAStart();
    if ((UnityEngine.Object) this.seeker != (UnityEngine.Object) null)
    {
      this.seeker.SetSelfLinkJumpHeight((ILinkUnitOwner) this.beUnit);
      this.seeker.RegisterModifier((IPathModifier) this);
    }
    this.InitFly();
  }

  public override void OnObjectCreate()
  {
    if (this.beUnit.EnemyLevelID != EnvironmentManager.EnvironmentLevelID)
      base.OnObjectCreate();
    else
      this.LoadScriptableObject();
    switch (this.beUnit.EnemyLevelSht.EnmType)
    {
      case EnmType.Elite:
      case EnmType.Epic:
        this.AI.IgnoreCanmove = true;
        break;
    }
  }

  public override void OnDeadAnimator()
  {
    if (!((UnityEngine.Object) this.Animator != (UnityEngine.Object) null))
      return;
    AnimatorMonitor.EDeadType deadType = AnimatorMonitor.EDeadType.Normal;
    float num = 140f;
    switch (this.beUnit.EnemyLevelSht.EnmType)
    {
      case EnmType.Elite:
      case EnmType.Epic:
        num = 190f;
        break;
    }
    if ((double) this.beUnit.DeadFalter > (double) num)
      deadType |= AnimatorMonitor.EDeadType.Falter;
    if (this.beUnit.HasFlag(AIFlag.CanFly))
      deadType |= AnimatorMonitor.EDeadType.SpecialInAir;
    this.Animator.OnDead(deadType);
  }

  protected override void FindHurtBoxComponent()
  {
    this.Colliders = this.transform.Find("Colliders");
    if ((UnityEngine.Object) this.Colliders == (UnityEngine.Object) null)
    {
      LogManager.LogError($"@策划 【{this.name}】 未配置碰撞框!");
    }
    else
    {
      this.CollidersLayer = this.Colliders.gameObject.layer;
      this.Colliders.gameObject.CustomActive(true);
      this.HurtBox = this.Colliders.GetComponentInChildren<HurtBox>();
      if ((UnityEngine.Object) this.HurtBox != (UnityEngine.Object) null)
        this.HurtBox.Init((BeObject) this);
      else
        LogManager.LogError($"@策划【{this.name}】 未配置碰撞框！");
      this.Blocks = this.transform.Find("Blocks");
      if ((UnityEngine.Object) this.Blocks != (UnityEngine.Object) null)
        this.BlocksLayer = this.Blocks.gameObject.layer;
      this.DatumBox = this.transform.GetComponentInChildren<DatumBox>();
      if (!((UnityEngine.Object) this.DatumBox != (UnityEngine.Object) null))
        return;
      this.DatumBox.Init();
    }
  }

  protected override void RefreshBeObject()
  {
    base.RefreshBeObject();
    this.transform.localScale = this.beUnit.EnemyLevelSht.Size * Vector3.one;
    this.BeObjectPoint.SetNormalPoint(this.beUnit.EnemySht.HitSkeleton);
  }

  protected override void LoadScriptableObject()
  {
    if (string.IsNullOrEmpty(this.AssetPath))
      return;
    EnemyAsset data = Singleton<EnemyManager>.GetInstance().GetData(this.beUnit.ExcelID);
    if ((UnityEngine.Object) data == (UnityEngine.Object) null)
      ResourceManager.LoadAsset<EnemyAsset>(this.AssetPath, (CallBack<EnemyAsset>) (asset =>
      {
        Singleton<EnemyManager>.GetInstance().AddData(this.beUnit.ExcelID, asset);
        this.OnLoadAsset(asset);
      }));
    else
      this.OnLoadAsset(data);
  }

  public override void OnObjectRecycle()
  {
    this.axisOfRotPointCtrl?.Dispose();
    this.ResetModifer();
    this.ResetModifyState();
    if (this.Entity.Id > 0)
      EntityExtension.HideEntityWithLoading(this.Entity);
    base.OnObjectRecycle();
    this.UnInitRimMccColorListenerAndInvoke();
  }

  protected override void CheckHeightPerformance(int type)
  {
    if (type == 1 && this.beUnit.EnemyLevelSht != null && this.beUnit.EnemyLevelSht.EnmType == EnmType.Epic)
      return;
    if (this.beUnit.IsCharacterCamp())
      this.SnapToLastGoodPosition();
    else if (RoomManagerDemo.IsInMultiplayerGameOrWaiting())
    {
      int networkedId = Singleton<RoomManagerDemo>.instance.GetNetworkedId((BeUnit) this.beUnit);
      if (networkedId != 0)
      {
        RoomManagerDemo.DelaySendDamage(networkedId, 1073741823 /*0x3FFFFFFF*/);
      }
      else
      {
        this.beUnit.SetDead(true);
        LogManager.LogError($"[掉落回收] 没找到nid为{networkedId}的enemyUnit");
      }
    }
    else
      this.beUnit.SetDead(true);
  }

  public override BeUnit GetAttackTarget()
  {
    BeUnit attackTarget = base.GetAttackTarget();
    if (attackTarget == null || attackTarget.Invalid())
      attackTarget = (BeUnit) Singleton<CharacterManager>.instance.Character;
    return attackTarget;
  }

  protected internal override void OnHide(bool isShutdown, object userData)
  {
    base.OnHide(isShutdown, userData);
  }

  public override bool SingleCast(
    Vector3 direction,
    Vector3 offset,
    int layers,
    ref RaycastHit hitInfo,
    QueryTriggerInteraction triggerInteraction = QueryTriggerInteraction.Ignore)
  {
    Vector3 lossyScale = this.transform.lossyScale;
    float radius1 = this.AI.radius;
    if (this.objectAsset is EnemyAsset objectAsset && objectAsset.UseRadius)
      radius1 = objectAsset.Radius;
    Vector3 firstEndCap;
    Vector3 secondEndCap;
    MathUtility.Cylinder2CapsuleColliderEndCaps(this.transform, new Vector3(0.0f, this.rvo.center, 0.0f), this.AI.height, radius1, this.transform.position + offset, this.transform.rotation, out firstEndCap, out secondEndCap);
    float radius2 = radius1 * Mathf.Max(lossyScale.x, lossyScale.z);
    return Physics.CapsuleCast(firstEndCap, secondEndCap, radius2, direction.normalized, out hitInfo, direction.magnitude + 1f, layers, triggerInteraction);
  }

  protected override Vector3 GetPosOnGround()
  {
    return !((UnityEngine.Object) this.AI == (UnityEngine.Object) null) ? this.AI.GetGroundPos(this.transform.position) : base.GetPosOnGround();
  }

  public override float GetEffectScale()
  {
    return (UnityEngine.Object) this.ObjectConfig == (UnityEngine.Object) null || (double) this.ObjectConfig.effectScale == 0.0 ? 1f : this.ObjectConfig.effectScale;
  }

  public override float GetBeHitEffectScale()
  {
    return (UnityEngine.Object) this.ObjectConfig == (UnityEngine.Object) null || (double) this.ObjectConfig.beHitEffectScale == 0.0 ? this.GetEffectScale() : this.ObjectConfig.beHitEffectScale * this.GetEffectScale();
  }

  protected override GameObject GetAimLockGameObject() => this.beUnit.GetAimLockGameObject();

  protected override Vector3? GetDynamicHitPos() => this.beUnit.GetDynamicHitPos();

  public override void TakeDamageAfter(DamageProcessInfo damageProcessInfo)
  {
    if (this.isHitCoolDown)
      return;
    this.isHitCoolDown = true;
    float delay = 1000f;
    if ((UnityEngine.Object) this.ObjectConfig != (UnityEngine.Object) null)
      delay = (float) this.ObjectConfig.BeHitCd / 1000f;
    Timing.CallDelayed(delay, (Action) (() => this.isHitCoolDown = false));
    base.TakeDamageAfter(damageProcessInfo);
  }

  protected override void OnHitAnimator(DamageProcessInfo damageProcessInfo)
  {
    float num = damageProcessInfo.damage / this.beUnit.GetAttrValue(AttributeType.MaxHp, AttributeStateType.Final, false);
    float? hitWeightRatio = ((EnemyAsset) this.objectAsset)?.HitWeightRatio;
    float hitWeight = (float) (num * hitWeightRatio ?? 0.34999999403953552);
    if (!(bool) (UnityEngine.Object) this.Animator)
      return;
    this.Animator.SetHit(true, hitWeight: hitWeight);
  }

  protected override void ShowJumpEffect()
  {
    int jumpEffectId = ((EnemyAsset) this.objectAsset).jumpEffectID;
    int effectTimer = ((EnemyAsset) this.objectAsset).jumpEffectTimer;
    TPSData.PointType jumpEffectPoint = ((EnemyAsset) this.objectAsset).jumpEffectPoint;
    if (jumpEffectId == 0)
      return;
    EntityExtension.ShowCommonEntity(jumpEffectId, (TPSFramework.CreateBeObjectSuccessCallback) (bornEff =>
    {
      bornEff.transform.position = this.GetPointPos(jumpEffectPoint);
      Timing.CallDelayed((float) effectTimer / 1000f, (Action) (() => EntityExtension.HideCommonEntity((BaseObject) bornEff)));
    }));
  }

  protected override void ShowLandEffect()
  {
    int fallEffectId = ((EnemyAsset) this.objectAsset).fallEffectID;
    int effectTimer = ((EnemyAsset) this.objectAsset).fallEffectTimer;
    TPSData.PointType jumpEffectPoint = ((EnemyAsset) this.objectAsset).fallEffectPoint;
    if (fallEffectId == 0)
      return;
    EntityExtension.ShowCommonEntity(fallEffectId, (TPSFramework.CreateBeObjectSuccessCallback) (bornEff =>
    {
      bornEff.transform.position = this.GetPointPos(jumpEffectPoint);
      Timing.CallDelayed((float) effectTimer / 1000f, (Action) (() => EntityExtension.HideCommonEntity((BaseObject) bornEff)));
    }));
  }

  public void StopAIMove()
  {
    if (!(bool) (UnityEngine.Object) this.AI)
      return;
    this.AI.StopMove();
  }

  protected override void InternalSetVisible(bool visible)
  {
    this.ChangeBehaviorTreeState(visible);
    this.VisibleEvent(visible);
    base.InternalSetVisible(visible);
  }

  public override void UpdateAnim(float timer)
  {
    if (!this.Visible)
      return;
    base.UpdateAnim(timer);
  }

  protected override void UpdateAnimatorSpd()
  {
    float num = this.moveSpd * this.moveScale;
    this.Animator.RunSpdMult = num / this.gameObject.transform.localScale.x;
    this.Animator.MoveSpdMult = num / this.gameObject.transform.localScale.x;
  }

  protected override void IgnoreColliderOnDead()
  {
    if ((UnityEngine.Object) this.Colliders != (UnityEngine.Object) null)
      this.Colliders.gameObject.CustomActive(false);
    if (!((UnityEngine.Object) this.Blocks != (UnityEngine.Object) null))
      return;
    this.Blocks.SetLayerRecursively(LayerManager.SubCharacter);
  }

  public GameObject GetPointObj(TPSData.PointType pointType)
  {
    return this.BeObjectPoint.GetPointObj(pointType);
  }

  public void SetPointObj(TPSData.PointType pointType, GameObject obj)
  {
    this.BeObjectPoint.SetPointObj(pointType, obj);
  }

  public BeObject BeObject => (BeObject) this;

  public float GetAxisOfRotSpeed(TPSData.PointType pointType)
  {
    return pointType != TPSData.PointType.buffPoint ? this.ObjectConfig.entityPointRotSpeed : this.ObjectConfig.buffPointRotSpeed;
  }

  public float GetAxisOfRotRider(TPSData.PointType pointType)
  {
    return pointType != TPSData.PointType.buffPoint ? this.ObjectConfig.entityPointOffset : this.ObjectConfig.buffPointOffset;
  }

  public Vector3 GetAxisOfRotPointPos(TPSData.PointType pointType, out int index, out GameObject follow)
  {
    index = 1;
    follow = this.transform.gameObject;
    if (pointType != TPSData.PointType.buffPoint && pointType != TPSData.PointType.entityPoint)
    {
      LogManager.LogError($"不支持 pointType={pointType},作为公转挂点类型 ");
      return this.transform.position;
    }
    if (!((UnityEngine.Object) this.ObjectConfig == (UnityEngine.Object) null))
      return this.axisOfRotPointCtrl.GetPointPos(pointType, ref index, ref follow);
    LogManager.LogError($"缺少资源配置文件 ID={this.beUnit?.ExcelID} ");
    return this.transform.position;
  }

  public void RegisterAxisOfRotPointObj(TPSData.PointType pointType, int index, GameObject eff)
  {
    this.axisOfRotPointCtrl?.RegistrPointObj(pointType, index, eff);
  }

  public void RemoveAxisOfRotPointObj(TPSData.PointType pointType, int index, GameObject eff)
  {
    this.axisOfRotPointCtrl?.RemovePointObj(pointType, index, eff);
  }

  public void ApplyPureKnockback(float knockbackDistance, Vector3? knockbackDirection = null)
  {
    if ((double) knockbackDistance <= 0.0)
      return;
    this.AddForce((!knockbackDirection.HasValue ? (this.gameObject.transform.position - Singleton<CharacterManager>.GetInstance().CharacterObj.transform.position).WithY(0.0f).normalized : knockbackDirection.Value.normalized) * knockbackDistance);
  }

  public void ApplyPureKnockback(DamageProcessInfo damageProcessInfo, float knockbackDistance)
  {
    if ((double) knockbackDistance <= 0.0 || damageProcessInfo?.Attacker == null)
      return;
    this.AddForce((this.gameObject.transform.position - damageProcessInfo.Attacker.beObject.gameObject.transform.position).WithY(0.0f).normalized * knockbackDistance);
  }

  protected override IEnumerator EndLinkJump(Vector3 finalPos)
  {
    yield return (object) base.EndLinkJump(finalPos);
    this.InverseLinks();
  }

  public override void Apply(Path p)
  {
    this.InverseLinks();
    this.prevLinks.Clear();
    List<GraphNode> path = p.path;
    if (LinqExtensions.IsNullOrEmpty<GraphNode>((IList<GraphNode>) path))
      return;
    for (int index1 = 0; index1 < path.Count; ++index1)
    {
      NodeLink2 nodeLink = NodeLink2.GetNodeLink(path[index1]);
      if ((bool) (UnityEngine.Object) nodeLink)
      {
        int index2 = index1;
        uint graphIndex = path[index2].GraphIndex;
        int index3 = index1 + 1;
        while (index3 < path.Count && (int) path[index3].GraphIndex == (int) graphIndex)
          ++index3;
        index1 = index3 - 1;
        if (index1 - index2 > 1)
          LogManager.LogError("NodeLink2 path length greater than two (2) nodes. " + (index1 - index2).ToString());
        else if (index1 - index2 == 0)
          continue;
        nodeLink.beOccupied = true;
        nodeLink.occupiedUnit = (ILinkUnitOwner) this.beUnit;
        this.prevLinks.Add(nodeLink);
      }
    }
  }

  private void InverseLinks()
  {
    if (this.prevLinks == null)
      return;
    for (int index = 0; index < this.prevLinks.Count; ++index)
    {
      if ((bool) (UnityEngine.Object) this.prevLinks[index])
      {
        this.prevLinks[index].beOccupied = false;
        this.prevLinks[index].occupiedUnit = (ILinkUnitOwner) null;
      }
    }
  }
}
