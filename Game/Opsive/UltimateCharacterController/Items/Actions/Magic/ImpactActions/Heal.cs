// Decompiled with JetBrains decompiler
// Type: Opsive.UltimateCharacterController.Items.Actions.Magic.ImpactActions.Heal
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using Opsive.UltimateCharacterController.Traits;
using UnityEngine;

#nullable disable
namespace Opsive.UltimateCharacterController.Items.Actions.Magic.ImpactActions;

public class Heal : ImpactAction
{
  [Tooltip("The amount that should be added to the Health component.")]
  [SerializeField]
  protected float m_Amount = 10f;
  [Tooltip("Should the subsequent Impact Actions be interrupted if the Health component doesn't exist?")]
  [SerializeField]
  protected bool m_InterruptImpactOnNullHealth = true;

  public float Amount
  {
    get => this.m_Amount;
    set => this.m_Amount = value;
  }

  public bool InterruptImpactOnNullHealth
  {
    get => this.m_InterruptImpactOnNullHealth;
    set => this.m_InterruptImpactOnNullHealth = value;
  }

  protected override void ImpactInternal(
    uint castID,
    GameObject source,
    GameObject target,
    RaycastHit hit)
  {
    Health component = target.GetComponent<Health>();
    if (!((Object) component == (Object) null) && component.Heal(this.m_Amount) || !this.m_InterruptImpactOnNullHealth)
      return;
    this.m_MagicItem.InterruptImpact();
  }
}
