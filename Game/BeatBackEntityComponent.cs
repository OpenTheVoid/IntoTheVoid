// Decompiled with JetBrains decompiler
// Type: BeatBackEntityComponent
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using GameFramework;
using Opsive.Shared.Events;
using Opsive.UltimateCharacterController.Game;
using Opsive.UltimateCharacterController.Objects;
using TPS.RunTime;
using UnityEngine;

#nullable disable
public class BeatBackEntityComponent : EntityComponentBase
{
  public SharedPFloat range;
  public SharedPBool bBeatBack;
  public SharedPFloat force;
  public SharedPFloat damping;

  public override void OnAwake(int uid)
  {
    this.range?.SafeSetReferenceID(uid);
    this.bBeatBack?.SafeSetReferenceID(uid);
    this.force?.SafeSetReferenceID(uid);
    this.damping?.SafeSetReferenceID(uid);
  }

  public override IComponent Copy()
  {
    BeatBackEntityComponent backEntityComponent = ReferencePool.Acquire<BeatBackEntityComponent>();
    backEntityComponent.range = this.range?.Copy();
    backEntityComponent.bBeatBack = this.bBeatBack?.Copy();
    backEntityComponent.force = this.force?.Copy();
    backEntityComponent.damping = this.damping?.Copy();
    return (IComponent) backEntityComponent;
  }

  public override void Clear()
  {
    SharedPFloat range = this.range;
    if (range != null)
      ((IReference) range).Release();
    SharedPBool bBeatBack = this.bBeatBack;
    if (bBeatBack != null)
      ((IReference) bBeatBack).Release();
    SharedPFloat force = this.force;
    if (force != null)
      ((IReference) force).Release();
    SharedPFloat damping = this.damping;
    if (damping == null)
      return;
    ((IReference) damping).Release();
  }

  public override bool OnEnter()
  {
    this.BeatBackEntityComponentOnEnter(this);
    return base.OnEnter();
  }

  public override bool OnExit()
  {
    Opsive.Shared.Events.EventHandler.ExecuteEvent<BeatBackEntityComponent>("BeatBackEntityComponent_OnExit", this);
    return base.OnExit();
  }

  private void BeatBackEntityComponentOnEnter(BeatBackEntityComponent com)
  {
    float num = com.range.Value;
    GameObject gameObject = com.m_Entity.beObject.gameObject;
    TrajectoryObject trajectoryObject = gameObject.SafeAddComponent<TrajectoryObject>();
    trajectoryObject.Collision = TrajectoryObject.CollisionMode.Ignore;
    trajectoryObject.Initialize(Vector3.zero, Vector3.zero, com.m_Entity.OriginalCreator.beObject.gameObject);
    trajectoryObject.ImpactLayers = (LayerMask) (1 << LayerManager.MovingPlatform);
    trajectoryObject.enabled = true;
    Vector3 position = gameObject.transform.position;
    Vector3 vector3_1 = position - com.m_Entity.OriginalCreator.beObject.gameObject.transform.position;
    Vector3 vector3_2 = (com.bBeatBack.Value ? -vector3_1.normalized : vector3_1.normalized) * num + position;
    Vector3 velocity = trajectoryObject.CalculateVelocity(position, vector3_2);
    trajectoryObject.Damping = com.damping.Value;
    Debug.DrawLine(position, vector3_2, Color.green, 10f);
    Debug.LogError((object) $"击退{vector3_2}");
    trajectoryObject.Speed = 1f;
    trajectoryObject.ForceMultiplier = 1f;
    trajectoryObject.AddForce(velocity);
  }
}
