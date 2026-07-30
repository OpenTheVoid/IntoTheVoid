// Decompiled with JetBrains decompiler
// Type: TPS.RunTime.RTAttribute
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using Opsive.Shared.Events;
using Opsive.Shared.Game;
using System;
using UnityEngine;

#nullable disable
namespace TPS.RunTime;

[Serializable]
public class RTAttribute
{
  [SerializeField]
  protected float m_MinValue;
  [SerializeField]
  protected float m_MaxValue = (float) int.MaxValue;
  [SerializeField]
  protected float m_Value = 100f;
  [SerializeField]
  protected RTAttribute.AutoUpdateValue m_AutoUpdateValueType;
  [SerializeField]
  protected float m_AutoUpdateStartDelay = 1f;
  [SerializeField]
  protected float m_AutoUpdateInterval = 0.1f;
  [SerializeField]
  protected float m_AutoUpdateAmount = 0.2f;
  private GameObject m_GameObject;
  private float m_StartValue;
  private ScheduledEventBase m_AutoUpdateEvent;

  public float MinValue
  {
    get => this.m_MinValue;
    set => this.m_MinValue = value;
  }

  public float MaxValue
  {
    get => this.m_MaxValue;
    set => this.m_MaxValue = value;
  }

  public float Value => this.m_Value;

  public void SetValue(float value)
  {
    if ((double) Math.Abs(Mathf.Clamp(value, this.m_MinValue, this.m_MaxValue) - this.m_Value) < 1.0 / 1000.0)
      return;
    this.m_Value = Mathf.Clamp(value, this.m_MinValue, this.m_MaxValue);
    Opsive.Shared.Events.EventHandler.ExecuteEvent<RTAttribute>((object) this.m_GameObject, "OnAttributeUpdateValue", this);
    this.ScheduleAutoUpdate(this.m_AutoUpdateStartDelay);
  }

  public RTAttribute.AutoUpdateValue AutoUpdateValueType
  {
    get => this.m_AutoUpdateValueType;
    set
    {
      this.m_AutoUpdateValueType = value;
      this.ScheduleAutoUpdate(0.01f);
    }
  }

  public float AutoUpdateStartDelay
  {
    get => this.m_AutoUpdateStartDelay;
    set
    {
      this.m_AutoUpdateStartDelay = value;
      this.ScheduleAutoUpdate(0.01f);
    }
  }

  public float AutoUpdateInterval
  {
    get => this.m_AutoUpdateInterval;
    set => this.m_AutoUpdateInterval = value;
  }

  public float AutoUpdateAmount
  {
    get => this.m_AutoUpdateAmount;
    set => this.m_AutoUpdateAmount = value;
  }

  public void Initialize(BeObject beObject)
  {
    this.m_GameObject = beObject.gameObject;
    this.m_StartValue = this.m_Value;
    this.ScheduleAutoUpdate(this.m_AutoUpdateStartDelay);
  }

  private void ScheduleAutoUpdate(float delay)
  {
    SchedulerBase.Cancel(this.m_AutoUpdateEvent);
    if ((this.m_AutoUpdateValueType != RTAttribute.AutoUpdateValue.Increase || (double) this.m_Value == (double) this.m_MaxValue) && (this.m_AutoUpdateValueType != RTAttribute.AutoUpdateValue.Decrease || (double) this.m_Value == (double) this.m_MinValue))
      return;
    this.m_AutoUpdateEvent = SchedulerBase.Schedule(delay, new Action(this.UpdateValue));
  }

  private void UpdateValue()
  {
    if (this.m_AutoUpdateValueType == RTAttribute.AutoUpdateValue.Increase)
    {
      this.m_Value = Mathf.Min(this.m_Value + this.m_AutoUpdateAmount, this.m_MaxValue);
      if ((double) this.m_Value < (double) this.m_MaxValue)
        this.m_AutoUpdateEvent = SchedulerBase.ScheduleFixed(this.m_AutoUpdateInterval, new Action(this.UpdateValue));
      else
        Opsive.Shared.Events.EventHandler.ExecuteEvent((object) this, "OnAttributeReachedDestinationValue");
    }
    else
    {
      this.m_Value = Mathf.Max(this.m_Value - this.m_AutoUpdateAmount, this.m_MinValue);
      if ((double) this.m_Value > (double) this.m_MinValue)
        this.m_AutoUpdateEvent = SchedulerBase.ScheduleFixed(this.m_AutoUpdateInterval, new Action(this.UpdateValue));
      else
        Opsive.Shared.Events.EventHandler.ExecuteEvent((object) this, "OnAttributeReachedDestinationValue");
    }
    Opsive.Shared.Events.EventHandler.ExecuteEvent<RTAttribute>((object) this.m_GameObject, "OnAttributeUpdateValue", this);
  }

  public bool IsValid(float valueChange)
  {
    return (double) this.m_Value + (double) valueChange > (double) this.m_MinValue;
  }

  public void CancelAutoUpdate() => SchedulerBase.Cancel(this.m_AutoUpdateEvent);

  public void ResetValue()
  {
    SchedulerBase.Cancel(this.m_AutoUpdateEvent);
    this.m_Value = this.m_StartValue;
    Opsive.Shared.Events.EventHandler.ExecuteEvent<RTAttribute>((object) this.m_GameObject, "OnAttributeUpdateValue", this);
  }

  public void StateChange() => this.ScheduleAutoUpdate(this.m_AutoUpdateStartDelay);

  ~RTAttribute() => SchedulerBase.Cancel(this.m_AutoUpdateEvent);

  public enum AutoUpdateValue
  {
    None,
    Decrease,
    Increase,
  }
}
