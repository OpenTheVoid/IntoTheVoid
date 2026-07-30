// Decompiled with JetBrains decompiler
// Type: Opsive.UltimateCharacterController.Motion.Spring
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using Opsive.Shared.Game;
using Opsive.Shared.Utility;
using Opsive.UltimateCharacterController.Utility;
using System;
using UnityEngine;

#nullable disable
namespace Opsive.UltimateCharacterController.Motion;

[Serializable]
public class Spring
{
  [Tooltip("Spring stiffness - or mechanical strength - determines how loosely or rigidly the spring's velocity behaves.")]
  [Range(0.0f, 10f)]
  [SerializeField]
  protected float m_Stiffness = 0.2f;
  [Tooltip("Damping makes the spring velocity wear off as it approaches its rest state.")]
  [Range(0.0f, 1f)]
  [SerializeField]
  protected float m_Damping = 0.25f;
  [Tooltip("The amount of time it takes for the velocity to have its full impact.")]
  [SerializeField]
  protected float m_VelocityFadeInLength = 1f;
  [Tooltip("The maximum number of frames that the soft force can be spread over.")]
  [SerializeField]
  protected int m_MaxSoftForceFrames = 120;
  [Tooltip("The minimum value of the velocity.")]
  [SerializeField]
  protected float m_MinVelocity = 1E-05f;
  [Tooltip("The maximum value of the velocity.")]
  [SerializeField]
  protected float m_MaxVelocity = 10000f;
  [Tooltip("The minimum value of the spring.")]
  [SerializeField]
  protected Vector3 m_MinValue = new Vector3(-10000f, -10000f, -10000f);
  [Tooltip("The maximum value of the spring.")]
  [SerializeField]
  protected Vector3 m_MaxValue = new Vector3(10000f, 10000f, 10000f);
  private Vector3 m_Value;
  private Vector3 m_Velocity;
  private Vector3 m_RestValue;
  private bool m_RotationalSpring;
  private float m_VelocityFadeInCap;
  private float m_VelocityFadeInEndTime;
  private Vector3[] m_SoftForceFrames;
  private float m_TimeScale = 1f;
  private bool m_Resting;
  private float m_BreakForce = 0.25f;
  private ScheduledEventBase m_ScheduledEvent;
  private Spring.EventData delayEvent;
  public bool useDelayEventCB;

  public float Stiffness
  {
    get => this.m_Stiffness;
    set => this.m_Stiffness = value;
  }

  public float Damping
  {
    get => this.m_Damping;
    set => this.m_Damping = value;
  }

  public float VelocityFadeInLength
  {
    get => this.m_VelocityFadeInLength;
    set => this.m_VelocityFadeInLength = value;
  }

  public int MaxSoftForceFrames
  {
    get => this.m_MaxSoftForceFrames;
    set => this.m_MaxSoftForceFrames = value;
  }

  public float MinVelocity
  {
    get => this.m_MinVelocity;
    set => this.m_MinVelocity = value;
  }

  public float MaxVelocity
  {
    get => this.m_MaxVelocity;
    set => this.m_MaxVelocity = value;
  }

  public Vector3 MinValue
  {
    get => this.m_MinValue;
    set => this.m_MinValue = value;
  }

  public Vector3 MaxValue
  {
    get => this.m_MaxValue;
    set => this.m_MaxValue = value;
  }

  public bool Resting => this.m_Resting;

  [@NonSerialized]
  public Vector3 Value
  {
    get => this.m_Value;
    set => this.m_Value = value;
  }

  [@NonSerialized]
  public Vector3 Velocity
  {
    get => this.m_Velocity;
    set => this.m_Velocity = value;
  }

  [@NonSerialized]
  public Vector3 RestValue
  {
    get => this.m_RestValue;
    set
    {
      this.m_Resting = false;
      if (this.m_RotationalSpring)
      {
        this.m_RestValue.x = MathUtility.ClampInnerAngle(value.x);
        this.m_RestValue.y = MathUtility.ClampInnerAngle(value.y);
        this.m_RestValue.z = MathUtility.ClampInnerAngle(value.z);
      }
      else
        this.m_RestValue = value;
    }
  }

  public float TimeScale
  {
    set => this.m_TimeScale = value;
  }

  public void SetDelayEvent(int delayFrame, float stiffness, float damping)
  {
    if (this.delayEvent == null)
    {
      this.delayEvent = new Spring.EventData(delayFrame, stiffness, damping);
    }
    else
    {
      this.delayEvent.delayFrame = delayFrame;
      this.delayEvent.stiffness = stiffness;
      this.delayEvent.damping = damping;
    }
  }

  public void ClearDelayEvent() => this.delayEvent = (Spring.EventData) null;

  public Spring()
  {
  }

  public Spring(float stiffness, float damping)
  {
    this.m_Stiffness = stiffness;
    this.m_Damping = damping;
  }

  public void Initialize(bool rotationalSpring, bool fixedUpdate)
  {
    if (!Application.isPlaying || this.m_ScheduledEvent != null)
      return;
    this.m_SoftForceFrames = new Vector3[this.m_MaxSoftForceFrames];
    this.m_ScheduledEvent = fixedUpdate ? SchedulerBase.ScheduleFixed(-1f, new Action(this.Tick)) : SchedulerBase.Schedule(-1f, new Action(this.Tick));
    this.m_VelocityFadeInEndTime = Time.time + this.m_VelocityFadeInLength;
    this.m_Resting = false;
    this.m_RotationalSpring = rotationalSpring;
    if (this.m_RotationalSpring)
    {
      this.m_RestValue.x = MathUtility.ClampInnerAngle(this.m_RestValue.x);
      this.m_RestValue.y = MathUtility.ClampInnerAngle(this.m_RestValue.y);
      this.m_RestValue.z = MathUtility.ClampInnerAngle(this.m_RestValue.z);
    }
    this.Reset();
  }

  public CallBack DelayEventCB { get; set; }

  private void InvokeDelayEvent()
  {
    --this.delayEvent.delayFrame;
    if (this.delayEvent.delayFrame > 0)
      return;
    this.Straight(this.delayEvent.stiffness, this.delayEvent.damping);
    this.ClearDelayEvent();
    if (!this.useDelayEventCB)
      return;
    CallBack delayEventCb = this.DelayEventCB;
    if (delayEventCb != null)
      delayEventCb();
    this.useDelayEventCB = false;
  }

  private void Tick()
  {
    if ((double) Time.timeScale == 0.0 || (double) this.m_TimeScale == 0.0)
      return;
    if (this.delayEvent != null)
      this.InvokeDelayEvent();
    if ((double) this.m_VelocityFadeInCap != 1.0)
      this.m_VelocityFadeInCap = (double) this.m_VelocityFadeInEndTime <= (double) Time.time ? 1f : Mathf.Clamp01((float) (1.0 - ((double) this.m_VelocityFadeInEndTime - (double) Time.time) / ((double) this.m_VelocityFadeInLength / (double) this.m_TimeScale)));
    if (this.m_SoftForceFrames[0] != Vector3.zero)
    {
      this.AddForceInternal(this.m_SoftForceFrames[0]);
      for (int index = 0; index < this.m_MaxSoftForceFrames; ++index)
      {
        this.m_SoftForceFrames[index] = index < this.m_MaxSoftForceFrames - 1 ? this.m_SoftForceFrames[index + 1] : Vector3.zero;
        if (this.m_SoftForceFrames[index] == Vector3.zero)
          break;
      }
    }
    this.Calculate();
  }

  private void Calculate()
  {
    if (this.m_Resting)
      return;
    this.m_Velocity += (this.m_RestValue - this.m_Value) * this.m_Stiffness;
    this.m_Velocity *= 1f - this.m_Damping;
    this.m_Velocity = Vector3.ClampMagnitude(this.m_Velocity, this.m_MaxVelocity);
    this.Move();
    if ((double) (this.m_RestValue - this.m_Value).sqrMagnitude > (double) this.m_MinVelocity * (double) this.m_MinVelocity)
      return;
    this.Reset();
  }

  private void Move()
  {
    this.m_Value += this.m_Velocity * this.m_TimeScale * Time.timeScale;
    this.m_Value.x = Mathf.Clamp(this.m_Value.x, this.m_MinValue.x, this.m_MaxValue.x);
    this.m_Value.y = Mathf.Clamp(this.m_Value.y, this.m_MinValue.y, this.m_MaxValue.y);
    this.m_Value.z = Mathf.Clamp(this.m_Value.z, this.m_MinValue.z, this.m_MaxValue.z);
  }

  public void AddForce(Vector3 force) => this.AddForce(force, 1);

  public void AddForce(Vector3 force, int frames)
  {
    if (frames > 1)
      this.AddSoftForce(force, (float) frames);
    else
      this.AddForceInternal(force);
  }

  private void AddForceInternal(Vector3 force)
  {
    force *= this.m_VelocityFadeInCap;
    this.m_Velocity += force;
    this.m_Velocity = Vector3.ClampMagnitude(this.m_Velocity, this.m_MaxVelocity);
    if (this.m_RotationalSpring)
    {
      this.m_Velocity.x = MathUtility.ClampInnerAngle(this.m_Velocity.x);
      this.m_Velocity.y = MathUtility.ClampInnerAngle(this.m_Velocity.y);
      this.m_Velocity.z = MathUtility.ClampInnerAngle(this.m_Velocity.z);
    }
    this.m_Resting = (double) this.m_Velocity.sqrMagnitude <= (double) this.m_MinVelocity * (double) this.m_MinVelocity && this.m_Value == this.m_RestValue;
  }

  private void AddSoftForce(Vector3 force, float frames)
  {
    frames = Mathf.Clamp(frames, 1f, (float) this.m_MaxSoftForceFrames);
    this.AddForceInternal(force / frames);
    for (int index = 0; index < Mathf.RoundToInt(frames) - 1; ++index)
      this.m_SoftForceFrames[index] += force / frames;
  }

  public void Reset()
  {
    this.m_Value = this.m_RestValue;
    this.m_Resting = true;
    this.Stop(true);
  }

  public void Stop(bool includeSoftForce)
  {
    this.m_Velocity = Vector3.zero;
    if (!includeSoftForce || this.m_SoftForceFrames == null)
      return;
    for (int index = 0; index < this.m_MaxSoftForceFrames; ++index)
      this.m_SoftForceFrames[index] = Vector3.zero;
  }

  private void Straight(float stiffness, float damping)
  {
    this.m_Stiffness = stiffness;
    this.m_Damping = damping;
    this.m_Resting = false;
    this.Stop(true);
  }

  public bool CheckBreakForce(float horizontalForce, float verticalForce)
  {
    return (double) horizontalForce + (double) verticalForce > (double) this.m_BreakForce;
  }

  public void Destroy()
  {
    this.ClearDelayEvent();
    if (this.m_ScheduledEvent != null)
    {
      SchedulerBase.Cancel(this.m_ScheduledEvent);
      this.m_ScheduledEvent = (ScheduledEventBase) null;
    }
    this.m_SoftForceFrames = (Vector3[]) null;
  }

  ~Spring() => this.Destroy();

  public class EventData
  {
    public int delayFrame;
    public float stiffness;
    public float damping;

    public EventData(int delayFrame, float stiffness, float damping)
    {
      this.delayFrame = delayFrame;
      this.stiffness = stiffness;
      this.damping = damping;
    }
  }
}
