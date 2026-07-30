// Decompiled with JetBrains decompiler
// Type: RootMotion.Demos.CharacterAnimationSimple
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using UnityEngine;

#nullable disable
namespace RootMotion.Demos;

[RequireComponent(typeof (Animator))]
public class CharacterAnimationSimple : CharacterAnimationBase
{
  public CharacterThirdPerson characterController;
  public float pivotOffset;
  public AnimationCurve moveSpeed;
  private Animator animator;

  protected override void Start()
  {
    base.Start();
    this.animator = this.GetComponentInChildren<Animator>();
  }

  public override Vector3 GetPivotPoint()
  {
    return (double) this.pivotOffset == 0.0 ? this.transform.position : this.transform.position + this.transform.forward * this.pivotOffset;
  }

  private void Update()
  {
    float num = this.moveSpeed.Evaluate(this.characterController.animState.moveDirection.z);
    this.animator.SetFloat("Speed", num);
    this.characterController.Move(this.characterController.transform.forward * Time.deltaTime * num, Quaternion.identity);
  }
}
