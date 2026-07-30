// Decompiled with JetBrains decompiler
// Type: Opsive.UltimateCharacterController.Items.Actions.Magic.ImpactActions.AddForce
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using UnityEngine;

#nullable disable
namespace Opsive.UltimateCharacterController.Items.Actions.Magic.ImpactActions;

public class AddForce : ImpactAction
{
  [Tooltip("The amount of force that should be added to the impact object.")]
  [SerializeField]
  protected Vector3 m_Amount;
  [Tooltip("Specifies how to apply the force.")]
  [SerializeField]
  protected ForceMode m_Mode;
  [Tooltip("Should the force be applied at the impact position?")]
  [SerializeField]
  protected bool m_AddForceAtPosition;

  public Vector3 Amount
  {
    get => this.m_Amount;
    set => this.m_Amount = value;
  }

  public ForceMode Mode
  {
    get => this.m_Mode;
    set => this.m_Mode = value;
  }

  public bool AddForceAtPosition
  {
    get => this.m_AddForceAtPosition;
    set => this.m_AddForceAtPosition = value;
  }

  protected override void ImpactInternal(
    uint castID,
    GameObject source,
    GameObject target,
    RaycastHit hit)
  {
    Rigidbody component = target.GetComponent<Rigidbody>();
    if ((Object) component == (Object) null)
      return;
    Vector3 force = source.transform.TransformDirection(this.m_Amount);
    if (this.m_AddForceAtPosition)
      component.AddForceAtPosition(force, hit.point, this.m_Mode);
    else
      component.AddForce(force, this.m_Mode);
  }
}
