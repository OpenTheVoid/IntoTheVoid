// Decompiled with JetBrains decompiler
// Type: Opsive.UltimateCharacterController.Character.Identifiers.ThirdPersonObject
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using Opsive.UltimateCharacterController.StateSystem;
using Opsive.UltimateCharacterController.ThirdPersonController.Character;
using UnityEngine;

#nullable disable
namespace Opsive.UltimateCharacterController.Character.Identifiers;

public class ThirdPersonObject : StateBehavior
{
  [Tooltip("Should the object be forced visible even if it is in a first person view?")]
  [SerializeField]
  protected bool m_ForceVisible;
  [Tooltip("Should the object be visible when the character dies? This value will only be checked if the PerspectiveMonitor.ObjectDeathVisiblity is set to ThirdPersonObjectDetermined.")]
  [SerializeField]
  protected bool m_FirstPersonVisibleOnDeath;
  private PerspectiveMonitor m_PerspectiveMonitor;

  public bool ForceVisible
  {
    get => this.m_ForceVisible;
    set
    {
      if (this.m_ForceVisible == value)
        return;
      this.m_ForceVisible = value;
      this.m_PerspectiveMonitor?.UpdateThirdPersonMaterials(false);
    }
  }

  public bool FirstPersonVisibleOnDeath => this.m_FirstPersonVisibleOnDeath;

  private void Start()
  {
    this.m_PerspectiveMonitor = this.gameObject.GetComponentInParent<PerspectiveMonitor>();
  }
}
