// Decompiled with JetBrains decompiler
// Type: PositionOffsetComponent
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using GameFramework;
using TPS.RunTime;
using UnityEngine;

#nullable disable
public class PositionOffsetComponent : SkillComponentBase
{
  public SharedPVector3 CustomWorldPos;
  public SharedPVector3 PositionOffset;
  public SharedPInt LifeTime;
  public MyLayerMask StopLayers;
  public MyLayerMask StuckButNotStopLayers;
  public QueryTriggerInteraction QueryTriggerInteraction = QueryTriggerInteraction.Ignore;
  public SharedPBool m_NotStickOnGround;
  public SharedPBool IgnoreCharging;
  public SharedPFloat Force;
  public SharedPBeUnit LookTarget;
  public SharedPBool SetRotation;
  public SharedPFloat EndReachedDistance;
  public SharedPBool IgnoreLocalMove;
  public SharedPBool PlayStopAnim;

  public override void EditorInit()
  {
    this.CustomWorldPos = SharedPVector3.Acquire();
    this.PositionOffset = SharedPVector3.Acquire();
    this.LifeTime = SharedPInt.Acquire();
    this.m_NotStickOnGround = SharedPBool.Acquire();
    this.IgnoreCharging = SharedPBool.Acquire();
    this.Force = SharedPFloat.Acquire();
    this.SetRotation = SharedPBool.Acquire();
    this.EndReachedDistance = SharedPFloat.Acquire();
    this.IgnoreLocalMove = SharedPBool.Acquire();
    this.PlayStopAnim = SharedPBool.Acquire();
  }

  public override void OnAwake(int uid)
  {
    this.CustomWorldPos?.SafeSetReferenceID(uid);
    this.PositionOffset?.SafeSetReferenceID(uid);
    this.LifeTime?.SafeSetReferenceID(uid);
    this.m_NotStickOnGround?.SafeSetReferenceID(uid);
    this.IgnoreCharging?.SafeSetReferenceID(uid);
    this.Force?.SafeSetReferenceID(uid);
    this.SetRotation?.SafeSetReferenceID(uid);
    this.EndReachedDistance?.SafeSetReferenceID(uid);
    this.IgnoreLocalMove?.SafeSetReferenceID(uid);
    this.PlayStopAnim?.SafeSetReferenceID(uid);
    this.LookTarget?.SafeSetReferenceID(uid);
  }

  public override IComponent Copy()
  {
    PositionOffsetComponent positionOffsetComponent = ReferencePool.Acquire<PositionOffsetComponent>();
    positionOffsetComponent.CustomWorldPos = this.CustomWorldPos?.Copy();
    positionOffsetComponent.PositionOffset = this.PositionOffset?.Copy();
    positionOffsetComponent.LifeTime = this.LifeTime?.Copy();
    positionOffsetComponent.StopLayers = this.StopLayers;
    positionOffsetComponent.StuckButNotStopLayers = this.StuckButNotStopLayers;
    positionOffsetComponent.m_NotStickOnGround = this.m_NotStickOnGround?.Copy();
    positionOffsetComponent.IgnoreCharging = this.IgnoreCharging?.Copy();
    positionOffsetComponent.Force = this.Force?.Copy();
    positionOffsetComponent.SetRotation = this.SetRotation?.Copy();
    positionOffsetComponent.QueryTriggerInteraction = this.QueryTriggerInteraction;
    positionOffsetComponent.EndReachedDistance = this.EndReachedDistance?.Copy();
    positionOffsetComponent.IgnoreLocalMove = this.IgnoreLocalMove?.Copy();
    positionOffsetComponent.PlayStopAnim = this.PlayStopAnim?.Copy();
    positionOffsetComponent.LookTarget = this.LookTarget?.Copy();
    return (IComponent) positionOffsetComponent;
  }

  public override void Clear()
  {
    SharedPVector3 customWorldPos = this.CustomWorldPos;
    if (customWorldPos != null)
      ((IReference) customWorldPos).Release();
    SharedPVector3 positionOffset = this.PositionOffset;
    if (positionOffset != null)
      ((IReference) positionOffset).Release();
    SharedPInt lifeTime = this.LifeTime;
    if (lifeTime != null)
      ((IReference) lifeTime).Release();
    SharedPBool notStickOnGround = this.m_NotStickOnGround;
    if (notStickOnGround != null)
      ((IReference) notStickOnGround).Release();
    SharedPBool ignoreCharging = this.IgnoreCharging;
    if (ignoreCharging != null)
      ((IReference) ignoreCharging).Release();
    SharedPFloat force = this.Force;
    if (force != null)
      ((IReference) force).Release();
    SharedPBool setRotation = this.SetRotation;
    if (setRotation != null)
      ((IReference) setRotation).Release();
    SharedPFloat endReachedDistance = this.EndReachedDistance;
    if (endReachedDistance != null)
      ((IReference) endReachedDistance).Release();
    SharedPBool ignoreLocalMove = this.IgnoreLocalMove;
    if (ignoreLocalMove != null)
      ((IReference) ignoreLocalMove).Release();
    SharedPBool playStopAnim = this.PlayStopAnim;
    if (playStopAnim != null)
      ((IReference) playStopAnim).Release();
    SharedPBeUnit lookTarget = this.LookTarget;
    if (lookTarget == null)
      return;
    ((IReference) lookTarget).Release();
  }

  public override bool OnEnter()
  {
    Vector3 vector3 = this.CustomWorldPos.Value + this.PositionOffset.Value - this.m_CasterObj.transform.position;
    SharedPBool setRotation = this.SetRotation;
    bool flag1 = setRotation != null && setRotation.Value;
    SharedPInt lifeTime = this.LifeTime;
    int num1 = lifeTime != null ? lifeTime.Value : 0;
    SharedPBool notStickOnGround = this.m_NotStickOnGround;
    bool flag2 = (notStickOnGround != null ? (notStickOnGround.Value ? 1 : 0) : 0) == 0;
    SharedPFloat endReachedDistance = this.EndReachedDistance;
    float num2 = endReachedDistance != null ? endReachedDistance.Value : 0.0f;
    PositionOffsetUtility.PositionOffsetData positionOffsetData = PositionOffsetUtility.PositionOffsetData.Default() with
    {
      skillComponent = (SkillComponentBase) this,
      direction = vector3,
      setRotation = flag1,
      lookTarget = this.LookTarget?.Value ?? (BeUnit) null,
      lifeTime = num1,
      stop = (LayerMask) this.StopLayers.value,
      stuck = (LayerMask) this.StuckButNotStopLayers.value,
      stickOnGround = flag2
    };
    ref PositionOffsetUtility.PositionOffsetData local1 = ref positionOffsetData;
    SharedPBool ignoreCharging = this.IgnoreCharging;
    int num3 = ignoreCharging != null ? (ignoreCharging.Value ? 1 : 0) : 0;
    local1.ignoreLayer = num3 != 0;
    ref PositionOffsetUtility.PositionOffsetData local2 = ref positionOffsetData;
    SharedPFloat force = this.Force;
    double num4 = force != null ? (double) force.Value : 0.0;
    local2.force = (float) num4;
    positionOffsetData.queryTriggerInteraction = this.QueryTriggerInteraction;
    positionOffsetData.endReachedDistance = num2;
    ref PositionOffsetUtility.PositionOffsetData local3 = ref positionOffsetData;
    SharedPBool ignoreLocalMove = this.IgnoreLocalMove;
    int num5 = ignoreLocalMove != null ? (ignoreLocalMove.Value ? 1 : 0) : 0;
    local3.ignoreLocalMove = num5 != 0;
    ref PositionOffsetUtility.PositionOffsetData local4 = ref positionOffsetData;
    SharedPBool playStopAnim = this.PlayStopAnim;
    int num6 = playStopAnim != null ? (playStopAnim.Value ? 1 : 0) : 1;
    local4.PlayStopAnim = num6 != 0;
    PositionOffsetUtility.PositionOffset(positionOffsetData);
    return true;
  }

  public override bool OnExit() => true;
}
