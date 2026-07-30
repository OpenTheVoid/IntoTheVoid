// Decompiled with JetBrains decompiler
// Type: Opsive.UltimateCharacterController.Traits.DirectionalConstantForce
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using UnityEngine;

#nullable disable
namespace Opsive.UltimateCharacterController.Traits;

[RequireComponent(typeof (ConstantForce))]
public class DirectionalConstantForce : MonoBehaviour
{
  [Tooltip("The normalized direction of the constant force.")]
  [SerializeField]
  protected Vector3 m_Direction = new Vector3(0.0f, -1f, 0.0f);
  [Tooltip("The magnitude of the starting constant force.")]
  [SerializeField]
  protected float m_StartMagnitude = 1f;
  [Tooltip("The amount of magnitude to add each frame.")]
  [SerializeField]
  protected float m_FrameMagnitudeAddition = 0.2f;
  private float m_Magnitude;
  private ConstantForce m_ConstantForce;

  public Vector3 Direction
  {
    get => this.m_Direction;
    set
    {
      this.m_Direction = value;
      this.m_ConstantForce.force = this.m_Direction * this.m_StartMagnitude;
    }
  }

  public float Magnitude
  {
    get => this.m_StartMagnitude;
    set
    {
      this.m_StartMagnitude = value;
      this.m_ConstantForce.force = this.m_Direction * this.m_StartMagnitude;
    }
  }

  private void Awake() => this.m_ConstantForce = this.GetComponent<ConstantForce>();

  private void OnEnable()
  {
    this.m_Magnitude = this.m_StartMagnitude;
    if ((double) this.m_FrameMagnitudeAddition != 0.0)
      return;
    this.enabled = false;
  }

  private void Update()
  {
    this.m_ConstantForce.force = this.m_Direction * this.m_Magnitude;
    this.m_Magnitude += this.m_FrameMagnitudeAddition;
  }
}
