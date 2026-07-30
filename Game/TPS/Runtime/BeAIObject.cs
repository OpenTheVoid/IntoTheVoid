// Decompiled with JetBrains decompiler
// Type: TPS.RunTime.BeAIObject
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using BehaviorDesigner.Runtime;
using GameFramework;
using MEC;
using Opsive.Shared.Events;
using Opsive.UltimateCharacterController.Game;
using Pathfinding;
using Pathfinding.RVO;
using System;
using System.Collections;
using System.Collections.Generic;
using TPS.RunTime.Battle.Manager;
using TPS.RunTime.Map;
using TPS.RunTime.Movement;
using TPS.RunTime.Spline;
using TPSData;
using UnityEngine;

#nullable disable
namespace TPS.RunTime;

public class BeAIObject : BeObject, IPathModifier
{
  private ScriptableObject _objectAsset;
  private HashSet<int> _hitFlyFilter;
  private bool AStartDisposed;
  private bool m_Grounded;
  private float recordSeed;
  private float recordTimer;
  private bool lastBehaviorTreeEnable;
  private static float MoveWaitTime;
  private static float LandWaitTime;
  private Vector3 lastGoodPosition;
  private bool isRespawning;
  private CoroutineHandle delayRespawnHandle;

  public DatumBox DatumBox { get; protected set; }

  public RichAI AI { get; private set; }

  protected Seeker seeker { get; set; }

  protected RVOController rvo { get; set; }

  public BehaviorTree behaviorTree { get; protected set; }

  public Rigidbody cRigidbody { get; protected set; }

  public float CapsuleRadius { get; set; }

  public int PreloadBehaviourID { get; set; }

  public Vector3 spawnerPosition { get; set; }

  public PatrolType partolType { get; set; }

  public Vector3[] patrolPointGroup { get; set; }

  public float randomPatrolRange { get; set; }

  public Seeker Seeker => this.seeker;

  public override ScriptableObject objectAsset => this._objectAsset;

  public BeAIUnit beUnit
  {
    get => (BeAIUnit) base.beUnit;
    set => base.beUnit = (BeUnit) value;
  }

  public bool TryGetHitFlyEntityFilter(int excelID)
  {
    return this._hitFlyFilter == null || this._hitFlyFilter.Contains(excelID);
  }

  public void AddHitFlyFilterEntity(int excelID)
  {
    if (this._hitFlyFilter == null)
      this._hitFlyFilter = new HashSet<int>();
    this._hitFlyFilter.Add(excelID);
  }

  public void AddForce(Vector3 force)
  {
    if (!((UnityEngine.Object) this.cRigidbody != (UnityEngine.Object) null))
      return;
    this.cRigidbody.velocity = Vector3.zero;
    this.cRigidbody.useGravity = true;
    this.cRigidbody.isKinematic = false;
    this.cRigidbody.AddForce(force, ForceMode.VelocityChange);
  }

  public bool inAppearState { get; private set; }

  public int Order => 100;

  protected virtual float endReachedDistance => 0.1f;

  protected virtual float parabolaHeight => this.beUnit.aiData?.aiConfig?.parabolaHeight ?? 1.5f;

  protected virtual float gravity => this.beUnit.aiData?.aiConfig?.parabolaGravity ?? -9.8f;

  protected virtual float linkRotSpeed => this.beUnit.aiData?.aiConfig?.rotationSpeed ?? 360f;

  public bool nodeLinkCanTraverse { get; protected set; }

  public void EnterAppearState()
  {
    this.Visible = false;
    this.inAppearState = true;
    this.beUnit.AddState(StateFlag.StopAITree);
    this.ChangeAIState(false);
  }

  public void ShowAppearObj() => this.Visible = true;

  public void ExitAppearState()
  {
    this.Visible = true;
    this.inAppearState = false;
    this.beUnit.RemoveState(StateFlag.StopAITree);
    if (this.beUnit.aiData == null)
    {
      if (!(this.beUnit is EnemyUnit beUnit))
        return;
      beUnit.OnBornAfter();
    }
    else
      this.ChangeAIState(true);
  }

  public void SetDynamicAttackTarget(BeUnit target) => this.m_TargetUnit = target;

  public void ClearDynamicAttackTarget() => this.m_TargetUnit = (BeUnit) null;

  public override BeUnit GetAttackTarget()
  {
    if (this.m_TargetUnit != null)
    {
      if (!this.m_TargetUnit.Invalid())
        return this.m_TargetUnit;
      this.m_TargetUnit = (BeUnit) null;
    }
    BeUnit attackTarget1 = base.GetAttackTarget();
    if ((attackTarget1 != null ? (attackTarget1.Invalid() ? 1 : 0) : 1) == 0)
      return attackTarget1;
    BeUnit attackTarget2 = this.beUnit.aiData?.aiConfig?.GetAttackTarget();
    return (attackTarget2 != null ? (attackTarget2.Invalid() ? 1 : 0) : 1) == 0 ? attackTarget2 : Singleton<ThreatManager>.instance.GetHatredUnit((BeUnit) this.beUnit, out float _);
  }

  protected override void FindComponent()
  {
    base.FindComponent();
    this.AI = this.gameObject.GetComponent<RichAI>();
    if ((UnityEngine.Object) this.AI != (UnityEngine.Object) null && this.AI.autoRepath.mode == (AutoRepathPolicy.Mode)1)
    {
      this.AI.autoRepath.mode = (AutoRepathPolicy.Mode) 2;
      this.AI.autoRepath.period = 1f;
    }
    this.rvo = this.gameObject.GetComponent<RVOController>();
    this.seeker = this.gameObject.GetComponent<Seeker>();
    this.behaviorTree = this.gameObject.GetComponent<BehaviorTree>();
    this.cRigidbody = this.gameObject.GetComponent<Rigidbody>();
  }

  protected internal override void OnInit(object userData)
  {
    base.OnInit(userData);
    this.recordSeed = UnityEngine.Random.Range(3f, 5f);
    this.RegisterEvent();
  }

  protected override void OnDestroy()
  {
    this.UnRegisterEvent();
    this.PreloadBehaviourID = 0;
    this.behaviorTree = (BehaviorTree) null;
    base.OnDestroy();
  }

  public override void OnDead()
  {
    base.OnDead();
    this.inAppearState = false;
    Timing.KillCoroutines(this.delayRespawnHandle);
  }

  protected internal override void OnRecycle()
  {
    base.OnRecycle();
    if (HitFlyStrategy.HasActiveContext(this.gameObject))
      HitFlyStrategy.ClearContext(this.gameObject);
    if (!HitFlyAdsorbedStrategy.HasActiveContext(this.gameObject))
      return;
    HitFlyAdsorbedStrategy.ClearContext(this.gameObject);
  }

  protected virtual void RegisterEvent()
  {
    Opsive.Shared.Events.EventHandler.RegisterEvent<int>((object) this.gameObject, "OnTriggerFallRespawn", new Action<int>(this.CheckHeightPerformance));
    Opsive.Shared.Events.EventHandler.RegisterEvent<bool>((object) this.gameObject, "OnRichAIGrounded", new Action<bool>(this.OnGrounded));
  }

  protected virtual void UnRegisterEvent()
  {
    Opsive.Shared.Events.EventHandler.UnregisterEvent<int>((object) this.gameObject, "OnTriggerFallRespawn", new Action<int>(this.CheckHeightPerformance));
    Opsive.Shared.Events.EventHandler.UnregisterEvent<bool>((object) this.gameObject, "OnRichAIGrounded", new Action<bool>(this.OnGrounded));
  }

  public bool Grounded => this.m_Grounded;

  protected virtual void OnGrounded(bool isGrounded)
  {
    if (isGrounded == this.m_Grounded)
      return;
    this.m_Grounded = isGrounded;
    if (HitFlyStrategy.HasActiveContext(this.gameObject))
      HitFlyStrategy.HandleGrounded(this.gameObject, isGrounded);
    if (!HitFlyAdsorbedStrategy.HasActiveContext(this.gameObject))
      return;
    HitFlyAdsorbedStrategy.HandleGrounded(this.gameObject, isGrounded);
  }

  protected internal override void OnShow(object userData)
  {
    base.OnShow(userData);
    if ((bool) (UnityEngine.Object) this.AI)
    {
      this.AI.localTimeScale = this.beUnit.BeUnitTimeScale();
      this.AI.inLinkSpecial = false;
    }
    if ((bool) (UnityEngine.Object) this.DropTriggerEnterHandler)
      this.DropTriggerEnterHandler.OnAttach((BeObject) this);
    this.AStartDisposed = false;
    this.nodeLinkCanTraverse = true;
    if (!(bool) (UnityEngine.Object) this.rvo)
      return;
    ((Behaviour) this.rvo).enabled = true;
  }

  protected override void RefreshBeObject()
  {
    base.RefreshBeObject();
    this.InitLayerByCamp();
  }

  protected virtual void InitLayerByCamp()
  {
    if ((UnityEngine.Object) this.Colliders == (UnityEngine.Object) null)
      return;
    BeUnitCamp beUnitCamp = this.beUnit.BeUnitCamp;
    if (beUnitCamp <= BeUnitCamp.Character5)
    {
      if (beUnitCamp == BeUnitCamp.None || (uint) (beUnitCamp - 10) > 4U)
        return;
      this.Colliders.gameObject.SetLayer(LayerManager.SubCharacter);
    }
    else if ((uint) (beUnitCamp - 20) > 4U)
    {
      if (beUnitCamp == BeUnitCamp.EnemyNeutrality)
        ;
    }
    else
      this.Colliders.gameObject.SetLayer(LayerManager.Enemy);
  }

  public override void OnObjectRecycle()
  {
    base.OnObjectRecycle();
    this.ResetModifer();
  }

  protected internal override void OnUpdate(float elapseSeconds, float realElapseSeconds)
  {
    base.OnUpdate(elapseSeconds, realElapseSeconds);
    if ((double) this.transform.position.y >= -200.0)
      return;
    this.CheckHeightPerformance(2);
  }

  protected override void UpdatePositionBuffer(float timer)
  {
    base.UpdatePositionBuffer(timer);
    this.recordTimer -= timer;
    if ((double) this.recordTimer > 0.0)
      return;
    this.RecordLastGoodPosition();
    this.recordTimer += this.recordSeed;
  }

  protected virtual void CheckHeightPerformance(int type) => this.SnapToLastGoodPosition();

  public void ChangeBehaviorTreeState(bool enable)
  {
    if ((UnityEngine.Object) this.behaviorTree == (UnityEngine.Object) null || enable && this.beUnit.HasState(StateFlag.StopAITree) || this.lastBehaviorTreeEnable == enable && this.behaviorTree.enabled == enable)
      return;
    this.lastBehaviorTreeEnable = enable;
    this.EnableBehavior(enable);
  }

  public override void OnFalter(bool isFalter)
  {
    this.EnableBehavior(!isFalter);
    base.OnFalter(isFalter);
  }

  public void EnableBehavior(bool enable)
  {
    if ((UnityEngine.Object) BehaviorManager.instance == (UnityEngine.Object) null)
      this.behaviorTree.enabled = enable;
    else if (enable)
      BehaviorManager.instance.EnableBehavior((Behavior) this.behaviorTree);
    else
      BehaviorManager.instance.DisableBehavior((Behavior) this.behaviorTree);
  }

  protected virtual void SetAStart()
  {
    if (!(bool) (UnityEngine.Object) this.AI)
      return;
    this.AI.onTraverseOffMeshLink += new Func<RichSpecial, IEnumerator>(this.TraverseOffMeshLink);
    this.AI.onDisableEvent += new Action(this.RichAIDisableEvent);
    this.AI.endReachedDistance = this.endReachedDistance;
  }

  protected virtual void InitFly()
  {
    if ((UnityEngine.Object) this.seeker == (UnityEngine.Object) null)
      return;
    if ((double) this.beUnit.HeightOffset > 0.0)
    {
      this.beUnit.AddFlag(AIFlag.GroundOffset);
      this.AI.gravity = Vector3.zero;
      Transform transform1 = ((Component) this.AI).transform;
      Transform transform2 = ((Component) this.AI).transform;
      Vector3 vector3_1 = new Vector3(((Component) this.AI).transform.position.x, ((Component) this.AI).transform.position.y + this.beUnit.HeightOffset, ((Component) this.AI).transform.position.z);
      Vector3 vector3_2 = vector3_1;
      transform2.position = vector3_2;
      Vector3 vector3_3 = vector3_1;
      transform1.position = vector3_3;
    }
    if (this.beUnit.HasFlag(AIFlag.GroundOffset))
      return;
    bool flag = this.beUnit.HasFlag(AIFlag.CanFly);
    if (Singleton<MapManager>.instance.activeRoom != null)
    {
      NavGraph navGraph = flag ? Singleton<MapManager>.instance.activeRoom.skyNavGraph : Singleton<MapManager>.instance.activeRoom.floorNavGraph;
      if (navGraph != null)
        this.seeker.graphMask = GraphMask.FromGraph(navGraph);
    }
    if ((bool) (UnityEngine.Object) this.AI)
    {
      this.AI.gravity = flag ? Vector3.zero : Physics.gravity;
      this.AI.lockMeshY = flag;
    }
    if (!flag)
      return;
    this.transform.position = this.transform.position.AstarPosFixed(true);
  }

  private IEnumerator TraverseOffMeshLink(RichSpecial link)
  {
    BeAIObject beAiObject = this;
    if (link.nodeLink.link != null)
    {
      beAiObject.ReadyStartJump();
      Transform selfTransform = beAiObject.transform;
      float timeScale = beAiObject.beUnit.BeUnitTimeScale();
      float startTime = Time.time;
      (Vector3 vector3_1, Vector3 vector3_2) = link.ClampLinkNodeToNavGraph();
      double num1 = (double) TPS.Utility.MathUtility.LeftRightDir(selfTransform.forward, (vector3_2 - selfTransform.position).normalized, Vector3.up);
      Quaternion targetRot = selfTransform.LookAt2D(vector3_2.ToVector2());
      float perSpeed = Quaternion.Angle(targetRot, selfTransform.rotation) / beAiObject.linkRotSpeed;
      beAiObject.ShowJumpEffect();
      beAiObject.Animator.SetJump(true);
      yield return (object) new WaitForSeconds(BeAIObject.MoveWaitTime);
      float num2 = UnityEngine.Random.Range(0.7f, 1.3f);
      float mult2 = UnityEngine.Random.Range(0.7f, 1.3f);
      Vector3 velocity = Parabola.JobSafe_ParabolaVelocityCalc2(beAiObject.transform.position, vector3_2, beAiObject.parabolaHeight * num2, beAiObject.gravity * mult2);
      bool toHigher = (double) vector3_1.y < (double) vector3_2.y;
      float lastY = vector3_1.y;
      while (!beAiObject.JumpIsArrived(vector3_2))
      {
        beAiObject.JumpRot(startTime, perSpeed, targetRot);
        velocity += Vector3.up * beAiObject.gravity * mult2 * Time.deltaTime * timeScale;
        Vector3 vector3_3 = velocity * Time.deltaTime * timeScale;
        Vector3 vector3_4 = selfTransform.position with
        {
          y = lastY
        } + vector3_3;
        selfTransform.position = vector3_4;
        float offsetY = vector3_4.y - lastY;
        if ((double) velocity.y <= 0.0)
        {
          beAiObject.Animator.SetJump(false);
          beAiObject.Animator.SetFall(true);
        }
        if (!beAiObject.JumpIsSkipCurve(offsetY, vector3_1.y, vector3_2.y, toHigher))
        {
          lastY = vector3_4.y;
          yield return (object) new WaitForEndOfFrame();
        }
        else
          break;
      }
      yield return (object) null;
      yield return (object) beAiObject.StartCoroutine(beAiObject.EndLinkJump(vector3_2));
      selfTransform = (Transform) null;
      vector3_1 = new Vector3();
      vector3_2 = new Vector3();
      targetRot = new Quaternion();
      velocity = new Vector3();
    }
    yield return (object) null;
  }

  private void JumpRot(float startTime, float perSpeed, Quaternion targetRot)
  {
    float t = (Time.time - startTime) / perSpeed;
    if ((double) t > 1.0)
      return;
    this.transform.rotation = Quaternion.Lerp(this.transform.rotation, targetRot, t);
  }

  private void RichAIDisableEvent()
  {
    if (!this.AI.traversingOffMeshLink)
      return;
    this.AIDisableEventDel(this.CachedTransform.position.AstarPosFixed(false));
  }

  protected bool JumpIsArrived(Vector3 targetPos)
  {
    return (double) Vector3.Distance(this.transform.position, targetPos) <= (double) this.endReachedDistance;
  }

  protected bool JumpIsSkipCurve(float offsetY, float firstY, float secondY, bool higher)
  {
    Vector3 position = this.transform.position;
    if ((double) position.y < (double) firstY && (double) position.y < (double) secondY)
      return true;
    if (higher)
    {
      if ((double) position.y <= (double) firstY || (double) position.y >= (double) secondY || (double) offsetY >= 0.0)
        goto label_6;
    }
    else if ((double) this.transform.position.y >= (double) secondY)
      goto label_6;
    return true;
label_6:
    return false;
  }

  public override float GetBeObjectDisOffset() => 0.0f;

  public virtual float GetAIRadius()
  {
    if (!((UnityEngine.Object) this.AI == (UnityEngine.Object) null))
      return this.AI.radius;
    return (UnityEngine.Object) this.rvo == (UnityEngine.Object) null ? 0.0f : this.rvo.radius;
  }

  public override float GetFlyDisOffset()
  {
    return this.beUnit.HasFlag(AIFlag.GroundOffset) ? this.beUnit.HeightOffset : 0.0f;
  }

  protected virtual void ReadyStartJump()
  {
    this.beUnit.AddState(StateFlag.InAir);
    this.Animator.SetInCombat(false);
  }

  private void AIDisableEventDel(Vector3 finalPos)
  {
    this.Animator.SetFall(false);
    this.Animator.SetJump(false);
    this.Animator.SetFallLand(true);
    this.Animator.SetInCombat(true);
    this.beUnit.RemoveState(StateFlag.InAir);
    this.ShowLandEffect();
    this.transform.position = finalPos;
  }

  protected virtual IEnumerator EndLinkJump(Vector3 finalPos)
  {
    // ISSUE: reference to a compiler-generated field
    int num = this.\u003C\u003E1__state;
    BeAIObject beAiObject = this;
    if (num != 0)
    {
      if (num != 1)
        return false;
      // ISSUE: reference to a compiler-generated field
      this.\u003C\u003E1__state = -1;
      beAiObject.beUnit.RemoveState(StateFlag.InAir);
      beAiObject.Animator.SetFallLand(false);
      beAiObject.Animator.SetInCombat(true);
      beAiObject.AI.endReachedDistance = beAiObject.AI.linkBeforeDistance;
      beAiObject.AI.inLinkSpecial = false;
      return false;
    }
    // ISSUE: reference to a compiler-generated field
    this.\u003C\u003E1__state = -1;
    beAiObject.Animator.SetFall(false);
    beAiObject.Animator.SetJump(false);
    beAiObject.Animator.SetFallLand(true);
    beAiObject.ShowLandEffect();
    beAiObject.transform.position = finalPos;
    // ISSUE: reference to a compiler-generated field
    this.\u003C\u003E2__current = (object) new WaitForSeconds(BeAIObject.LandWaitTime);
    // ISSUE: reference to a compiler-generated field
    this.\u003C\u003E1__state = 1;
    return true;
  }

  public override void SetPDAPose(bool inPose, int poseType)
  {
    this.Animator.SetPose1(true, poseType);
  }

  protected virtual void ShowJumpEffect()
  {
  }

  protected virtual void ShowLandEffect()
  {
  }

  public override void ForceClearAIMeshPath()
  {
    if (!(bool) (UnityEngine.Object) this.AI)
      return;
    this.AI.ForceClearPath();
  }

  public override void AfterBorn() => this.ChangeAStartState(true);

  public void ChangeAStartState(bool enable)
  {
    if ((bool) (UnityEngine.Object) this.AI)
    {
      this.ForceClearAIMeshPath();
      ((Behaviour) this.AI).enabled = enable;
    }
    if (!(bool) (UnityEngine.Object) this.seeker)
      return;
    ((Behaviour) this.seeker).enabled = enable;
  }

  public override void StateStun(bool stun)
  {
    base.StateStun(stun);
    if (stun)
    {
      this.beUnit.AddState(StateFlag.StopAITree);
      this.beUnit.AddState(StateFlag.InterruptSkills);
      this.ChangeBehaviorTreeState(false);
      this.ChangeAStartState(true);
      if ((bool) (UnityEngine.Object) this.AI)
      {
        this.AI.gravity = Physics.gravity;
        this.AI.lockMeshY = false;
        this.AI.rootMotionMove = false;
        this.AI.ForceClearPath();
        this.AI.ResumeMove();
        this.AI.StopRotation();
        this.AI.ResetAcc();
      }
      if (!(bool) (UnityEngine.Object) this.rvo)
        return;
      ((Behaviour) this.rvo).enabled = false;
    }
    else
    {
      this.beUnit.RemoveState(StateFlag.StopAITree);
      this.beUnit.RemoveState(StateFlag.InterruptSkills);
      if ((bool) (UnityEngine.Object) this.AI)
        this.AI.ResumeRotation();
      if ((bool) (UnityEngine.Object) this.rvo)
        ((Behaviour) this.rvo).enabled = true;
      this.ChangeAIState(true);
    }
  }

  public void ChangeAIState(bool enable)
  {
    this.ChangeAStartState(enable);
    this.ChangeBehaviorTreeState(enable);
  }

  public void ChangeRvoState(bool enable)
  {
    if (!(bool) (UnityEngine.Object) this.rvo)
      return;
    ((Behaviour) this.rvo).enabled = enable;
  }

  protected void ResetModifer()
  {
    if (this.AStartDisposed)
      return;
    this.AStartDisposed = true;
    if ((bool) (UnityEngine.Object) this.AI)
    {
      this.AI.onTraverseOffMeshLink -= new Func<RichSpecial, IEnumerator>(this.TraverseOffMeshLink);
      this.AI.onDisableEvent -= new Action(this.RichAIDisableEvent);
    }
    if (!(bool) (UnityEngine.Object) this.seeker)
      return;
    this.seeker.CancelCurrentPathRequest(true);
    this.seeker.DeregisterModifier((IPathModifier) this);
    this.seeker.RmvLinkJumpProvider();
  }

  public virtual void Apply(Path path)
  {
  }

  public virtual void PreProcess(Path path) => this.nodeLinkCanTraverse = true;

  public void LinkNodeTraverse(bool canTraverse, Vector3 linkStartPos, Vector3 linkEndPos)
  {
    this.nodeLinkCanTraverse = canTraverse;
  }

  public int CapsuleCastNonAllocByTest(
    Vector3 direction,
    RaycastHit[] results,
    float maxDistance,
    int layers,
    QueryTriggerInteraction triggerInteraction = QueryTriggerInteraction.Ignore)
  {
    Vector3 position1 = this.transform.position;
    Vector3 position2 = position1.WithY(position1.y + this.AI.height * 0.5f);
    Quaternion rotation = this.transform.rotation;
    float height = this.AI.height * 0.5f;
    Vector3 lossyScale = this.transform.lossyScale;
    float radius = (float) ((double) this.AI.radius * (double) Mathf.Max(lossyScale.x, lossyScale.z) * 0.800000011920929);
    float num = 0.0f;
    if ((UnityEngine.Object) this.rvo != (UnityEngine.Object) null)
      num = this.rvo.center;
    Vector3 firstEndCap;
    Vector3 secondEndCap;
    Opsive.UltimateCharacterController.Utility.MathUtility.Cylinder2CapsuleColliderEndCaps(lossyScale, new Vector3(0.0f, num + 0.01f, 0.0f), height, radius, position2, rotation, out firstEndCap, out secondEndCap);
    return Physics.CapsuleCastNonAlloc(firstEndCap, secondEndCap, radius, direction, results, maxDistance, layers, triggerInteraction);
  }

  public int CapsuleCastNonAlloc(
    Vector3 direction,
    RaycastHit[] results,
    float maxDistance,
    int layers,
    QueryTriggerInteraction triggerInteraction = QueryTriggerInteraction.Ignore)
  {
    Vector3 position = this.transform.position;
    Quaternion rotation = this.transform.rotation;
    if ((UnityEngine.Object) this.AI == (UnityEngine.Object) null)
    {
      LogManager.LogError("@策划 缺少richai配置！" + this.name);
      return 0;
    }
    float height = this.AI.height * 0.8f;
    Vector3 lossyScale = this.transform.lossyScale;
    float radius = (float) ((double) this.AI.radius * (double) Mathf.Max(lossyScale.x, lossyScale.z) * 0.800000011920929);
    float num = 0.0f;
    if ((UnityEngine.Object) this.rvo != (UnityEngine.Object) null)
      num = this.rvo.center;
    Vector3 firstEndCap;
    Vector3 secondEndCap;
    Opsive.UltimateCharacterController.Utility.MathUtility.Cylinder2CapsuleColliderEndCaps(lossyScale, new Vector3(0.0f, num + 0.01f, 0.0f), height, radius, position, rotation, out firstEndCap, out secondEndCap);
    return Physics.CapsuleCastNonAlloc(firstEndCap, secondEndCap, radius, direction, results, maxDistance, layers, triggerInteraction);
  }

  private void RecordLastGoodPosition()
  {
    if ((UnityEngine.Object) AstarPath.active != (UnityEngine.Object) null)
    {
      NNInfo nearest = AstarPath.active.GetNearest(this.transform.position);
      GraphNode node = nearest.node;
      if ((node != null ? (node.Walkable ? 1 : 0) : 0) == 0)
        return;
      this.lastGoodPosition = nearest.position + new Vector3(0.0f, 2f, 0.0f);
    }
    else
      this.lastGoodPosition = this.transform.position + new Vector3(0.0f, 2f, 0.0f);
  }

  protected void SnapToLastGoodPosition()
  {
    if (this.isRespawning)
      return;
    this.isRespawning = true;
    Timing.KillCoroutines(this.delayRespawnHandle);
    this.delayRespawnHandle = Timing.CallDelayed(0.35f, (Action) (() =>
    {
      if ((bool) (UnityEngine.Object) this.AI)
        ((AIBase) this.AI).Teleport(this.lastGoodPosition, true);
      this.isRespawning = false;
    }));
  }

  public override void UpdateMoveSpd(float finalValue)
  {
    base.UpdateMoveSpd(finalValue);
    if (!((UnityEngine.Object) this.AI != (UnityEngine.Object) null))
      return;
    this.AI.maxSpeed = finalValue;
  }

  public void OnFallDmg(float startHeight)
  {
    if (this.beUnit.HasState(StateFlag.InPreparation))
      return;
    FormulaCalculate.EnemyFallDmg.FallDistance = (double) startHeight - (double) this.gameObject.transform.position.y;
    FormulaCalculate.EnemyFallDmg.EnemyMaxHp = (double) this.beUnit.GetAttrValue(AttributeType.MaxHp, AttributeStateType.Final, false);
    int num = (int) Math.Floor(FormulaCalculate.EnemyFallDmg.GetValue());
    if (num <= 0 || double.IsNaN((double) num))
      return;
    ElementInfo oneElementInfo = ElementInfo.CreateOneElementInfo(ElementFlag.ELMT0, (float) num);
    CriticalInfo criticalInfo = new CriticalInfo();
    BeUnitSnapShot beUnitSnapShot = BeUnitSnapShot.SnapShotAndUse((BeUnit) this.beUnit);
    DamageProcessInfo damageProcessInfo = ReferencePool.Acquire<DamageProcessInfo>();
    damageProcessInfo.Use();
    damageProcessInfo.receiverSnapShot = beUnitSnapShot;
    damageProcessInfo.hurtBox = this.HurtBox;
    damageProcessInfo.elementInfo = oneElementInfo;
    damageProcessInfo.criticalInfo = criticalInfo;
    damageProcessInfo.AddFlag(DamageFlag.NoSource);
    this.HurtBox.hitPoint = this.GetPointPos(TPSData.PointType.chest);
    damageProcessInfo.AddHurtBox(this.HurtBox);
    Singleton<DamageInfoManager>.instance.Add(damageProcessInfo);
    damageProcessInfo.Recycle();
  }

  public override void UpdateTimeScale(float timeScale)
  {
    if ((UnityEngine.Object) this.AI != (UnityEngine.Object) null)
      this.AI.localTimeScale = timeScale;
    if (!((UnityEngine.Object) this.AnimatorMonitor != (UnityEngine.Object) null))
      return;
    this.AnimatorMonitor.TimeScale = timeScale;
  }

  public void OnHitFly(float damage)
  {
    if (this.beUnit.HasState(StateFlag.InPreparation) || (double) damage <= 0.0 || double.IsNaN((double) damage))
      return;
    ElementInfo oneElementInfo = ElementInfo.CreateOneElementInfo(ElementFlag.ELMT0, damage);
    CriticalInfo criticalInfo = new CriticalInfo();
    BeUnitSnapShot beUnitSnapShot = BeUnitSnapShot.SnapShotAndUse((BeUnit) this.beUnit);
    DamageProcessInfo damageProcessInfo = ReferencePool.Acquire<DamageProcessInfo>();
    damageProcessInfo.Use();
    damageProcessInfo.receiverSnapShot = beUnitSnapShot;
    damageProcessInfo.hurtBox = this.HurtBox;
    damageProcessInfo.elementInfo = oneElementInfo;
    damageProcessInfo.criticalInfo = criticalInfo;
    damageProcessInfo.AddFlag(DamageFlag.NoSource);
    damageProcessInfo.AddHurtBox(this.HurtBox);
    Singleton<DamageInfoManager>.instance.Add(damageProcessInfo);
    damageProcessInfo.Recycle();
  }
}
