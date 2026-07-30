// Decompiled with JetBrains decompiler
// Type: Opsive.UltimateCharacterController.UI.AttributeMonitor_Text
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

public class AttributeMonitor_Text : CharacterMonitor
{
  [Tooltip("The AttributeManager that contains the attribute. If null the character's Attribute Manager will be used.")]
  protected RTAttributeManager m_AttributeManager;
  [Tooltip("The name of the attribute that the UI should monitor.")]
  [SerializeField]
  protected AttributeType m_AttributeType = AttributeType.CurHp;
  [Tooltip("A reference used to the slider used to show the attribute value.")]
  [SerializeField]
  protected Text m_Text;
  private RTAttribute m_Attribute;

  protected override void Awake()
  {
    if ((UnityEngine.Object) this.m_Text == (UnityEngine.Object) null)
      this.m_Text = this.GetComponent<Text>();
    if (this.m_AttributeManager != null)
      Opsive.Shared.Events.EventHandler.RegisterEvent<RTAttribute>((object) this.Character.gameObject, "OnAttributeUpdateValue", new Action<RTAttribute>(this.OnUpdateValue));
    if ((UnityEngine.Object) this.m_Text != (UnityEngine.Object) null)
      base.Awake();
    else
      this.enabled = false;
  }

  protected override void OnAttachCharacter(GameObject character)
  {
    if ((UnityEngine.Object) this.m_Character != (UnityEngine.Object) null && this.m_AttributeManager != null && (UnityEngine.Object) this.Character.gameObject == (UnityEngine.Object) character)
    {
      Opsive.Shared.Events.EventHandler.UnregisterEvent<RTAttribute>((object) this.Character.gameObject, "OnAttributeUpdateValue", new Action<RTAttribute>(this.OnUpdateValue));
      this.m_AttributeManager = (RTAttributeManager) null;
    }
    base.OnAttachCharacter(character);
    if ((UnityEngine.Object) this.m_Character == (UnityEngine.Object) null)
      return;
    if (this.m_AttributeManager == null)
      Opsive.Shared.Events.EventHandler.RegisterEvent<RTAttribute>((object) this.Character.gameObject, "OnAttributeUpdateValue", new Action<RTAttribute>(this.OnUpdateValue));
    if (this.m_AttributeManager == null)
    {
      this.enabled = false;
      this.gameObject.SetActive(false);
    }
    else
    {
      this.m_Attribute = this.m_AttributeManager.GetAttribute((int) this.m_AttributeType);
      if (this.m_Attribute == null)
      {
        this.enabled = false;
        this.gameObject.SetActive(false);
      }
      else
      {
        this.enabled = true;
        this.m_Text.text = this.m_Attribute.Value.ToString("F0");
      }
    }
  }

  private void OnUpdateValue(RTAttribute attribute)
  {
    if (attribute != this.m_Attribute || (UnityEngine.Object) this == (UnityEngine.Object) null)
      return;
    this.m_Text.text = this.m_Attribute.Value.ToString("F0");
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
