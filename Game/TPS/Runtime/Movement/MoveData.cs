// Decompiled with JetBrains decompiler
// Type: TPS.RunTime.Movement.MoveData
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using UnityEngine;

#nullable disable
namespace TPS.RunTime.Movement;

public struct MoveData
{
  public Vector3 direction;
  public int lifeTime;
  public int Priority;
  public LayerMask stop;
  public LayerMask stuck;
  public bool stickOnGround;
  public bool ignoreCharging;
  public float force;
  public QueryTriggerInteraction queryTriggerInteraction;
  public bool MoveByCurve;
  public AnimationCurve animationCurve;
  public Vector3 velocity;
  public float gravity;
  public float damageValue;
  public bool FromFalter;
  public float endReachedDistance;
  public MoveType MoveType;
  public float initialForce;
  public float friction;
  public float bounciness;
  public float minVelocity;
  public bool enableBounce;
  public bool enableFriction;
  public LayerMask bounceableLayers;
  public GameObject adsorbTarget;
  public float hitFlyDuration;
  public float interval;
  public float adsorbMoveDuration;
  public bool useRealtimeTarget;
  public Vector3 targetPositionSnapshot;
  public IComponent sourceComponent;

  public bool hasAdsorbTarget => (Object) this.adsorbTarget != (Object) null;

  public bool hasSourceComponent => this.sourceComponent != null;

  public void SetSourceComponent<T>(T component) where T : IComponent
  {
    this.sourceComponent = (IComponent) component;
  }

  public T GetSourceComponent<T>() where T : Component => this.sourceComponent as T;

  public void ClearSourceComponent() => this.sourceComponent = (IComponent) null;
}
