// Decompiled with JetBrains decompiler
// Type: Opsive.UltimateCharacterController.Items.Actions.Magic.ImpactActions.AddTorque
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using UnityEngine;

#nullable disable
namespace Opsive.UltimateCharacterController.Items.Actions.Magic.ImpactActions;

public class AddTorque : ImpactAction
{
  [Tooltip("The amount of torque that should be added to the impact object.")]
  [SerializeField]
  protected Vector3 m_Amount;
  [Tooltip("Specifies how to apply the torque.")]
  [SerializeField]
  protected ForceMode m_Mode;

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

  protected override void ImpactInternal(
    uint castID,
    GameObject source,
    GameObject target,
    RaycastHit hit)
  {
    Rigidbody component = target.GetComponent<Rigidbody>();
    if ((Object) component == (Object) null)
      return;
    component.AddTorque(this.m_Amount, this.m_Mode);
  }
}
