// Decompiled with JetBrains decompiler
// Type: Opsive.UltimateCharacterController.Traits.AttributeModifier
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using Opsive.Shared.Events;
using Opsive.Shared.Game;
using Opsive.Shared.Utility;
using System;
using UnityEngine;



#nullable disable
namespace Opsive.UltimateCharacterController.Traits;

[Serializable]
public class AttributeModifier
{
  [Tooltip("The name of the attribute.")]
  [SerializeField]
  protected string m_AttributeName;
  [Tooltip("Specifies the amount to change the attribute by when the modifier is enabled.")]
  [SerializeField]
  protected float m_ValueChange;
  [Tooltip("Should a new update value be set?")]
  [SerializeField]
  protected bool m_ChangeUpdateValue;
  [Tooltip("Describes how the attribute should update the value.")]
  [SerializeField]
  protected Attribute.AutoUpdateValue m_AutoUpdateValueType;
  [Tooltip("The amount of time between a value change and when the auto updater should start.")]
  [SerializeField]
  protected float m_AutoUpdateStartDelay = 1f;
  [Tooltip("The amount of time to wait in between auto update loops.")]
  [SerializeField]
  protected float m_AutoUpdateInterval = 0.1f;
  [Tooltip("The amount to change the value with each auto update.")]
  [SerializeField]
  protected float m_AutoUpdateAmount = 0.2f;
  [Tooltip("The duration that the auto update lasts for. Set to a positive value to enable.")]
  [SerializeField]
  protected float m_AutoUpdateDuration = -1f;
  private Attribute m_Attribute;
  private bool m_AutoUpdating;
  private Attribute.AutoUpdateValue m_StoredAutoUpdateValueType;
  private float m_StoredAutoUpdateStartDelay;
  private float m_StoredAutoUpdateInterval;
  private float m_StoredAutoUpdateAmount;
  private ScheduledEventBase m_DisableAutoUpdateEvent;

  [@NonSerialized]
  public string AttributeName
  {
    get => this.m_AttributeName;
    set => this.m_AttributeName = value;
  }

  [@NonSerialized]
  public float ValueChange
  {
    get => this.m_ValueChange;
    set => this.m_ValueChange = value;
  }

  [@NonSerialized]
  public bool ChangeUpdateValue
  {
    get => this.m_ChangeUpdateValue;
    set => this.m_ChangeUpdateValue = value;
  }

  [@NonSerialized]
  public Attribute.AutoUpdateValue AutoUpdateValueType
  {
    get => this.m_AutoUpdateValueType;
    set => this.m_AutoUpdateValueType = value;
  }

  [@NonSerialized]
  public float AutoUpdateStartDelay
  {
    get => this.m_AutoUpdateStartDelay;
    set => this.m_AutoUpdateStartDelay = value;
  }

  [@NonSerialized]
  public float AutoUpdateInterval
  {
    get => this.m_AutoUpdateInterval;
    set => this.m_AutoUpdateInterval = value;
  }

  [@NonSerialized]
  public float AutoUpdateAmount
  {
    get => this.m_AutoUpdateAmount;
    set => this.m_AutoUpdateAmount = value;
  }

  [@NonSerialized]
  public float AutoUpdateDuration
  {
    get => this.m_AutoUpdateDuration;
    set => this.m_AutoUpdateDuration = value;
  }

  public Attribute Attribute => this.m_Attribute;

  public bool AutoUpdating => this.m_AutoUpdating;

  public AttributeModifier()
  {
  }

  public AttributeModifier(
    string name,
    float valueChange,
    Attribute.AutoUpdateValue autoUpdateValueType)
  {
    this.m_AttributeName = name;
    this.m_ValueChange = valueChange;
    this.m_AutoUpdateValueType = autoUpdateValueType;
    if (this.m_AutoUpdateValueType == Attribute.AutoUpdateValue.None)
      return;
    this.m_ChangeUpdateValue = true;
  }

  public bool Initialize(GameObject gameObject)
  {
    if (string.IsNullOrEmpty(this.m_AttributeName))
      return false;
    AttributeManager cachedComponent = GameObjectExtensions.GetCachedComponent<AttributeManager>(gameObject);
    if ((UnityEngine.Object) cachedComponent == (UnityEngine.Object) null)
      return false;
    this.m_Attribute = cachedComponent.GetAttribute(this.m_AttributeName);
    return this.m_Attribute != null;
  }

  public bool Initialize(AttributeModifier other, AttributeManager attributeManager)
  {
    if (string.IsNullOrEmpty(other.AttributeName) || (UnityEngine.Object) attributeManager == (UnityEngine.Object) null)
      return false;
    this.m_AttributeName = other.AttributeName;
    this.m_ValueChange = other.ValueChange;
    this.m_ChangeUpdateValue = other.ChangeUpdateValue;
    this.m_AutoUpdateValueType = other.AutoUpdateValueType;
    this.m_AutoUpdateStartDelay = other.AutoUpdateStartDelay;
    this.m_AutoUpdateInterval = other.m_AutoUpdateInterval;
    this.m_AutoUpdateAmount = other.AutoUpdateAmount;
    this.m_AutoUpdateDuration = other.AutoUpdateDuration;
    this.m_Attribute = attributeManager.GetAttribute(this.m_AttributeName);
    return this.m_Attribute != null;
  }

  public bool IsValid() => this.m_Attribute == null || this.m_Attribute.IsValid(this.m_ValueChange);

  public void EnableModifier(bool enable)
  {
    if (this.m_Attribute == null)
      return;
    if (enable && (double) this.m_ValueChange != 0.0)
      this.m_Attribute.Value += this.m_ValueChange;
    if (!this.m_ChangeUpdateValue || this.m_AutoUpdating == enable)
      return;
    this.m_AutoUpdating = enable;
    if (enable)
    {
      this.m_StoredAutoUpdateAmount = this.m_Attribute.AutoUpdateAmount;
      this.m_StoredAutoUpdateInterval = this.m_Attribute.AutoUpdateInterval;
      this.m_StoredAutoUpdateStartDelay = this.m_Attribute.AutoUpdateStartDelay;
      this.m_StoredAutoUpdateValueType = this.m_Attribute.AutoUpdateValueType;
      this.m_Attribute.AutoUpdateAmount = this.m_AutoUpdateAmount;
      this.m_Attribute.AutoUpdateInterval = this.m_AutoUpdateInterval;
      this.m_Attribute.AutoUpdateStartDelay = this.m_AutoUpdateStartDelay;
      this.m_Attribute.AutoUpdateValueType = this.m_AutoUpdateValueType;
      if ((double) this.m_AutoUpdateDuration > 0.0)
        this.m_DisableAutoUpdateEvent = SchedulerBase.Schedule<bool>(this.m_AutoUpdateDuration, new Action<bool>(this.EnableModifier), false);
    }
    else
    {
      this.m_Attribute.AutoUpdateAmount = this.m_StoredAutoUpdateAmount;
      this.m_Attribute.AutoUpdateInterval = this.m_StoredAutoUpdateInterval;
      this.m_Attribute.AutoUpdateStartDelay = this.m_StoredAutoUpdateStartDelay;
      this.m_Attribute.AutoUpdateValueType = this.m_StoredAutoUpdateValueType;
      if (this.m_DisableAutoUpdateEvent != null)
      {
        SchedulerBase.Cancel(this.m_DisableAutoUpdateEvent);
        this.m_DisableAutoUpdateEvent = (ScheduledEventBase) null;
      }
    }
    Opsive.Shared.Events.EventHandler.ExecuteEvent<AttributeModifier, bool>((object) this, "OnAttributeModifierAutoUpdateEnabled", this, enable);
  }
}
