// Decompiled with JetBrains decompiler
// Type: Opsive.UltimateCharacterController.Character.Effects.BossStomp
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using Opsive.Shared.Game;
using Opsive.UltimateCharacterController.Utility;
using System;
using UnityEngine;

#nullable disable
namespace Opsive.UltimateCharacterController.Character.Effects;

public class BossStomp : Effect
{
  [Tooltip("The direction to apply the positional force.")]
  [SerializeField]
  protected Vector3 m_PositionalStompDirection = Vector3.down;
  [Tooltip("The strength of the positional boss stomp.")]
  [SerializeField]
  protected MinMaxFloat m_PositionalStrength = new MinMaxFloat(0.5f, 1f);
  [Tooltip("The direction to apply the rotational force.")]
  [SerializeField]
  protected Vector3 m_RotationalStompDirection = Vector3.forward;
  [Tooltip("The strength of the rotational boss stomp.")]
  [SerializeField]
  protected MinMaxFloat m_RotationalStrength = new MinMaxFloat(10f, 15f);
  [Tooltip("The number of times the stomp effect should play. Set to -1 to play the efffect until the effect is stopped or disabled.")]
  [SerializeField]
  protected int m_RepeatCount;
  [Tooltip("The delay until the stomp plays again.")]
  [SerializeField]
  protected float m_RepeatDelay = 1f;
  private int m_StopCount;
  private ScheduledEventBase m_StopEvent;

  public Vector3 PositionalStompDirection
  {
    get => this.m_PositionalStompDirection;
    set => this.m_PositionalStompDirection = value;
  }

  public MinMaxFloat PositionalStrength
  {
    get => this.m_PositionalStrength;
    set => this.m_PositionalStrength = value;
  }

  public Vector3 RotationalStompDirection
  {
    get => this.m_RotationalStompDirection;
    set => this.m_RotationalStompDirection = value;
  }

  public MinMaxFloat RotationalStrength
  {
    get => this.m_RotationalStrength;
    set => this.m_RotationalStrength = value;
  }

  public int RepeatCount
  {
    get => this.m_RepeatCount;
    set => this.m_RepeatCount = value;
  }

  public float RepeatDelay
  {
    get => this.m_RepeatDelay;
    set => this.m_RepeatDelay = value;
  }

  public override bool CanStartEffect() => (UnityEngine.Object) this.m_CameraController != (UnityEngine.Object) null;

  protected override void EffectStarted()
  {
    base.EffectStarted();
    this.m_StopCount = 0;
    this.Stomp();
  }

  private void Stomp()
  {
    this.m_CameraController.AddSecondaryPositionalForce(this.m_PositionalStompDirection * this.m_PositionalStrength.RandomValue, 0.0f);
    this.m_CameraController.AddSecondaryRotationalForce(this.m_RotationalStompDirection * this.m_RotationalStrength.RandomValue * ((double) UnityEngine.Random.value > 0.5 ? 1f : -1f), 0.0f);
    ++this.m_StopCount;
    if (this.m_RepeatCount == -1 || this.m_StopCount < this.m_RepeatCount)
      this.m_StopEvent = SchedulerBase.ScheduleFixed(this.m_RepeatDelay, new Action(this.Stomp));
    else
      this.StopEffect();
  }

  protected override void EffectStopped()
  {
    base.EffectStopped();
    SchedulerBase.Cancel(this.m_StopEvent);
    this.m_StopEvent = (ScheduledEventBase) null;
  }
}
