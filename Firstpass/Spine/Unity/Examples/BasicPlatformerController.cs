// Decompiled with JetBrains decompiler
// Type: Spine.Unity.Examples.BasicPlatformerController
// Assembly: Assembly-CSharp-firstpass, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: CB63CE68-BE6B-4FA2-B734-3D1FD32F0277
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp-firstpass.dll

using UnityEngine;
using UnityEngine.Events;

#nullable disable
namespace Spine.Unity.Examples;

[RequireComponent(typeof (CharacterController))]
public class BasicPlatformerController : MonoBehaviour
{
  [Header("Components")]
  public CharacterController controller;
  [Header("Controls")]
  public string XAxis = "Horizontal";
  public string YAxis = "Vertical";
  public string JumpButton = "Jump";
  [Header("Moving")]
  public float walkSpeed = 1.5f;
  public float runSpeed = 7f;
  public float gravityScale = 6.6f;
  [Header("Jumping")]
  public float jumpSpeed = 25f;
  public float minimumJumpDuration = 0.5f;
  public float jumpInterruptFactor = 0.5f;
  public float forceCrouchVelocity = 25f;
  public float forceCrouchDuration = 0.5f;
  [Header("Animation")]
  public SkeletonAnimationHandleExample animationHandle;
  private Vector2 input;
  private Vector3 velocity;
  private float minimumJumpEndTime;
  private float forceCrouchEndTime;
  private bool wasGrounded;
  private BasicPlatformerController.CharacterState previousState;
  private BasicPlatformerController.CharacterState currentState;

  public event UnityAction OnJump;

  public event UnityAction OnLand;

  public event UnityAction OnHardLand;

  private void Update()
  {
    float deltaTime = Time.deltaTime;
    bool isGrounded = this.controller.isGrounded;
    int num1 = !this.wasGrounded & isGrounded ? 1 : 0;
    this.input.x = Input.GetAxis(this.XAxis);
    this.input.y = Input.GetAxis(this.YAxis);
    bool buttonUp = Input.GetButtonUp(this.JumpButton);
    bool buttonDown = Input.GetButtonDown(this.JumpButton);
    bool flag1 = isGrounded && (double) this.input.y < -0.5 || (double) this.forceCrouchEndTime > (double) Time.time;
    bool flag2 = false;
    bool flag3 = false;
    bool flag4 = false;
    if (num1 != 0 && -(double) this.velocity.y > (double) this.forceCrouchVelocity)
    {
      flag4 = true;
      flag1 = true;
      this.forceCrouchEndTime = Time.time + this.forceCrouchDuration;
    }
    if (!flag1)
    {
      if (isGrounded)
      {
        if (buttonDown)
          flag3 = true;
      }
      else
        flag2 = buttonUp && (double) Time.time < (double) this.minimumJumpEndTime;
    }
    Vector3 vector3 = Physics.gravity * this.gravityScale * deltaTime;
    if (flag3)
    {
      this.velocity.y = this.jumpSpeed;
      this.minimumJumpEndTime = Time.time + this.minimumJumpDuration;
    }
    else if (flag2 && (double) this.velocity.y > 0.0)
      this.velocity.y *= this.jumpInterruptFactor;
    this.velocity.x = 0.0f;
    if (!flag1 && (double) this.input.x != 0.0)
    {
      this.velocity.x = (double) Mathf.Abs(this.input.x) > 0.60000002384185791 ? this.runSpeed : this.walkSpeed;
      this.velocity.x *= Mathf.Sign(this.input.x);
    }
    if (!isGrounded)
    {
      if (this.wasGrounded)
      {
        if ((double) this.velocity.y < 0.0)
          this.velocity.y = 0.0f;
      }
      else
        this.velocity += vector3;
    }
    int num2 = (int) this.controller.Move(this.velocity * deltaTime);
    this.wasGrounded = isGrounded;
    this.currentState = !isGrounded ? ((double) this.velocity.y > 0.0 ? BasicPlatformerController.CharacterState.Rise : BasicPlatformerController.CharacterState.Fall) : (!flag1 ? ((double) this.input.x != 0.0 ? ((double) Mathf.Abs(this.input.x) > 0.60000002384185791 ? BasicPlatformerController.CharacterState.Run : BasicPlatformerController.CharacterState.Walk) : BasicPlatformerController.CharacterState.Idle) : BasicPlatformerController.CharacterState.Crouch);
    int num3 = this.previousState != this.currentState ? 1 : 0;
    this.previousState = this.currentState;
    if (num3 != 0)
      this.HandleStateChanged();
    if ((double) this.input.x != 0.0)
      this.animationHandle.SetFlip(this.input.x);
    if (flag3)
      this.OnJump();
    if (num1 == 0)
      return;
    if (flag4)
      this.OnHardLand();
    else
      this.OnLand();
  }

  private void HandleStateChanged()
  {
    string stateShortName = (string) null;
    switch (this.currentState)
    {
      case BasicPlatformerController.CharacterState.Idle:
        stateShortName = "idle";
        break;
      case BasicPlatformerController.CharacterState.Walk:
        stateShortName = "walk";
        break;
      case BasicPlatformerController.CharacterState.Run:
        stateShortName = "run";
        break;
      case BasicPlatformerController.CharacterState.Crouch:
        stateShortName = "crouch";
        break;
      case BasicPlatformerController.CharacterState.Rise:
        stateShortName = "rise";
        break;
      case BasicPlatformerController.CharacterState.Fall:
        stateShortName = "fall";
        break;
      case BasicPlatformerController.CharacterState.Attack:
        stateShortName = "attack";
        break;
    }
    this.animationHandle.PlayAnimationForState(stateShortName, 0);
  }

  public enum CharacterState
  {
    None,
    Idle,
    Walk,
    Run,
    Crouch,
    Rise,
    Fall,
    Attack,
  }
}
