// Decompiled with JetBrains decompiler
// Type: FollowComponent
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using GameFramework;
using MEC;
using Opsive.Shared.Events;
using System;
using System.Collections.Generic;
using TPS.RunTime;
using UnityEngine;
using UnityEngine.Animations;

#nullable disable
public class FollowComponent : EntityComponentBase
{
  public SharedPBool m_UseFixedUpdate;
  public SharedPGameObject m_FollowObject;
  public SharedPBeUnit m_FollowTarget;
  public PointConfig pointConfig;
  public SharedPBool useCreatorScale;
  public SharedPVector3 pointPositionOffset;
  public SharedPVector3 pointRotationOffset;
  public UnityEngine.Animations.Axis rotateAxis;
  public SharedPInt Duration;
  public SharedPBool ListenToCharacterChange;
  private ParentConstraint parentConstraint;
  private FixedUpParentConstraint fParentConstraint;
  private CoroutineHandle timerHandle;

  public override void OnAwake(int uid)
  {
    this.m_FollowTarget?.SafeSetReferenceID(uid);
    this.pointPositionOffset?.SafeSetReferenceID(uid);
    this.pointRotationOffset?.SafeSetReferenceID(uid);
    this.Duration?.SafeSetReferenceID(uid);
    this.m_FollowObject?.SafeSetReferenceID(uid);
    this.m_UseFixedUpdate?.SafeSetReferenceID(uid);
    this.useCreatorScale?.SafeSetReferenceID(uid);
    this.ListenToCharacterChange?.SafeSetReferenceID(uid);
  }

  public override IComponent Copy()
  {
    FollowComponent followComponent = ReferencePool.Acquire<FollowComponent>();
    followComponent.m_FollowTarget = this.m_FollowTarget?.Copy();
    followComponent.pointConfig = this.pointConfig;
    followComponent.pointPositionOffset = this.pointPositionOffset?.Copy();
    followComponent.pointRotationOffset = this.pointRotationOffset?.Copy();
    followComponent.rotateAxis = this.rotateAxis;
    followComponent.Duration = this.Duration?.Copy();
    followComponent.m_FollowObject = this.m_FollowObject?.Copy();
    followComponent.m_UseFixedUpdate = this.m_UseFixedUpdate?.Copy();
    followComponent.useCreatorScale = this.useCreatorScale?.Copy();
    followComponent.ListenToCharacterChange = this.ListenToCharacterChange?.Copy();
    return (IComponent) followComponent;
  }

  public override void Clear()
  {
    SharedPBeUnit followTarget = this.m_FollowTarget;
    if (followTarget != null)
      ((IReference) followTarget).Release();
    SharedPVector3 pointPositionOffset = this.pointPositionOffset;
    if (pointPositionOffset != null)
      ((IReference) pointPositionOffset).Release();
    SharedPVector3 pointRotationOffset = this.pointRotationOffset;
    if (pointRotationOffset != null)
      ((IReference) pointRotationOffset).Release();
    SharedPInt duration = this.Duration;
    if (duration != null)
      ((IReference) duration).Release();
    SharedPGameObject followObject = this.m_FollowObject;
    if (followObject != null)
      ((IReference) followObject).Release();
    SharedPBool useFixedUpdate = this.m_UseFixedUpdate;
    if (useFixedUpdate != null)
      ((IReference) useFixedUpdate).Release();
    SharedPBool useCreatorScale = this.useCreatorScale;
    if (useCreatorScale != null)
      ((IReference) useCreatorScale).Release();
    SharedPBool toCharacterChange = this.ListenToCharacterChange;
    if (toCharacterChange == null)
      return;
    ((IReference) toCharacterChange).Release();
  }

  private bool UseFixedUpdate()
  {
    BeUnit beUnit = this.m_FollowTarget?.Value ?? this.m_Entity.OriginalCreator;
    if ((UnityEngine.Object) beUnit.beObject == (UnityEngine.Object) null)
      return false;
    GameObject gameObject = this.m_FollowObject?.Value;
    this.fParentConstraint = this.m_EntityGO.SafeAddComponent<FixedUpParentConstraint>();
    this.fParentConstraint.enabled = true;
    this.fParentConstraint.SetSource(!((UnityEngine.Object) gameObject != (UnityEngine.Object) null) ? this.pointConfig.GetPointObject(beUnit.beObject)?.transform ?? beUnit.beObject.transform : gameObject.transform);
    FixedUpParentConstraint parentConstraint1 = this.fParentConstraint;
    SharedPVector3 pointPositionOffset = this.pointPositionOffset;
    Vector3 offset1 = pointPositionOffset != null ? pointPositionOffset.Value : Vector3.zero;
    parentConstraint1.SetTranslationOffset(0, offset1);
    FixedUpParentConstraint parentConstraint2 = this.fParentConstraint;
    SharedPVector3 pointRotationOffset = this.pointRotationOffset;
    Vector3 offset2 = pointRotationOffset != null ? pointRotationOffset.Value : Vector3.zero;
    parentConstraint2.SetRotationOffset(0, offset2);
    SharedPInt duration = this.Duration;
    int num = duration != null ? duration.Value : -1;
    if (num != -1)
      this.timerHandle = Timing.CallDelayed((float) num / 1000f, (Action) (() =>
      {
        if (!((UnityEngine.Object) this.fParentConstraint != (UnityEngine.Object) null))
          return;
        this.fParentConstraint.enabled = false;
      }));
    return base.OnEnter();
  }

  public override bool OnEnter()
  {
    SharedPBool toCharacterChange = this.ListenToCharacterChange;
    if ((toCharacterChange != null ? (toCharacterChange.Value ? 1 : 0) : 0) != 0)
      Opsive.Shared.Events.EventHandler.RegisterEvent<CharacterUnit>("OnCharacterLoginBattleImmediately", new Action<CharacterUnit>(this.OnCharacterLoginBattleImmediately));
    SharedPBool useFixedUpdate = this.m_UseFixedUpdate;
    if ((useFixedUpdate != null ? (useFixedUpdate.Value ? 1 : 0) : 0) != 0)
      return this.UseFixedUpdate();
    BeUnit beUnit = this.m_FollowTarget?.Value ?? this.m_Entity.OriginalCreator;
    if ((UnityEngine.Object) beUnit.beObject == (UnityEngine.Object) null)
      return false;
    GameObject gameObject = this.m_FollowObject?.Value;
    this.parentConstraint = this.m_EntityGO.SafeAddComponent<ParentConstraint>();
    this.parentConstraint.enabled = true;
    Transform transform = !((UnityEngine.Object) gameObject != (UnityEngine.Object) null) ? this.pointConfig.GetPointObject(beUnit.beObject)?.transform ?? beUnit.beObject.transform : gameObject.transform;
    this.parentConstraint.SetSources(new List<ConstraintSource>()
    {
      new ConstraintSource()
      {
        sourceTransform = transform,
        weight = 1f
      }
    });
    ParentConstraint parentConstraint1 = this.parentConstraint;
    SharedPVector3 pointPositionOffset = this.pointPositionOffset;
    Vector3 vector3_1 = pointPositionOffset != null ? pointPositionOffset.Value : Vector3.zero;
    parentConstraint1.SetTranslationOffset(0, vector3_1);
    ParentConstraint parentConstraint2 = this.parentConstraint;
    SharedPVector3 pointRotationOffset = this.pointRotationOffset;
    Vector3 vector3_2 = pointRotationOffset != null ? pointRotationOffset.Value : Vector3.zero;
    parentConstraint2.SetRotationOffset(0, vector3_2);
    this.parentConstraint.locked = true;
    this.parentConstraint.weight = 1f;
    this.parentConstraint.constraintActive = true;
    this.parentConstraint.rotationAxis = this.rotateAxis;
    SharedPInt duration = this.Duration;
    int num = duration != null ? duration.Value : -1;
    if (num != -1)
      this.timerHandle = Timing.CallDelayed((float) num / 1000f, (Action) (() =>
      {
        if (!((UnityEngine.Object) this.parentConstraint != (UnityEngine.Object) null))
          return;
        this.parentConstraint.enabled = false;
      }));
    return base.OnEnter();
  }

  public override bool OnExit()
  {
    SharedPBool toCharacterChange = this.ListenToCharacterChange;
    if ((toCharacterChange != null ? (toCharacterChange.Value ? 1 : 0) : 0) != 0)
      Opsive.Shared.Events.EventHandler.UnregisterEvent<CharacterUnit>("OnCharacterLoginBattleImmediately", new Action<CharacterUnit>(this.OnCharacterLoginBattleImmediately));
    Timing.KillCoroutines(this.timerHandle);
    if ((UnityEngine.Object) this.parentConstraint != (UnityEngine.Object) null)
    {
      this.parentConstraint.enabled = false;
      this.parentConstraint = (ParentConstraint) null;
    }
    if ((UnityEngine.Object) this.fParentConstraint != (UnityEngine.Object) null)
    {
      this.fParentConstraint.enabled = false;
      this.fParentConstraint = (FixedUpParentConstraint) null;
    }
    return base.OnExit();
  }

  private void OnCharacterLoginBattleImmediately(CharacterUnit character)
  {
    if (character == null || (UnityEngine.Object) character.beObject == (UnityEngine.Object) null || (UnityEngine.Object) this.m_FollowObject?.Value != (UnityEngine.Object) null)
      return;
    Transform source = this.pointConfig.GetPointObject((BeObject) character.beObject)?.transform ?? character.beObject.transform;
    if ((UnityEngine.Object) source == (UnityEngine.Object) null)
      return;
    SharedPBool useFixedUpdate = this.m_UseFixedUpdate;
    if ((useFixedUpdate != null ? (useFixedUpdate.Value ? 1 : 0) : 0) != 0)
    {
      if (!((UnityEngine.Object) this.fParentConstraint != (UnityEngine.Object) null) || !this.fParentConstraint.enabled)
        return;
      this.fParentConstraint.SetSource(source);
    }
    else
    {
      if ((UnityEngine.Object) this.parentConstraint != (UnityEngine.Object) null && this.parentConstraint.enabled)
        this.parentConstraint.SetSources(new List<ConstraintSource>()
        {
          new ConstraintSource()
          {
            sourceTransform = source,
            weight = 1f
          }
        });
      if (!((UnityEngine.Object) this.fParentConstraint != (UnityEngine.Object) null) || !this.fParentConstraint.enabled)
        return;
      this.fParentConstraint.SetSource(source);
    }
  }
}
