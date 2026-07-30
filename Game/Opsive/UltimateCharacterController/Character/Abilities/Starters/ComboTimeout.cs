// Decompiled with JetBrains decompiler
// Type: Opsive.UltimateCharacterController.Character.Abilities.Starters.ComboTimeout
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using Opsive.UltimateCharacterController.Input;
using UnityEngine;

#nullable disable
namespace Opsive.UltimateCharacterController.Character.Abilities.Starters;

public class ComboTimeout : AbilityStarter
{
  [Tooltip("Specifies the combo that should be performed before the ability starts.")]
  [SerializeField]
  protected ComboTimeout.ComboInputElement[] m_ComboInputElements;
  private int m_CurrentComboElementIndex;
  private float m_LastComboElementTime = -1f;

  public ComboTimeout.ComboInputElement[] ComboInputElements
  {
    get => this.m_ComboInputElements;
    set => this.m_ComboInputElements = value;
  }

  public override bool CanInputStartAbility(PlayerInput playerInput)
  {
    ComboTimeout.ComboInputElement comboInputElement = this.m_ComboInputElements[this.m_CurrentComboElementIndex];
    if ((double) this.m_LastComboElementTime == -1.0 || (double) this.m_LastComboElementTime + (double) comboInputElement.Timeout >= (double) Time.time)
    {
      if (!comboInputElement.AxisInput && playerInput.GetButtonDown(comboInputElement.InputName) || comboInputElement.AxisInput && (double) Mathf.Abs(playerInput.GetAxisRaw(comboInputElement.InputName)) > 9.9999997473787516E-06)
      {
        if (this.m_CurrentComboElementIndex == this.m_ComboInputElements.Length - 1)
          return true;
        this.m_LastComboElementTime = Time.time;
        ++this.m_CurrentComboElementIndex;
      }
    }
    else
    {
      this.m_LastComboElementTime = -1f;
      this.m_CurrentComboElementIndex = 0;
    }
    return false;
  }

  public override void AbilityStarted()
  {
    base.AbilityStarted();
    this.m_LastComboElementTime = -1f;
    this.m_CurrentComboElementIndex = 0;
  }

  public struct ComboInputElement
  {
    [Tooltip("The name of the input that should be checked. This input name should be mapped to a button.")]
    [SerializeField]
    private string m_InputName;
    [Tooltip("Should the axis be checked? If false then a button down will be checked.")]
    [SerializeField]
    private bool m_AxisInput;
    [Tooltip("The amount of time the current input can be performed in. The first element does not use the timeout value.")]
    [SerializeField]
    private float m_Timeout;

    public string InputName
    {
      get => this.m_InputName;
      set => this.m_InputName = value;
    }

    public bool AxisInput
    {
      get => this.m_AxisInput;
      set => this.m_AxisInput = value;
    }

    public float Timeout
    {
      get => this.m_Timeout;
      set => this.m_Timeout = value;
    }
  }
}
