// Decompiled with JetBrains decompiler
// Type: DirectionPositionOffsetComponent
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using DrawSystem;
using GameFramework;
using TPS.RunTime;
using UnityEngine;

#nullable disable
public class DirectionPositionOffsetComponent : SkillComponentBase
{
  public SharedPVector3 CustomWorldDirection;
  public SharedPVector3 DirectionOffset;
  public SharedPFloat Distance;
  public SharedPInt LifeTime;
  public MyLayerMask StopLayers;
  public MyLayerMask StuckButNotStopLayers;
  public QueryTriggerInteraction QueryTriggerInteraction = QueryTriggerInteraction.Ignore;
  public SharedPBool m_NotStickOnGround;
  public SharedPBool IgnoreCharging;
  public SharedPFloat Force;
  public SharedPBool SetRotation;
  public SharedPBool ContinuedSetRotation;
  public SharedPBool SetCameraDamping;
  public SharedPFloat Duration;
  public AnimationCurve mCameraSmoothCurve;
  public AnimationCurve mControlCurve;
  public SharedPBool PlayStopAnim;

  public override void EditorInit()
  {
    this.CustomWorldDirection = SharedPVector3.Acquire();
    this.DirectionOffset = SharedPVector3.Acquire();
    this.Distance = SharedPFloat.Acquire();
    this.LifeTime = SharedPInt.Acquire();
    this.m_NotStickOnGround = SharedPBool.Acquire();
    this.IgnoreCharging = SharedPBool.Acquire();
    this.Force = SharedPFloat.Acquire();
    this.SetRotation = SharedPBool.Acquire();
    this.SetCameraDamping = SharedPBool.Acquire();
    this.Duration = SharedPFloat.Acquire();
    this.PlayStopAnim = SharedPBool.Acquire();
    this.mCameraSmoothCurve = AnimationCurve.Linear(0.0f, 0.0f, 1f, 1f);
    this.mControlCurve = AnimationCurve.Linear(0.0f, 0.0f, 1f, 1f);
  }

  public override void OnAwake(int uid)
  {
    this.CustomWorldDirection?.SafeSetReferenceID(uid);
    this.DirectionOffset?.SafeSetReferenceID(uid);
    this.Distance?.SafeSetReferenceID(uid);
    this.LifeTime?.SafeSetReferenceID(uid);
    this.m_NotStickOnGround?.SafeSetReferenceID(uid);
    this.IgnoreCharging?.SafeSetReferenceID(uid);
    this.Force?.SafeSetReferenceID(uid);
    this.SetRotation?.SafeSetReferenceID(uid);
    this.SetCameraDamping?.SafeSetReferenceID(uid);
    this.Duration?.SafeSetReferenceID(uid);
    this.PlayStopAnim?.SafeSetReferenceID(uid);
    this.ContinuedSetRotation?.SafeSetReferenceID(uid);
  }

  public override IComponent Copy()
  {
    DirectionPositionOffsetComponent positionOffsetComponent = ReferencePool.Acquire<DirectionPositionOffsetComponent>();
    positionOffsetComponent.CustomWorldDirection = this.CustomWorldDirection?.Copy();
    positionOffsetComponent.DirectionOffset = this.DirectionOffset?.Copy();
    positionOffsetComponent.Distance = this.Distance?.Copy();
    positionOffsetComponent.LifeTime = this.LifeTime?.Copy();
    positionOffsetComponent.StopLayers = this.StopLayers;
    positionOffsetComponent.StuckButNotStopLayers = this.StuckButNotStopLayers;
    positionOffsetComponent.m_NotStickOnGround = this.m_NotStickOnGround?.Copy();
    positionOffsetComponent.IgnoreCharging = this.IgnoreCharging?.Copy();
    positionOffsetComponent.Force = this.Force?.Copy();
    positionOffsetComponent.QueryTriggerInteraction = this.QueryTriggerInteraction;
    positionOffsetComponent.SetRotation = this.SetRotation?.Copy();
    positionOffsetComponent.SetCameraDamping = this.SetCameraDamping?.Copy();
    positionOffsetComponent.mControlCurve = this.mControlCurve;
    positionOffsetComponent.mCameraSmoothCurve = this.mCameraSmoothCurve;
    positionOffsetComponent.Duration = this.Duration?.Copy();
    positionOffsetComponent.PlayStopAnim = this.PlayStopAnim?.Copy();
    positionOffsetComponent.ContinuedSetRotation = this.ContinuedSetRotation?.Copy();
    return (IComponent) positionOffsetComponent;
  }

  public override void Clear()
  {
    SharedPVector3 customWorldDirection = this.CustomWorldDirection;
    if (customWorldDirection != null)
      ((IReference) customWorldDirection).Release();
    SharedPVector3 directionOffset = this.DirectionOffset;
    if (directionOffset != null)
      ((IReference) directionOffset).Release();
    SharedPFloat distance = this.Distance;
    if (distance != null)
      ((IReference) distance).Release();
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
    SharedPBool setCameraDamping = this.SetCameraDamping;
    if (setCameraDamping != null)
      ((IReference) setCameraDamping).Release();
    SharedPFloat duration = this.Duration;
    if (duration != null)
      ((IReference) duration).Release();
    SharedPBool playStopAnim = this.PlayStopAnim;
    if (playStopAnim != null)
      ((IReference) playStopAnim).Release();
    SharedPBool continuedSetRotation = this.ContinuedSetRotation;
    if (continuedSetRotation == null)
      return;
    ((IReference) continuedSetRotation).Release();
  }

  public override bool OnEnter()
  {
    Vector3 vector3 = (this.CustomWorldDirection.Value + this.DirectionOffset.Value).normalized * this.Distance.Value;
    SharedPBool setRotation = this.SetRotation;
    bool flag1 = setRotation != null && setRotation.Value;
    SharedPInt lifeTime = this.LifeTime;
    int num1 = lifeTime != null ? lifeTime.Value : 0;
    SharedPBool notStickOnGround = this.m_NotStickOnGround;
    bool flag2 = (notStickOnGround != null ? (notStickOnGround.Value ? 1 : 0) : 0) == 0;
    SharedPBool setCameraDamping = this.SetCameraDamping;
    bool flag3 = setCameraDamping != null && setCameraDamping.Value;
    PositionOffsetUtility.PositionOffsetData positionOffsetData = PositionOffsetUtility.PositionOffsetData.Default() with
    {
      skillComponent = (SkillComponentBase) this,
      direction = vector3,
      setRotation = flag1,
      lifeTime = num1,
      stop = (LayerMask) this.StopLayers.value,
      stuck = (LayerMask) this.StuckButNotStopLayers.value,
      stickOnGround = flag2
    };
    ref PositionOffsetUtility.PositionOffsetData local1 = ref positionOffsetData;
    SharedPBool ignoreCharging = this.IgnoreCharging;
    int num2 = ignoreCharging != null ? (ignoreCharging.Value ? 1 : 0) : 0;
    local1.ignoreLayer = num2 != 0;
    ref PositionOffsetUtility.PositionOffsetData local2 = ref positionOffsetData;
    SharedPFloat force = this.Force;
    double num3 = force != null ? (double) force.Value : 0.0;
    local2.force = (float) num3;
    positionOffsetData.queryTriggerInteraction = this.QueryTriggerInteraction;
    positionOffsetData.animationCurve = this.mControlCurve;
    positionOffsetData.setCameraDamping = flag3;
    positionOffsetData.CameraSmoothCurve = this.mCameraSmoothCurve;
    ref PositionOffsetUtility.PositionOffsetData local3 = ref positionOffsetData;
    SharedPFloat duration = this.Duration;
    double num4 = duration != null ? (double) duration.Value : 0.0;
    local3.Duration = (float) num4;
    ref PositionOffsetUtility.PositionOffsetData local4 = ref positionOffsetData;
    SharedPBool playStopAnim = this.PlayStopAnim;
    int num5 = playStopAnim != null ? (playStopAnim.Value ? 1 : 0) : 1;
    local4.PlayStopAnim = num5 != 0;
    ref PositionOffsetUtility.PositionOffsetData local5 = ref positionOffsetData;
    SharedPBool continuedSetRotation = this.ContinuedSetRotation;
    int num6 = continuedSetRotation != null ? (continuedSetRotation.Value ? 1 : 0) : 1;
    local5.ContinuedSetRotation = num6 != 0;
    PositionOffsetUtility.PositionOffset(positionOffsetData);
    return true;
  }

  public override bool OnExit() => true;

  public void DrawDirectionAndDistance()
  {
    if ((Object) this.m_CasterObj == (Object) null)
      return;
    Vector3 position = this.m_CasterObj.transform.position;
    Vector3 normalized = (this.CustomWorldDirection.Value + this.DirectionOffset.Value).normalized;
    float distance = this.Distance.Value;
    DrawInGame.DrawDirectionPath(position, normalized, distance, Color.yellow, 5f, name: "SkillDirection");
    if (this.mControlCurve == null)
      return;
    DrawInGame.DrawAnimationCurve(position, position + normalized * distance, this.mControlCurve, new Vector3?(Vector3.up), color: Color.cyan, duration: 5f, name: "SkillCurve");
  }
}
