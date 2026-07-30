// Decompiled with JetBrains decompiler
// Type: RootMotion.Demos.CharacterAnimationThirdPerson
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using UnityEngine;

#nullable disable
namespace RootMotion.Demos;

[RequireComponent(typeof (Animator))]
public class CharacterAnimationThirdPerson : CharacterAnimationBase
{
  public CharacterThirdPerson characterController;
  [SerializeField]
  private float turnSensitivity = 0.2f;
  [SerializeField]
  private float turnSpeed = 5f;
  [SerializeField]
  private float runCycleLegOffset = 0.2f;
  [Range(0.1f, 3f)]
  [SerializeField]
  private float animSpeedMultiplier = 1f;
  protected Animator animator;
  private Vector3 lastForward;
  private const string groundedDirectional = "Grounded Directional";
  private const string groundedStrafe = "Grounded Strafe";
  private float deltaAngle;

  protected override void Start()
  {
    base.Start();
    this.animator = this.GetComponent<Animator>();
    this.lastForward = this.transform.forward;
  }

  public override Vector3 GetPivotPoint() => this.animator.pivotPosition;

  public override bool animationGrounded
  {
    get
    {
      return this.animator.GetCurrentAnimatorStateInfo(0).IsName("Grounded Directional") || this.animator.GetCurrentAnimatorStateInfo(0).IsName("Grounded Strafe");
    }
  }

  protected virtual void Update()
  {
    if ((double) Time.deltaTime == 0.0)
      return;
    this.animatePhysics = this.animator.updateMode == AnimatorUpdateMode.AnimatePhysics;
    if (this.characterController.animState.jump)
      this.animator.SetFloat("JumpLeg", ((double) Mathf.Repeat(this.animator.GetCurrentAnimatorStateInfo(0).normalizedTime + this.runCycleLegOffset, 1f) < 0.0 ? 1f : -1f) * this.characterController.animState.moveDirection.z);
    float num = -this.GetAngleFromForward(this.lastForward) - this.deltaAngle;
    this.deltaAngle = 0.0f;
    this.lastForward = this.transform.forward;
    float b = Mathf.Clamp(num * (this.turnSensitivity * 0.01f) / Time.deltaTime, -1f, 1f);
    this.animator.SetFloat("Turn", Mathf.Lerp(this.animator.GetFloat("Turn"), b, Time.deltaTime * this.turnSpeed));
    this.animator.SetFloat("Forward", this.characterController.animState.moveDirection.z);
    this.animator.SetFloat("Right", this.characterController.animState.moveDirection.x);
    this.animator.SetBool("Crouch", this.characterController.animState.crouch);
    this.animator.SetBool("OnGround", this.characterController.animState.onGround);
    this.animator.SetBool("IsStrafing", this.characterController.animState.isStrafing);
    if (!this.characterController.animState.onGround)
      this.animator.SetFloat("Jump", this.characterController.animState.yVelocity);
    if (this.characterController.doubleJumpEnabled)
      this.animator.SetBool("DoubleJump", this.characterController.animState.doubleJump);
    this.characterController.animState.doubleJump = false;
    if (this.characterController.animState.onGround && (double) this.characterController.animState.moveDirection.z > 0.0)
      this.animator.speed = this.animSpeedMultiplier;
    else
      this.animator.speed = 1f;
  }

  private void OnAnimatorMove()
  {
    Vector3 vector3 = this.animator.deltaRotation * Vector3.forward;
    this.deltaAngle += Mathf.Atan2(vector3.x, vector3.z) * 57.29578f;
    this.characterController.Move(this.animator.deltaPosition, this.animator.deltaRotation);
  }
}
