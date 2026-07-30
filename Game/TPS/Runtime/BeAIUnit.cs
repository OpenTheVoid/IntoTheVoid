// Decompiled with JetBrains decompiler
// Type: TPS.RunTime.BeAIUnit
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using DG.Tweening;
using DG.Tweening.Core;
using DG.Tweening.Plugins.Options;
using DrawSystem;
using MEC;
using Opsive.Shared.Events;
using Opsive.UltimateCharacterController.Utility;
using Pathfinding;
using RootMotion;
using Sirenix.Utilities;
using System;
using System.Collections.Generic;
using TPS.Lua;
using TPS.RunTime.Skill;
using TPSData;
using UnityEngine;

#nullable disable
namespace TPS.RunTime;

public class BeAIUnit : BeUnit
{
  private AIFlag _aiFlag;
  private bool _canMove;
  private Vector3 _gravity = new Vector3(float.NaN, float.NaN, float.NaN);
  protected RaycastHit _hitInfo;
  private Vector3 _position;
  private Quaternion _rotation;
  private bool inRootMotion;
  public Queue<BeObject> SeekTargetQueue;
  private List<DamagePerformanceManager.MaterialBatchData> _cachedMaterialBatch;
  private float _materialRestoreTimer = -1f;
  private float _restoreDuration;
  private bool _isHitAnimationPlaying;
  private float _lastHitTime;
  private const float HitDuration = 0.1f;
  private const float HitStrength = 1f;
  private const float RestoreDuration = 0.1f;

  public BeAIObject beObject
  {
    get => (BeAIObject) base.beObject;
    set => base.beObject = (BeObject) value;
  }

  public virtual bool isFly { get; set; }

  public GameEventEnemyAITree aiData { get; protected set; }

  public virtual float SpawnerTime { get; set; } = 2f;

  public virtual float HeightOffset { get; }

  public override void OnCreate()
  {
    base.OnCreate();
    this.DispatchInitialLuaEvent();
    this.AddGameEventIfNeed();
  }

  public void ResetGravity()
  {
    if (!this.inRootMotion || !((UnityEngine.Object) this.beObject.AI != (UnityEngine.Object) null))
      return;
    this.beObject.AI.gravity = this._gravity;
  }

  protected virtual void DispatchInitialLuaEvent()
  {
    this.DispatchInitialLuaEvent(LuaCSharpBridgeUtil.ResetBattleUtilData((BeUnit) this));
  }

  protected virtual void AddGameEventIfNeed()
  {
  }

  public override void OnInit()
  {
    this.InitFly();
    this.SeekTargetQueue = new Queue<BeObject>();
    base.OnInit();
  }

  protected override void RegisterEvent()
  {
    base.RegisterEvent();
    Opsive.Shared.Events.EventHandler.RegisterEvent<BeObject>((object) this, "ChangeUnitSeekTarget", new Action<BeObject>(this.EnQueueBeAiUnit));
  }

  protected override void UnRegisterEvent()
  {
    base.UnRegisterEvent();
    Opsive.Shared.Events.EventHandler.UnregisterEvent<BeObject>((object) this, "ChangeUnitSeekTarget", new Action<BeObject>(this.EnQueueBeAiUnit));
  }

  protected virtual void InitFly()
  {
    if (!this.isFly)
      return;
    this.AddFlag(AIFlag.CanFly);
  }

  public void AddFlag(AIFlag flag) => this._aiFlag |= flag;

  public void RemoveFlag(AIFlag flag) => this._aiFlag &= ~flag;

  public virtual int[] GetSKills() => (int[]) null;

  public bool HasFlag(AIFlag flag) => (this._aiFlag & flag) != 0;

  public override void BeginRootMotion(SkillRootMotion rootMotion)
  {
    if (this.inRootMotion)
      return;
    if ((UnityEngine.Object) this.beObject.AI != (UnityEngine.Object) null)
    {
      this._canMove = this.beObject.AI.canMove;
      this._gravity = this.beObject.AI.gravity;
      this.beObject.AI.rootMotionMove = true;
      this.beObject.AI.StopMove();
      this.beObject.AI.StopRotation();
      this.beObject.AI.gravity = Vector3.zero;
      this.beObject.AI.ForceClearPath();
      this.beObject.AI.ResetAcc();
    }
    Singleton<BuffManager>.GetInstance().AddBuff((IBuffTarget) this, 13140214);
    this.inRootMotion = true;
    base.BeginRootMotion(rootMotion);
  }

  public override void ResetRootMotion(SkillRootMotion rootMotion)
  {
    if (!this.inRootMotion)
      return;
    if ((UnityEngine.Object) this.beObject != (UnityEngine.Object) null && (UnityEngine.Object) this.beObject.AI != (UnityEngine.Object) null)
    {
      this.beObject.AI.gravity = this._gravity;
      this.beObject.AI.ResumeMove();
      this.beObject.AI.ResumeRotation();
      this.beObject.AI.ResetAcc();
      this.beObject.AI.rootMotionMove = false;
    }
    this.inRootMotion = false;
    Singleton<BuffManager>.GetInstance().RemoveBuff((IBuffTarget) this, 13140214);
    base.ResetRootMotion(rootMotion);
  }

  public override void EndRootMotion(SkillRootMotion rootMotion)
  {
    if (!this.inRootMotion)
      return;
    if ((UnityEngine.Object) this.beObject.AI != (UnityEngine.Object) null)
    {
      this.beObject.AI.rootMotionMove = false;
      this.beObject.AI.ResumeMove();
      this.beObject.AI.ResumeRotation();
      this.beObject.AI.ForceClearPath();
      this.beObject.AI.gravity = this._gravity;
    }
    Singleton<BuffManager>.GetInstance().RemoveBuff((IBuffTarget) this, 13140214);
    this.inRootMotion = false;
    base.EndRootMotion(rootMotion);
  }

  public override void Move(ref SkillRootMotion rootMotion)
  {
    Vector3 vector3_1 = rootMotion.GetDelPos();
    rootMotion.GetRotWorld();
    BeAIObject beObject = this.beObject;
    Vector3 position = beObject.transform.position;
    if (vector3_1 == position || vector3_1.IsNaN())
      return;
    if (GlobalConfig.instance.drawGizmos)
      DrawInGame.DrawSphereAndHideDelayed(5f, vector3_1, Quaternion.identity, Vector3.one, 0.1f, DrawType.Outline, Color.cyan, "[ROOTMOTION]");
    Vector3 deltaPosition = vector3_1 - position;
    this._hitInfo = new RaycastHit();
    if (this.CheckStopLayer(deltaPosition, rootMotion.GetMoveStopLayerMask(), ref this._hitInfo))
    {
      RichAI ai = beObject.AI;
      ai.ResetAcc();
      Quaternion rotation = beObject.transform.rotation;
      Vector3 vector3_2 = BeAIUnit.FixPosByAstarPath(vector3_1);
      ai.FinalizeMovement(vector3_2, rotation);
    }
    else
    {
      if (rootMotion.UseAstarPath)
        vector3_1 = BeAIUnit.FixPosByAstarPath(vector3_1);
      this._position = vector3_1;
      RichAI ai = beObject.AI;
      ai.ResetAcc();
      ai.Move(vector3_1 - position);
    }
  }

  public override bool CheckCollision(SkillRootMotion rootMotion)
  {
    int startFrame;
    int duration;
    rootMotion.GetFrame(out startFrame, out duration);
    Vector3 vector3 = this.beObject.transform.position;
    for (int index = startFrame; index < startFrame + duration; ++index)
    {
      Vector3 delPosByFrame = rootMotion.GetDelPosByFrame(index, (float) index);
      if (!delPosByFrame.IsNaN())
      {
        Vector3 direction = delPosByFrame - vector3;
        if (GlobalConfig.instance.drawGizmos)
          DrawInGame.DrawLineAndHideDelayed(5f, vector3, delPosByFrame, Color.red);
        this._hitInfo = new RaycastHit();
        int num = this.TestSingleCast(vector3, direction, this.beObject.transform.rotation, (int) rootMotion.GetLayMask(), out this._hitInfo) ? 1 : 0;
        vector3 = delPosByFrame;
        if (num != 0)
          return true;
      }
    }
    return false;
  }

  private bool TestSingleCast(
    Vector3 position,
    Vector3 direction,
    Quaternion rotation,
    int layers,
    out RaycastHit result,
    QueryTriggerInteraction triggerInteraction = QueryTriggerInteraction.Ignore)
  {
    return UnityEngine.Physics.BoxCast(MathUtility.TransformPoint(position, rotation, new Vector3(0.0f, 1f, 0.0f)), new Vector3(0.5f, 0.5f, 0.5f), direction.normalized, out result, rotation, direction.magnitude + 0.01f, layers, triggerInteraction);
  }

  protected static Vector3 FixPosByAstarPath(Vector3 nextPos)
  {
    if ((UnityEngine.Object) AstarPath.active != (UnityEngine.Object) null)
    {
      NNInfo nearest = AstarPath.active.GetNearest(nextPos);
      if (nearest.node != null && nearest.node.Walkable)
        nextPos = new Vector3(nearest.position.x, nextPos.y, nearest.position.z);
    }
    return nextPos;
  }

  protected bool CheckStopLayer(
    Vector3 deltaPosition,
    LayerMask moveStopLayer,
    ref RaycastHit hitInfo)
  {
    return this.beObject.SingleCast(deltaPosition, Vector3.zero, (int) moveStopLayer, ref this._hitInfo);
  }

  public virtual bool ChangeFlyState(
    bool isFly,
    float changeTime,
    bool checkRaycast,
    LayerMask layerMask,
    Action endFun = null)
  {
    if (this.Invalid())
      return false;
    bool flag = this.HasFlag(AIFlag.CanFly);
    if (isFly == flag)
      return false;
    Vector3 position = this.beObject.transform.position;
    Vector3 endValue = position.AstarPosFixed(isFly);
    Vector3 vector3 = endValue - position;
    Rigidbody rigidbody;
    this.beObject.TryGetComponent<Rigidbody>(out rigidbody);
    if (checkRaycast && (bool) (UnityEngine.Object) rigidbody)
    {
      RaycastHit[] raycastHitArray = rigidbody.SweepTestAll(vector3.normalized, vector3.magnitude);
      if (!LinqExtensions.IsNullOrEmpty<RaycastHit>((IList<RaycastHit>) raycastHitArray))
      {
        foreach (RaycastHit raycastHit in raycastHitArray)
        {
          if ((UnityEngine.Object) raycastHit.collider != (UnityEngine.Object) null && LayerMaskExtensions.Contains(layerMask, raycastHit.collider.gameObject.layer))
            return false;
        }
      }
    }
    this.beObject.ChangeAStartState(false);
    TweenSettingsExtensions.SetAutoKill<TweenerCore<Vector3, Vector3, VectorOptions>>(TweenSettingsExtensions.OnComplete<TweenerCore<Vector3, Vector3, VectorOptions>>(TweenSettingsExtensions.SetEase<TweenerCore<Vector3, Vector3, VectorOptions>>(ShortcutExtensions.DOMove(this.beObject.transform, endValue, changeTime), Ease.InCubic), (TweenCallback) (() =>
    {
      this.beObject.ChangeAStartState(true);
      if (isFly)
      {
        this.AddFlag(AIFlag.CanFly);
        if ((bool) (UnityEngine.Object) rigidbody)
          rigidbody.useGravity = false;
        if ((bool) (UnityEngine.Object) this.beObject.AI)
          this.beObject.AI.gravity = Vector3.zero;
      }
      else
      {
        this.RemoveFlag(AIFlag.CanFly);
        if ((bool) (UnityEngine.Object) rigidbody)
          rigidbody.useGravity = true;
        if ((bool) (UnityEngine.Object) this.beObject.AI)
          this.beObject.AI.gravity = UnityEngine.Physics.gravity;
      }
      Action action = endFun;
      if (action == null)
        return;
      action();
    })), true);
    return true;
  }

  protected override void OnGameGlobalTimeScale()
  {
    if (!(bool) (UnityEngine.Object) this.beObject || !(bool) (UnityEngine.Object) this.beObject.AI)
      return;
    this.beObject.AI.localTimeScale = this.BeUnitTimeScale();
  }

  public virtual int GetBehaviourID() => 0;

  public virtual int GetBehaviourConfigID() => 0;

  protected void AddGameEventMoveOrTeleport()
  {
  }

  protected void OnDeadFallAnimation(float fallTime)
  {
    Timing.CallDelayed(fallTime, (Action) (() =>
    {
      if ((UnityEngine.Object) this.beObject == (UnityEngine.Object) null || (UnityEngine.Object) this.beObject.transform == (UnityEngine.Object) null)
        return;
      // ISSUE: method pointer
      // ISSUE: method pointer
      //DOTween.To(new DOGetter<Vector3>(this.\u003COnDeadFallAnimation\u003Eg__Getter\u007C50_1), new DOSetter<Vector3>(this.\u003COnDeadFallAnimation\u003Eg__Setter\u007C50_2), new Vector3(0.0f, -5f, 0.0f), 2f);

      DOTween.To(
        new DOGetter<Vector3>(() =>
        {
          return ((UnityEngine.Object) this.beObject == (UnityEngine.Object) null) || ((UnityEngine.Object) this.beObject.transform == (UnityEngine.Object) null) ? Vector3.zero : this.beObject.transform.localPosition;
        }),
        new DOSetter<Vector3>((Vector3 val) =>
        {
          if (((UnityEngine.Object) this.beObject == (UnityEngine.Object) null) || ((UnityEngine.Object) this.beObject.transform == (UnityEngine.Object) null))
          return;
          this.beObject.transform.localPosition = val;
        }),
        new Vector3(0.0f, -5f, 0.0f), 2f);
    }));
  }

  private void EnQueueBeAiUnit(BeObject target) => this.SeekTargetQueue.Enqueue(target);

  public BeObject DequeueBeAiUnit()
  {
    return this.SeekTargetQueue.Count == 0 ? (BeObject) null : this.SeekTargetQueue.Dequeue();
  }

  protected override void TakeDamageAfterEvent(DamageProcessInfo damageProcessInfo)
  {
    base.TakeDamageAfterEvent(damageProcessInfo);
  }

  protected virtual void TakeDamagePerformanceNextFrame(DamageProcessInfo damageProcessInfo)
  {
    float time = Time.time;
    if (this._isHitAnimationPlaying || (double) time - (double) this._lastHitTime < 0.10000000149011612)
      return;
    this._lastHitTime = time;
    this._isHitAnimationPlaying = true;
    if (damageProcessInfo.HurtBoxes == null || ((IReadOnlyCollection<HurtBox>) damageProcessInfo.HurtBoxes).Count == 0)
    {
      this._isHitAnimationPlaying = false;
    }
    else
    {
      Dictionary<string, int> dict = IDictionaryPool<string, int>.Get();
      try
      {
        foreach (HurtBox hurtBox in (IEnumerable<HurtBox>) damageProcessInfo.HurtBoxes)
        {
          if (hurtBox.GlossPrefabName != null && hurtBox.CanShowGloss())
          {
            int colorTweenIndex = hurtBox.GetColorTweenIndex(damageProcessInfo);
            foreach (string str in hurtBox.GlossPrefabName)
              dict.TryAdd(str, colorTweenIndex);
          }
        }
        if (dict.Count > 0)
        {
          string[] strArray = IArrayPool<string>.Get(dict.Count);
          int[] numArray = IArrayPool<int>.Get(dict.Count);
          try
          {
            int index = 0;
            foreach (KeyValuePair<string, int> keyValuePair in dict)
            {
              strArray[index] = keyValuePair.Key;
              numArray[index] = keyValuePair.Value;
              ++index;
            }
            this.ExecuteHitAnimation(strArray, numArray);
          }
          finally
          {
            IArrayPool<string>.Release(strArray);
            IArrayPool<int>.Release(numArray);
            this._isHitAnimationPlaying = false;
          }
        }
        else
          this._isHitAnimationPlaying = false;
      }
      catch (Exception ex)
      {
        LogManager.LogError($"[EnemyUnit] Unified ShowGloss failed for InteractiveUnit '{this.beObject?.name}': {ex.Message}\nStackTrace: {ex.StackTrace}");
      }
      finally
      {
        IDictionaryPool<string, int>.Release(dict);
      }
    }
  }

  private void ExecuteHitAnimation(string[] boneNamesArray, int[] colorIndexArray)
  {
    if (this.beObject?.skinRenderGroup == null)
      return;
    DamagePerformanceManager.ExecuteHurtBoxHitAnimationWithUnitManagement(this.beObject.skinRenderGroup, boneNamesArray, colorIndexArray);
  }

  public override void OnDestroy()
  {
    base.OnDestroy();
    this.ClearHitMat();
  }

  private void ClearHitMat()
  {
    this._cachedMaterialBatch?.Clear();
    this._cachedMaterialBatch = (List<DamagePerformanceManager.MaterialBatchData>) null;
    this._isHitAnimationPlaying = false;
    this._materialRestoreTimer = -1f;
  }

  protected void UpdateMaterialRestore(float deltaTime)
  {
    if ((double) this._materialRestoreTimer < 0.0)
      return;
    this._materialRestoreTimer -= deltaTime;
    if ((double) this._materialRestoreTimer > 0.0)
      return;
    DamagePerformanceManager.CreateRestoreAnimationsImmediate(this._cachedMaterialBatch, 0.1f);
    this._isHitAnimationPlaying = false;
    this._materialRestoreTimer = -1f;
  }

  public float CalculateMoveSpd()
  {
    return this.GetAttrValue(AttributeType.MoveSpd, AttributeStateType.Final, false);
  }
}
