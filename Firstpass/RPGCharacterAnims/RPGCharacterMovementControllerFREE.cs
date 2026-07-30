// Decompiled with JetBrains decompiler
// Type: RPGCharacterAnims.RPGCharacterMovementControllerFREE
// Assembly: Assembly-CSharp-firstpass, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: CB63CE68-BE6B-4FA2-B734-3D1FD32F0277
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp-firstpass.dll

using System;
using System.Collections;
using UnityEngine;
using UnityEngine.AI;

#nullable disable
namespace RPGCharacterAnims;

public class RPGCharacterMovementControllerFREE : SuperStateMachine
{
  private SuperCharacterController superCharacterController;
  private RPGCharacterControllerFREE rpgCharacterController;
  [HideInInspector]
  public NavMeshAgent navMeshAgent;
  private RPGCharacterInputControllerFREE rpgCharacterInputController;
  private Rigidbody rb;
  private Animator animator;
  public RPGCharacterStateFREE rpgCharacterState;
  [HideInInspector]
  public bool useMeshNav;
  [HideInInspector]
  public bool isKnockback;
  public float knockbackMultiplier = 1f;
  [HideInInspector]
  public bool canJump;
  [HideInInspector]
  public bool canDoubleJump;
  private bool doublejumped;
  public float gravity = 25f;
  public float jumpAcceleration = 5f;
  public float jumpHeight = 3f;
  public float doubleJumpHeight = 4f;
  [HideInInspector]
  public Vector3 currentVelocity;
  [HideInInspector]
  public bool isMoving;
  [HideInInspector]
  public bool canMove = true;
  public float movementAcceleration = 90f;
  public float walkSpeed = 4f;
  public float runSpeed = 6f;
  private float rotationSpeed = 40f;
  public float groundFriction = 50f;
  [HideInInspector]
  public bool isRolling;
  public float rollSpeed = 8f;
  public float rollduration = 0.35f;
  private int rollNumber;
  public float inAirSpeed = 6f;

  [HideInInspector]
  public Vector3 lookDirection { get; private set; }

  private void Awake()
  {
    this.superCharacterController = this.GetComponent<SuperCharacterController>();
    this.rpgCharacterController = this.GetComponent<RPGCharacterControllerFREE>();
    this.rpgCharacterInputController = this.GetComponent<RPGCharacterInputControllerFREE>();
    this.navMeshAgent = this.GetComponent<NavMeshAgent>();
    this.animator = this.GetComponentInChildren<Animator>();
    this.rb = this.GetComponent<Rigidbody>();
    if ((UnityEngine.Object) this.rb != (UnityEngine.Object) null)
      this.rb.constraints = RigidbodyConstraints.FreezeRotationX | RigidbodyConstraints.FreezeRotationZ;
    this.currentState = (Enum) RPGCharacterStateFREE.Idle;
    this.rpgCharacterState = RPGCharacterStateFREE.Idle;
  }

  protected override void EarlyGlobalSuperUpdate()
  {
  }

  protected override void LateGlobalSuperUpdate()
  {
    this.transform.position += this.currentVelocity * this.superCharacterController.deltaTime;
    if ((UnityEngine.Object) this.navMeshAgent != (UnityEngine.Object) null && this.useMeshNav)
    {
      Vector3 velocity = this.navMeshAgent.velocity;
      if ((double) velocity.sqrMagnitude > 0.0)
      {
        this.animator.SetBool("Moving", true);
        Animator animator = this.animator;
        velocity = this.navMeshAgent.velocity;
        double magnitude = (double) velocity.magnitude;
        animator.SetFloat("Velocity Z", (float) magnitude);
      }
      else
        this.animator.SetFloat("Velocity Z", 0.0f);
    }
    if (!this.useMeshNav && !this.rpgCharacterController.isDead && this.canMove)
    {
      if ((double) this.currentVelocity.magnitude > 0.0 && this.rpgCharacterInputController.HasMoveInput())
      {
        this.isMoving = true;
        this.animator.SetBool("Moving", true);
        this.animator.SetFloat("Velocity Z", this.currentVelocity.magnitude);
      }
      else
      {
        this.isMoving = false;
        this.animator.SetBool("Moving", false);
      }
    }
    if (!this.rpgCharacterController.isStrafing)
    {
      if (!this.rpgCharacterInputController.HasMoveInput() || !this.canMove)
        return;
      this.RotateTowardsMovementDir();
    }
    else
      this.Strafing(this.rpgCharacterController.target.transform.position);
  }

  private bool AcquiringGround()
  {
    return this.superCharacterController.currentGround.IsGrounded(false, 0.01f);
  }

  public bool MaintainingGround()
  {
    return this.superCharacterController.currentGround.IsGrounded(true, 0.5f);
  }

  public void RotateGravity(Vector3 up)
  {
    this.lookDirection = Quaternion.FromToRotation(this.transform.up, up) * this.lookDirection;
  }

  private Vector3 LocalMovement() => this.rpgCharacterInputController.moveInput;

  private float CalculateJumpSpeed(float jumpHeight, float gravity)
  {
    return Mathf.Sqrt(2f * jumpHeight * gravity);
  }

  private void Idle_EnterState()
  {
    this.superCharacterController.EnableSlopeLimit();
    this.superCharacterController.EnableClamping();
    this.canJump = true;
    this.doublejumped = false;
    this.canDoubleJump = false;
    this.animator.SetInteger("Jumping", 0);
  }

  private void Idle_SuperUpdate()
  {
    if (this.rpgCharacterInputController.allowedInput && this.rpgCharacterInputController.inputJump)
    {
      this.currentState = (Enum) RPGCharacterStateFREE.Jump;
      this.rpgCharacterState = RPGCharacterStateFREE.Jump;
    }
    else if (!this.MaintainingGround())
    {
      this.currentState = (Enum) RPGCharacterStateFREE.Fall;
      this.rpgCharacterState = RPGCharacterStateFREE.Fall;
    }
    else if (this.rpgCharacterInputController.HasMoveInput() && this.canMove)
    {
      this.currentState = (Enum) RPGCharacterStateFREE.Move;
      this.rpgCharacterState = RPGCharacterStateFREE.Move;
    }
    else
      this.currentVelocity = Vector3.MoveTowards(this.currentVelocity, Vector3.zero, this.groundFriction * this.superCharacterController.deltaTime);
  }

  private void Idle_ExitState()
  {
  }

  private void Move_SuperUpdate()
  {
    if (this.rpgCharacterInputController.allowedInput && this.rpgCharacterInputController.inputJump)
    {
      this.currentState = (Enum) RPGCharacterStateFREE.Jump;
      this.rpgCharacterState = RPGCharacterStateFREE.Jump;
    }
    else if (!this.MaintainingGround())
    {
      this.currentState = (Enum) RPGCharacterStateFREE.Fall;
      this.rpgCharacterState = RPGCharacterStateFREE.Fall;
    }
    else if (this.rpgCharacterInputController.HasMoveInput() && this.canMove)
    {
      this.animator.SetFloat("Velocity X", 0.0f);
      if (this.rpgCharacterController.isStrafing)
      {
        this.currentVelocity = Vector3.MoveTowards(this.currentVelocity, this.LocalMovement() * this.walkSpeed, this.movementAcceleration * this.superCharacterController.deltaTime);
        if (this.rpgCharacterController.weapon == Weapon.RELAX)
          return;
        this.Strafing(this.rpgCharacterController.target.transform.position);
      }
      else
        this.currentVelocity = Vector3.MoveTowards(this.currentVelocity, this.LocalMovement() * this.runSpeed, this.movementAcceleration * this.superCharacterController.deltaTime);
    }
    else
    {
      this.currentState = (Enum) RPGCharacterStateFREE.Idle;
      this.rpgCharacterState = RPGCharacterStateFREE.Idle;
    }
  }

  private void Jump_EnterState()
  {
    this.superCharacterController.DisableClamping();
    this.superCharacterController.DisableSlopeLimit();
    this.currentVelocity += this.superCharacterController.up * this.CalculateJumpSpeed(this.jumpHeight, this.gravity);
    if (this.rpgCharacterController.weapon == Weapon.RELAX)
    {
      this.rpgCharacterController.weapon = Weapon.UNARMED;
      this.animator.SetInteger("Weapon", 0);
    }
    this.canJump = false;
    this.animator.SetInteger("Jumping", 1);
    this.animator.SetTrigger("JumpTrigger");
  }

  private void Jump_SuperUpdate()
  {
    Vector3 current = Math3d.ProjectVectorOnPlane(this.superCharacterController.up, this.currentVelocity);
    Vector3 from = this.currentVelocity - current;
    if ((double) Vector3.Angle(from, this.superCharacterController.up) > 90.0 && this.AcquiringGround())
    {
      this.currentVelocity = current;
      this.currentState = (Enum) RPGCharacterStateFREE.Idle;
      this.rpgCharacterState = RPGCharacterStateFREE.Idle;
    }
    else
    {
      this.currentVelocity = Vector3.MoveTowards(current, this.LocalMovement() * this.inAirSpeed, this.jumpAcceleration * this.superCharacterController.deltaTime) + (from - this.superCharacterController.up * this.gravity * this.superCharacterController.deltaTime);
      if ((double) this.currentVelocity.y >= 0.0)
        return;
      this.DoubleJump();
    }
  }

  private void DoubleJump_EnterState()
  {
    this.currentVelocity += this.superCharacterController.up * this.CalculateJumpSpeed(this.doubleJumpHeight, this.gravity);
    this.canDoubleJump = false;
    this.doublejumped = true;
    this.animator.SetInteger("Jumping", 3);
    this.animator.SetTrigger("JumpTrigger");
  }

  private void DoubleJump_SuperUpdate() => this.Jump_SuperUpdate();

  private void DoubleJump()
  {
    if (!this.doublejumped)
      this.canDoubleJump = true;
    if (!this.rpgCharacterInputController.inputJump || !this.canDoubleJump || this.doublejumped)
      return;
    this.currentState = (Enum) RPGCharacterStateFREE.DoubleJump;
    this.rpgCharacterState = RPGCharacterStateFREE.DoubleJump;
  }

  private void Fall_EnterState()
  {
    if (!this.doublejumped)
      this.canDoubleJump = true;
    this.superCharacterController.DisableClamping();
    this.superCharacterController.DisableSlopeLimit();
    this.canJump = false;
    this.animator.SetInteger("Jumping", 2);
    this.animator.SetTrigger("JumpTrigger");
  }

  private void Fall_SuperUpdate()
  {
    if (this.AcquiringGround())
    {
      this.currentVelocity = Math3d.ProjectVectorOnPlane(this.superCharacterController.up, this.currentVelocity);
      this.currentState = (Enum) RPGCharacterStateFREE.Idle;
      this.rpgCharacterState = RPGCharacterStateFREE.Idle;
    }
    else
    {
      this.DoubleJump();
      this.currentVelocity -= this.superCharacterController.up * this.gravity * this.superCharacterController.deltaTime;
    }
  }

  private void Roll_SuperUpdate()
  {
    if (this.rollNumber == 1)
      this.currentVelocity = Vector3.MoveTowards(this.currentVelocity, this.transform.forward * this.rollSpeed, this.groundFriction * this.superCharacterController.deltaTime);
    if (this.rollNumber == 2)
      this.currentVelocity = Vector3.MoveTowards(this.currentVelocity, this.transform.right * this.rollSpeed, this.groundFriction * this.superCharacterController.deltaTime);
    if (this.rollNumber == 3)
      this.currentVelocity = Vector3.MoveTowards(this.currentVelocity, -this.transform.forward * this.rollSpeed, this.groundFriction * this.superCharacterController.deltaTime);
    if (this.rollNumber != 4)
      return;
    this.currentVelocity = Vector3.MoveTowards(this.currentVelocity, -this.transform.right * this.rollSpeed, this.groundFriction * this.superCharacterController.deltaTime);
  }

  public void DirectionalRoll()
  {
    float num = (float) (((double) Vector3.Angle(this.rpgCharacterInputController.moveInput, -this.transform.forward) * (double) Mathf.Sign(Vector3.Dot(this.transform.up, Vector3.Cross((Vector3) this.rpgCharacterInputController.aimInput, this.transform.forward))) + 180.0) % 360.0);
    if ((double) num > 315.0 || (double) num < 45.0)
      this.StartCoroutine(this._Roll(1));
    if ((double) num > 45.0 && (double) num < 135.0)
      this.StartCoroutine(this._Roll(2));
    if ((double) num > 135.0 && (double) num < 225.0)
      this.StartCoroutine(this._Roll(3));
    if ((double) num <= 225.0 || (double) num >= 315.0)
      return;
    this.StartCoroutine(this._Roll(4));
  }

  public IEnumerator _Roll(int roll)
  {
    RPGCharacterMovementControllerFREE movementControllerFree = this;
    movementControllerFree.rollNumber = roll;
    movementControllerFree.currentState = (Enum) RPGCharacterStateFREE.Roll;
    movementControllerFree.rpgCharacterState = RPGCharacterStateFREE.Roll;
    if (movementControllerFree.rpgCharacterController.weapon == Weapon.RELAX)
    {
      movementControllerFree.rpgCharacterController.weapon = Weapon.UNARMED;
      movementControllerFree.animator.SetInteger("Weapon", 0);
    }
    movementControllerFree.animator.SetInteger("Action", movementControllerFree.rollNumber);
    movementControllerFree.animator.SetTrigger("RollTrigger");
    movementControllerFree.isRolling = true;
    movementControllerFree.rpgCharacterController.canAction = false;
    yield return (object) new WaitForSeconds(movementControllerFree.rollduration);
    movementControllerFree.isRolling = false;
    movementControllerFree.rpgCharacterController.canAction = true;
    movementControllerFree.currentState = (Enum) RPGCharacterStateFREE.Idle;
    movementControllerFree.rpgCharacterState = RPGCharacterStateFREE.Idle;
  }

  public void SwitchCollisionOff()
  {
    this.canMove = false;
    this.superCharacterController.enabled = false;
    this.animator.applyRootMotion = true;
    if (!((UnityEngine.Object) this.rb != (UnityEngine.Object) null))
      return;
    this.rb.isKinematic = false;
  }

  public void SwitchCollisionOn()
  {
    this.canMove = true;
    this.superCharacterController.enabled = true;
    this.animator.applyRootMotion = false;
    if (!((UnityEngine.Object) this.rb != (UnityEngine.Object) null))
      return;
    this.rb.isKinematic = true;
  }

  private void RotateTowardsMovementDir()
  {
    if (!(this.rpgCharacterInputController.moveInput != Vector3.zero))
      return;
    this.transform.rotation = Quaternion.Slerp(this.transform.rotation, Quaternion.LookRotation(this.rpgCharacterInputController.moveInput), Time.deltaTime * this.rotationSpeed);
  }

  private void RotateTowardsTarget(Vector3 targetPosition)
  {
    this.transform.eulerAngles = Vector3.up * Mathf.MoveTowardsAngle(this.transform.eulerAngles.y, Quaternion.LookRotation(targetPosition - new Vector3(this.transform.position.x, 0.0f, this.transform.position.z)).eulerAngles.y, this.rotationSpeed * Time.deltaTime * this.rotationSpeed);
  }

  private void Aiming()
  {
    for (int index = 0; index < Input.GetJoystickNames().Length; ++index)
    {
      if ((double) Mathf.Abs(this.rpgCharacterInputController.inputAimHorizontal) > 0.8 || (double) Mathf.Abs(this.rpgCharacterInputController.inputAimVertical) < -0.8)
      {
        Vector3 forward = new Vector3(this.rpgCharacterInputController.inputAimHorizontal, 0.0f, -this.rpgCharacterInputController.inputAimVertical);
        forward = forward.normalized;
        this.transform.rotation = Quaternion.LookRotation(forward);
      }
    }
    if (Input.GetJoystickNames().Length == 0)
    {
      Plane plane = new Plane(Vector3.up, this.transform.position);
      Ray ray = Camera.main.ScreenPointToRay(Input.mousePosition);
      Vector3 targetPosition = new Vector3(0.0f, 0.0f, 0.0f);
      float enter = 0.0f;
      if (plane.Raycast(ray, out enter))
        targetPosition = ray.GetPoint(enter);
      targetPosition = new Vector3(targetPosition.x, this.transform.position.y, targetPosition.z);
      this.RotateTowardsTarget(targetPosition);
    }
    this.animator.SetFloat("Velocity X", this.transform.InverseTransformDirection(this.currentVelocity).x);
    this.animator.SetFloat("Velocity Z", this.transform.InverseTransformDirection(this.currentVelocity).z);
  }

  private void Strafing(Vector3 targetPosition)
  {
    this.animator.SetFloat("Velocity X", this.transform.InverseTransformDirection(this.currentVelocity).x);
    this.animator.SetFloat("Velocity Z", this.transform.InverseTransformDirection(this.currentVelocity).z);
    this.RotateTowardsTarget(targetPosition);
  }

  public IEnumerator _Knockback(Vector3 knockDirection, int knockBackAmount, int variableAmount)
  {
    // ISSUE: reference to a compiler-generated field
    int num = this.\u003C\u003E1__state;
    RPGCharacterMovementControllerFREE movementControllerFree = this;
    if (num != 0)
    {
      if (num != 1)
        return false;
      // ISSUE: reference to a compiler-generated field
      this.\u003C\u003E1__state = -1;
      movementControllerFree.isKnockback = false;
      return false;
    }
    // ISSUE: reference to a compiler-generated field
    this.\u003C\u003E1__state = -1;
    movementControllerFree.isKnockback = true;
    movementControllerFree.StartCoroutine(movementControllerFree._KnockbackForce(knockDirection, knockBackAmount, variableAmount));
    // ISSUE: reference to a compiler-generated field
    this.\u003C\u003E2__current = (object) new WaitForSeconds(0.1f);
    // ISSUE: reference to a compiler-generated field
    this.\u003C\u003E1__state = 1;
    return true;
  }

  private IEnumerator _KnockbackForce(
    Vector3 knockDirection,
    int knockBackAmount,
    int variableAmount)
  {
    while (this.isKnockback)
    {
      this.rb.AddForce(knockDirection * ((float) (knockBackAmount + UnityEngine.Random.Range(-variableAmount, variableAmount)) * (this.knockbackMultiplier * 10f)), ForceMode.Impulse);
      yield return (object) null;
    }
  }

  public void LockMovement()
  {
    this.canMove = false;
    this.animator.SetBool("Moving", false);
    this.animator.applyRootMotion = true;
    this.currentVelocity = new Vector3(0.0f, 0.0f, 0.0f);
  }

  public void UnlockMovement()
  {
    this.canMove = true;
    this.animator.applyRootMotion = false;
  }
}
