// Decompiled with JetBrains decompiler
// Type: Opsive.UltimateCharacterController.Traits.RigidbodyImpulse
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using Opsive.UltimateCharacterController.Utility;
using UnityEngine;

#nullable disable
namespace Opsive.UltimateCharacterController.Traits;

public class RigidbodyImpulse : MonoBehaviour
{
  [Tooltip("Should the force be applied in the local space?")]
  [SerializeField]
  protected bool m_LocalForce = true;
  [Tooltip("The force to apply to the Rigidbody.")]
  [SerializeField]
  protected MinMaxVector3 m_Force = new MinMaxVector3(new Vector3(0.0f, 5f, 0.0f), new Vector3(0.0f, 5f, 0.0f));
  [Tooltip("Should the torque be applied in the local space?")]
  [SerializeField]
  protected bool m_LocalTorque = true;
  [Tooltip("The torque to apply to the Rigidbody.")]
  [SerializeField]
  protected MinMaxVector3 m_Torque;
  private Rigidbody m_Rigidbody;

  private void Awake() => this.m_Rigidbody = this.GetComponent<Rigidbody>();

  private void OnEnable()
  {
    if (this.m_LocalForce)
      this.m_Rigidbody.AddRelativeForce(this.m_Force.RandomValue, ForceMode.Impulse);
    else
      this.m_Rigidbody.AddForce(this.m_Force.RandomValue, ForceMode.Impulse);
    if (this.m_LocalTorque)
      this.m_Rigidbody.AddRelativeTorque(this.m_Torque.RandomValue);
    else
      this.m_Rigidbody.AddTorque(this.m_Torque.RandomValue);
  }
}
