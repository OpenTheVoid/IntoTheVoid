// Decompiled with JetBrains decompiler
// Type: RootMotion.Demos.AnimatorController3rdPerson
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using UnityEngine;

#nullable disable
namespace RootMotion.Demos;

[RequireComponent(typeof (Animator))]
public class AnimatorController3rdPerson : MonoBehaviour
{
  public float rotateSpeed = 7f;
  public float blendSpeed = 10f;
  public float maxAngle = 90f;
  public float moveSpeed = 1.5f;
  public float rootMotionWeight;
  protected Animator animator;
  protected Vector3 moveBlend;
  protected Vector3 moveInput;
  protected Vector3 velocity;

  protected virtual void Start() => this.animator = this.GetComponent<Animator>();

  private void OnAnimatorMove()
  {
    this.velocity = Vector3.Lerp(this.velocity, this.transform.rotation * Vector3.ClampMagnitude(this.moveInput, 1f) * this.moveSpeed, Time.deltaTime * this.blendSpeed);
    this.transform.position += Vector3.Lerp(this.velocity * Time.deltaTime, this.animator.deltaPosition, this.rootMotionWeight);
  }

  public virtual void Move(
    Vector3 moveInput,
    bool isMoving,
    Vector3 faceDirection,
    Vector3 aimTarget)
  {
    this.moveInput = moveInput;
    Vector3 vector3 = this.transform.InverseTransformDirection(faceDirection);
    float num1 = Mathf.Atan2(vector3.x, vector3.z) * 57.29578f;
    float num2 = num1 * Time.deltaTime * this.rotateSpeed;
    if ((double) num1 > (double) this.maxAngle)
      num2 = Mathf.Clamp(num2, num1 - this.maxAngle, num2);
    if ((double) num1 < -(double) this.maxAngle)
      num2 = Mathf.Clamp(num2, num2, num1 + this.maxAngle);
    this.transform.Rotate(Vector3.up, num2);
    this.moveBlend = Vector3.Lerp(this.moveBlend, moveInput, Time.deltaTime * this.blendSpeed);
    this.animator.SetFloat("X", this.moveBlend.x);
    this.animator.SetFloat("Z", this.moveBlend.z);
    this.animator.SetBool("IsMoving", isMoving);
  }
}
