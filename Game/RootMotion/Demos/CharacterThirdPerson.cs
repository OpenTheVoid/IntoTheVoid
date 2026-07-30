// Decompiled with JetBrains decompiler
// Type: RootMotion.Demos.CharacterThirdPerson
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System;
using System.Collections;
using UnityEngine;

#nullable disable
namespace RootMotion.Demos;

public class CharacterThirdPerson : CharacterBase
{
  [Header("References")]
  public CharacterAnimationBase characterAnimation;
  public UserControlThirdPerson userControl;
  public CameraController cam;
  [Header("Movement")]
  public CharacterThirdPerson.MoveMode moveMode;
  public bool smoothPhysics = true;
  public float smoothAccelerationTime = 0.2f;
  public float linearAccelerationSpeed = 3f;
  public float platformFriction = 7f;
  public float groundStickyEffect = 4f;
  public float maxVerticalVelocityOnGround = 3f;
  public float velocityToGroundTangentWeight;
  [Header("Rotation")]
  public bool lookInCameraDirection;
  public float turnSpeed = 5f;
  public float stationaryTurnSpeedMlp = 1f;
  [Header("Jumping and Falling")]
  public bool smoothJump = true;
  public float airSpeed = 6f;
  public float airControl = 2f;
  public float jumpPower = 12f;
  public float jumpRepeatDelayTime;
  public bool doubleJumpEnabled;
  public float doubleJumpPowerMlp = 1f;
  [Header("Wall Running")]
  public LayerMask wallRunLayers;
  public float wallRunMaxLength = 1f;
  public float wallRunMinMoveMag = 0.6f;
  public float wallRunMinVelocityY = -1f;
  public float wallRunRotationSpeed = 1.5f;
  public float wallRunMaxRotationAngle = 70f;
  public float wallRunWeightSpeed = 5f;
  [Header("Crouching")]
  public float crouchCapsuleScaleMlp = 0.6f;
  public CharacterThirdPerson.AnimState animState;
  protected Vector3 moveDirection;
  private Animator animator;
  private Vector3 normal;
  private Vector3 platformVelocity;
  private Vector3 platformAngularVelocity;
  private RaycastHit hit;
  private float jumpLeg;
  private float jumpEndTime;
  private float forwardMlp;
  private float groundDistance;
  private float lastAirTime;
  private float stickyForce;
  private Vector3 wallNormal = Vector3.up;
  private Vector3 moveDirectionVelocity;
  private float wallRunWeight;
  private float lastWallRunWeight;
  private Vector3 fixedDeltaPosition;
  private Quaternion fixedDeltaRotation = Quaternion.identity;
  private bool fixedFrame;
  private float wallRunEndTime;
  private Vector3 gravity;
  private Vector3 verticalVelocity;
  private float velocityY;
  private bool doubleJumped;
  private bool jumpReleased;

  public bool onGround { get; private set; }

  protected override void Start()
  {
    base.Start();
    this.animator = this.GetComponent<Animator>();
    if ((UnityEngine.Object) this.animator == (UnityEngine.Object) null)
      this.animator = this.characterAnimation.GetComponent<Animator>();
    this.wallNormal = -this.gravity.normalized;
    this.onGround = true;
    this.animState.onGround = true;
    if (!((UnityEngine.Object) this.cam != (UnityEngine.Object) null))
      return;
    this.cam.enabled = false;
  }

  private void OnAnimatorMove()
  {
    this.Move(this.animator.deltaPosition, this.animator.deltaRotation);
  }

  public override void Move(Vector3 deltaPosition, Quaternion deltaRotation)
  {
    this.fixedDeltaPosition += deltaPosition;
    this.fixedDeltaRotation *= deltaRotation;
  }

  private void FixedUpdate()
  {
    this.gravity = this.GetGravity();
    this.verticalVelocity = V3Tools.ExtractVertical(this.r.velocity, this.gravity, 1f);
    this.velocityY = this.verticalVelocity.magnitude;
    if ((double) Vector3.Dot(this.verticalVelocity, this.gravity) > 0.0)
      this.velocityY = -this.velocityY;
    this.r.interpolation = this.smoothPhysics ? RigidbodyInterpolation.Interpolate : RigidbodyInterpolation.None;
    this.characterAnimation.smoothFollow = this.smoothPhysics;
    this.MoveFixed(this.fixedDeltaPosition);
    this.fixedDeltaPosition = Vector3.zero;
    this.r.MoveRotation(this.transform.rotation * this.fixedDeltaRotation);
    this.fixedDeltaRotation = Quaternion.identity;
    this.Rotate();
    this.GroundCheck();
    if (this.userControl.state.move == Vector3.zero && (double) this.groundDistance < (double) this.airborneThreshold * 0.5)
      this.HighFriction();
    else
      this.ZeroFriction();
    bool flag = this.onGround && this.userControl.state.move == Vector3.zero && (double) this.r.velocity.magnitude < 0.5 && (double) this.groundDistance < (double) this.airborneThreshold * 0.5;
    if ((UnityEngine.Object) this.gravityTarget != (UnityEngine.Object) null)
    {
      this.r.useGravity = false;
      if (!flag)
        this.r.AddForce(this.gravity);
    }
    if (flag)
    {
      this.r.useGravity = false;
      this.r.velocity = Vector3.zero;
    }
    else if ((UnityEngine.Object) this.gravityTarget == (UnityEngine.Object) null)
      this.r.useGravity = true;
    if (this.onGround)
    {
      this.animState.jump = this.Jump();
      this.jumpReleased = false;
      this.doubleJumped = false;
    }
    else
    {
      if (!this.userControl.state.jump)
        this.jumpReleased = true;
      if (this.jumpReleased && this.userControl.state.jump && !this.doubleJumped && this.doubleJumpEnabled)
      {
        this.jumpEndTime = Time.time + 0.1f;
        this.animState.doubleJump = true;
        this.r.velocity = this.userControl.state.move * this.airSpeed;
        this.r.velocity += this.transform.up * this.jumpPower * this.doubleJumpPowerMlp;
        this.doubleJumped = true;
      }
    }
    this.ScaleCapsule(this.userControl.state.crouch ? this.crouchCapsuleScaleMlp : 1f);
    this.fixedFrame = true;
  }

  protected virtual void Update()
  {
    this.animState.onGround = this.onGround;
    this.animState.moveDirection = this.GetMoveDirection();
    this.animState.yVelocity = Mathf.Lerp(this.animState.yVelocity, this.velocityY, Time.deltaTime * 10f);
    this.animState.crouch = this.userControl.state.crouch;
    this.animState.isStrafing = this.moveMode == CharacterThirdPerson.MoveMode.Strafe;
  }

  protected virtual void LateUpdate()
  {
    if ((UnityEngine.Object) this.cam == (UnityEngine.Object) null)
      return;
    this.cam.UpdateInput();
    if (!this.fixedFrame && this.r.interpolation == RigidbodyInterpolation.None)
      return;
    this.cam.UpdateTransform(this.r.interpolation == RigidbodyInterpolation.None ? Time.fixedDeltaTime : Time.deltaTime);
    this.fixedFrame = false;
  }

  private void MoveFixed(Vector3 deltaPosition)
  {
    this.WallRun();
    Vector3 v = deltaPosition / Time.deltaTime + V3Tools.ExtractHorizontal(this.platformVelocity, this.gravity, 1f);
    if (this.onGround)
    {
      if ((double) this.velocityToGroundTangentWeight > 0.0)
        v = Quaternion.Lerp(Quaternion.identity, Quaternion.FromToRotation(this.transform.up, this.normal), this.velocityToGroundTangentWeight) * v;
    }
    else
      v = Vector3.Lerp(this.r.velocity, V3Tools.ExtractHorizontal(this.userControl.state.move * this.airSpeed, this.gravity, 1f), Time.deltaTime * this.airControl);
    if (this.onGround && (double) Time.time > (double) this.jumpEndTime)
      this.r.velocity = this.r.velocity - this.transform.up * this.stickyForce * Time.deltaTime;
    Vector3 vector3 = V3Tools.ExtractVertical(this.r.velocity, this.gravity, 1f);
    Vector3 horizontal = V3Tools.ExtractHorizontal(v, this.gravity, 1f);
    if (this.onGround && (double) Vector3.Dot(vector3, this.gravity) < 0.0)
      vector3 = Vector3.ClampMagnitude(vector3, this.maxVerticalVelocityOnGround);
    this.r.velocity = horizontal + vector3;
    this.forwardMlp = 1f;
  }

  private void WallRun()
  {
    bool flag = this.CanWallRun();
    if ((double) this.wallRunWeight > 0.0 && !flag)
      this.wallRunEndTime = Time.time;
    if ((double) Time.time < (double) this.wallRunEndTime + 0.5)
      flag = false;
    this.wallRunWeight = Mathf.MoveTowards(this.wallRunWeight, flag ? 1f : 0.0f, Time.deltaTime * this.wallRunWeightSpeed);
    if ((double) this.wallRunWeight <= 0.0 && (double) this.lastWallRunWeight > 0.0)
    {
      this.transform.rotation = Quaternion.LookRotation(V3Tools.ExtractHorizontal(this.transform.forward, this.gravity, 1f), -this.gravity);
      this.wallNormal = -this.gravity.normalized;
    }
    this.lastWallRunWeight = this.wallRunWeight;
    if ((double) this.wallRunWeight <= 0.0)
      return;
    if (this.onGround && (double) this.velocityY < 0.0)
      this.r.velocity = V3Tools.ExtractHorizontal(this.r.velocity, this.gravity, 1f);
    Vector3 horizontal = V3Tools.ExtractHorizontal(this.transform.forward, this.gravity, 1f);
    RaycastHit hitInfo = new RaycastHit();
    hitInfo.normal = -this.gravity.normalized;
    Physics.Raycast(this.onGround ? this.transform.position : this.capsule.bounds.center, horizontal, out hitInfo, 3f, (int) this.wallRunLayers);
    this.wallNormal = Vector3.Lerp(this.wallNormal, hitInfo.normal, Time.deltaTime * this.wallRunRotationSpeed);
    this.wallNormal = Vector3.RotateTowards(-this.gravity.normalized, this.wallNormal, this.wallRunMaxRotationAngle * ((float) Math.PI / 180f), 0.0f);
    Vector3 forward = this.transform.forward;
    Vector3 wallNormal = this.wallNormal;
    Vector3.OrthoNormalize(ref wallNormal, ref forward);
    this.transform.rotation = Quaternion.Slerp(Quaternion.LookRotation(horizontal, -this.gravity), Quaternion.LookRotation(forward, this.wallNormal), this.wallRunWeight);
  }

  private bool CanWallRun()
  {
    return (double) Time.time >= (double) this.jumpEndTime - 0.10000000149011612 && (double) Time.time <= (double) this.jumpEndTime - 0.10000000149011612 + (double) this.wallRunMaxLength && (double) this.velocityY >= (double) this.wallRunMinVelocityY && (double) this.userControl.state.move.magnitude >= (double) this.wallRunMinMoveMag;
  }

  private Vector3 GetMoveDirection()
  {
    switch (this.moveMode)
    {
      case CharacterThirdPerson.MoveMode.Directional:
        this.moveDirection = Vector3.SmoothDamp(this.moveDirection, new Vector3(0.0f, 0.0f, this.userControl.state.move.magnitude), ref this.moveDirectionVelocity, this.smoothAccelerationTime);
        this.moveDirection = Vector3.MoveTowards(this.moveDirection, new Vector3(0.0f, 0.0f, this.userControl.state.move.magnitude), Time.deltaTime * this.linearAccelerationSpeed);
        return this.moveDirection * this.forwardMlp;
      case CharacterThirdPerson.MoveMode.Strafe:
        this.moveDirection = Vector3.SmoothDamp(this.moveDirection, this.userControl.state.move, ref this.moveDirectionVelocity, this.smoothAccelerationTime);
        this.moveDirection = Vector3.MoveTowards(this.moveDirection, this.userControl.state.move, Time.deltaTime * this.linearAccelerationSpeed);
        return this.transform.InverseTransformDirection(this.moveDirection);
      default:
        return Vector3.zero;
    }
  }

  protected virtual void Rotate()
  {
    if ((UnityEngine.Object) this.gravityTarget != (UnityEngine.Object) null)
      this.r.MoveRotation(Quaternion.FromToRotation(this.transform.up, this.transform.position - this.gravityTarget.position) * this.transform.rotation);
    if (this.platformAngularVelocity != Vector3.zero)
      this.r.MoveRotation(Quaternion.Euler(this.platformAngularVelocity) * this.transform.rotation);
    float angleFromForward = this.GetAngleFromForward(this.GetForwardDirection());
    if (this.userControl.state.move == Vector3.zero)
      angleFromForward *= (float) (1.0099999904632568 - (double) Mathf.Abs(angleFromForward) / 180.0) * this.stationaryTurnSpeedMlp;
    this.r.MoveRotation(Quaternion.AngleAxis(angleFromForward * Time.deltaTime * this.turnSpeed, this.transform.up) * this.r.rotation);
  }

  private Vector3 GetForwardDirection()
  {
    bool flag = this.userControl.state.move != Vector3.zero;
    switch (this.moveMode)
    {
      case CharacterThirdPerson.MoveMode.Directional:
        if (flag)
          return this.userControl.state.move;
        return !this.lookInCameraDirection ? this.transform.forward : this.userControl.state.lookPos - this.r.position;
      case CharacterThirdPerson.MoveMode.Strafe:
        if (flag)
          return this.userControl.state.lookPos - this.r.position;
        return !this.lookInCameraDirection ? this.transform.forward : this.userControl.state.lookPos - this.r.position;
      default:
        return Vector3.zero;
    }
  }

  protected virtual bool Jump()
  {
    if (!this.userControl.state.jump || this.userControl.state.crouch || !this.characterAnimation.animationGrounded || (double) Time.time < (double) this.lastAirTime + (double) this.jumpRepeatDelayTime)
      return false;
    this.onGround = false;
    this.jumpEndTime = Time.time + 0.1f;
    Vector3 vector3 = this.userControl.state.move * this.airSpeed + this.transform.up * this.jumpPower;
    if (this.smoothJump)
    {
      this.StopAllCoroutines();
      this.StartCoroutine(this.JumpSmooth(vector3 - this.r.velocity));
    }
    else
      this.r.velocity = vector3;
    return true;
  }

  private IEnumerator JumpSmooth(Vector3 jumpVelocity)
  {
    CharacterThirdPerson characterThirdPerson = this;
    int steps = 0;
    int stepsToTake = 3;
    while (steps < stepsToTake)
    {
      characterThirdPerson.r.AddForce(jumpVelocity / (float) stepsToTake, ForceMode.VelocityChange);
      ++steps;
      yield return (object) new WaitForFixedUpdate();
    }
  }

  private void GroundCheck()
  {
    Vector3 b = Vector3.zero;
    this.platformAngularVelocity = Vector3.zero;
    float num1 = 0.0f;
    this.hit = this.GetSpherecastHit();
    this.normal = this.transform.up;
    this.groundDistance = Vector3.Project(this.r.position - this.hit.point, this.transform.up).magnitude;
    if (((double) Time.time <= (double) this.jumpEndTime ? 0 : ((double) this.velocityY < (double) this.jumpPower * 0.5 ? 1 : 0)) != 0)
    {
      int num2 = this.onGround ? 1 : 0;
      this.onGround = false;
      float num3 = num2 == 0 ? this.airborneThreshold * 0.5f : this.airborneThreshold;
      float magnitude = V3Tools.ExtractHorizontal(this.r.velocity, this.gravity, 1f).magnitude;
      if ((double) this.groundDistance < (double) num3)
      {
        num1 = this.groundStickyEffect * magnitude * num3;
        if ((UnityEngine.Object) this.hit.rigidbody != (UnityEngine.Object) null)
        {
          b = this.hit.rigidbody.GetPointVelocity(this.hit.point);
          this.platformAngularVelocity = Vector3.Project(this.hit.rigidbody.angularVelocity, this.transform.up);
        }
        this.onGround = true;
      }
    }
    this.platformVelocity = Vector3.Lerp(this.platformVelocity, b, Time.deltaTime * this.platformFriction);
    this.stickyForce = num1;
    if (this.onGround)
      return;
    this.lastAirTime = Time.time;
  }

  [Serializable]
  public enum MoveMode
  {
    Directional,
    Strafe,
  }

  public struct AnimState
  {
    public Vector3 moveDirection;
    public bool jump;
    public bool crouch;
    public bool onGround;
    public bool isStrafing;
    public float yVelocity;
    public bool doubleJump;
  }
}
