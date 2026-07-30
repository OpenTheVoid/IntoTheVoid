// Decompiled with JetBrains decompiler
// Type: Opsive.UltimateCharacterController.UI.AttributeMonitor
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using Opsive.Shared.Events;
using System;
using TPS.RunTime;
using TPSData;
using UnityEngine;
using UnityEngine.UI;



#nullable disable
namespace Opsive.UltimateCharacterController.UI;

public class AttributeMonitor : CharacterMonitor
{
  [Tooltip("The AttributeManager that contains the attribute. If null the character's Attribute Manager will be used.")]
  [SerializeField]
  protected RTAttributeManager m_AttributeManager;
  [Tooltip("The name of the attribute that the UI should monitor.")]
  [SerializeField]
  protected AttributeType eType = AttributeType.CurHp;
  [Tooltip("A reference used to the slider used to show the attribute value.")]
  [SerializeField]
  protected Slider m_Slider;
  [SerializeField]
  protected Text m_CurValue;
  [SerializeField]
  protected Text m_MaxValue;
  private RTAttribute m_Attribute;

  protected override void Awake()
  {
    if ((UnityEngine.Object) this.m_Slider == (UnityEngine.Object) null)
      this.m_Slider = this.GetComponent<Slider>();
    if (this.m_AttributeManager != null && (UnityEngine.Object) this.m_Character != (UnityEngine.Object) null)
      Opsive.Shared.Events.EventHandler.RegisterEvent<RTAttribute>((object) this.m_Character.gameObject, "OnAttributeUpdateValue", new Action<RTAttribute>(this.OnUpdateValue));
    if ((UnityEngine.Object) this.m_Slider != (UnityEngine.Object) null)
      base.Awake();
    else
      this.enabled = false;
  }

  public void AttachCharacter(GameObject character) => this.OnAttachCharacter(character);

  protected override void OnAttachCharacter(GameObject character)
  {
    if ((UnityEngine.Object) character == (UnityEngine.Object) null && (UnityEngine.Object) this.m_Character != (UnityEngine.Object) null)
    {
      Opsive.Shared.Events.EventHandler.UnregisterEvent<RTAttribute>((object) this.m_Character.gameObject, "OnAttributeUpdateValue", new Action<RTAttribute>(this.OnUpdateValue));
      this.m_AttributeManager = (RTAttributeManager) null;
    }
    this.m_AttributeManager = (RTAttributeManager) null;
    if ((UnityEngine.Object) this.m_Character != (UnityEngine.Object) null && this.m_AttributeManager != null && (UnityEngine.Object) this.m_Character.gameObject == (UnityEngine.Object) character)
    {
      Opsive.Shared.Events.EventHandler.UnregisterEvent<RTAttribute>((object) this.m_Character, "OnAttributeUpdateValue", new Action<RTAttribute>(this.OnUpdateValue));
      this.m_AttributeManager = (RTAttributeManager) null;
    }
    base.OnAttachCharacter(character);
    if ((UnityEngine.Object) this.m_Character == (UnityEngine.Object) null)
      return;
    if (this.m_AttributeManager == null)
      Opsive.Shared.Events.EventHandler.RegisterEvent<RTAttribute>((object) this.m_Character, "OnAttributeUpdateValue", new Action<RTAttribute>(this.OnUpdateValue));
    if (this.m_AttributeManager == null)
    {
      this.enabled = false;
      this.gameObject.SetActive(false);
    }
    else
    {
      this.m_Attribute = this.m_AttributeManager.GetAttribute((int) this.eType);
      if (this.m_Attribute == null)
      {
        this.enabled = false;
        this.gameObject.SetActive(false);
      }
      else
      {
        this.enabled = true;
        this.m_Slider.value = (float) (((double) this.m_Attribute.Value - (double) this.m_Attribute.MinValue) / ((double) this.m_Attribute.MaxValue - (double) this.m_Attribute.MinValue));
        Text curValue = this.m_CurValue;
        float maxValue1 = this.m_Attribute.Value;
        string str1 = maxValue1.ToString("F0");
        curValue.text = str1;
        Text maxValue2 = this.m_MaxValue;
        maxValue1 = this.m_Attribute.MaxValue;
        string str2 = maxValue1.ToString("F0");
        maxValue2.text = str2;
      }
    }
  }

  private void OnUpdateValue(RTAttribute attribute)
  {
    if (attribute != this.m_Attribute || (UnityEngine.Object) this == (UnityEngine.Object) null)
      return;
    this.m_CurValue.text = this.m_Attribute.Value.ToString("F0");
    this.m_MaxValue.text = this.m_Attribute.MaxValue.ToString("F0");
    this.m_Slider.value = (float) (((double) this.m_Attribute.Value - (double) this.m_Attribute.MinValue) / ((double) this.m_Attribute.MaxValue - (double) this.m_Attribute.MinValue));
  }

  protected override void OnDestroy()
  {
    base.OnDestroy();
    if (this.m_AttributeManager == null || !((UnityEngine.Object) this.m_Character != (UnityEngine.Object) null))
      return;
    Opsive.Shared.Events.EventHandler.UnregisterEvent<RTAttribute>((object) this.m_Character.gameObject, "OnAttributeUpdateValue", new Action<RTAttribute>(this.OnUpdateValue));
  }

  protected override bool CanShowUI() => base.CanShowUI() && this.m_Attribute != null;
}
