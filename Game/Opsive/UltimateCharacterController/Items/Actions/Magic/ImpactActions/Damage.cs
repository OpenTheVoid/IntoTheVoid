// Decompiled with JetBrains decompiler
// Type: Opsive.UltimateCharacterController.Items.Actions.Magic.ImpactActions.Damage
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using Opsive.UltimateCharacterController.Traits;
using UnityEngine;

#nullable disable
namespace Opsive.UltimateCharacterController.Items.Actions.Magic.ImpactActions;

public class Damage : ImpactAction
{
  [Tooltip("The damage amount.")]
  [SerializeField]
  protected float m_Amount = 10f;
  [Tooltip("The magnitude of the force that is applied to the object.")]
  [SerializeField]
  protected float m_ForceMagnitude;
  [Tooltip("The number of frames to add the force to.")]
  [SerializeField]
  protected int m_ForceFrames = 1;
  [Tooltip("Should the subsequent Impact Actions be interrupted if the Health component doesn't exist?")]
  [SerializeField]
  protected bool m_InterruptImpactOnNullHealth = true;

  public float Amount
  {
    get => this.m_Amount;
    set => this.m_Amount = value;
  }

  public float ForceMagnitude
  {
    get => this.m_ForceMagnitude;
    set => this.m_ForceMagnitude = value;
  }

  public int ForceFrames
  {
    get => this.m_ForceFrames;
    set => this.m_ForceFrames = value;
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
    if ((Object) component == (Object) null || !component.IsAlive())
    {
      if (!this.m_InterruptImpactOnNullHealth)
        return;
      this.m_MagicItem.InterruptImpact();
    }
    else
      component.Damage(this.m_Amount, source.transform.position, source.transform.position - target.transform.position, this.m_ForceMagnitude, this.m_ForceFrames, 0.0f, source);
  }
}
