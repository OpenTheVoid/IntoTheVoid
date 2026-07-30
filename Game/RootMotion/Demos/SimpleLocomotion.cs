// Decompiled with JetBrains decompiler
// Type: RootMotion.Demos.SimpleLocomotion
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System;
using UnityEngine;

#nullable disable
namespace RootMotion.Demos;

[RequireComponent(typeof (Animator))]
public class SimpleLocomotion : MonoBehaviour
{
  [Tooltip("The component that updates the camera.")]
  public CameraController cameraController;
  [Tooltip("Acceleration of movement.")]
  public float accelerationTime = 0.2f;
  [Tooltip("Turning speed.")]
  public float turnTime = 0.2f;
  [Tooltip("If true, will run on left shift, if not will walk on left shift.")]
  public bool walkByDefault = true;
  [Tooltip("Smooth or linear rotation.")]
  public SimpleLocomotion.RotationMode rotationMode;
  [Tooltip("Procedural motion speed (if not using root motion).")]
  public float moveSpeed = 3f;
  private Animator animator;
  private float speed;
  private float angleVel;
  private float speedVel;
  private Vector3 linearTargetDirection;
  private CharacterController characterController;

  public bool isGrounded { get; private set; }

  private void Start()
  {
    this.animator = this.GetComponent<Animator>();
    this.characterController = this.GetComponent<CharacterController>();
    this.cameraController.enabled = false;
  }

  private void Update()
  {
    this.isGrounded = (double) this.transform.position.y < 0.10000000149011612;
    this.Rotate();
    this.Move();
  }

  private void LateUpdate()
  {
    this.cameraController.UpdateInput();
    this.cameraController.UpdateTransform();
  }

  private void Rotate()
  {
    if (!this.isGrounded)
      return;
    Vector3 inputVector = this.GetInputVector();
    if (inputVector == Vector3.zero)
      return;
    Vector3 forward = this.transform.forward;
    switch (this.rotationMode)
    {
      case SimpleLocomotion.RotationMode.Smooth:
        Vector3 vector3 = this.cameraController.transform.rotation * inputVector;
        this.transform.rotation = Quaternion.AngleAxis(Mathf.SmoothDampAngle(Mathf.Atan2(forward.x, forward.z) * 57.29578f, Mathf.Atan2(vector3.x, vector3.z) * 57.29578f, ref this.angleVel, this.turnTime), Vector3.up);
        break;
      case SimpleLocomotion.RotationMode.Linear:
        Vector3 inputVectorRaw = this.GetInputVectorRaw();
        if (inputVectorRaw != Vector3.zero)
          this.linearTargetDirection = this.cameraController.transform.rotation * inputVectorRaw;
        this.transform.rotation = Quaternion.LookRotation(Vector3.RotateTowards(forward, this.linearTargetDirection, Time.deltaTime * (1f / this.turnTime), 1f) with
        {
          y = 0.0f
        });
        break;
    }
  }

  private void Move()
  {
    this.speed = Mathf.SmoothDamp(this.speed, this.walkByDefault ? (Input.GetKey(KeyCode.LeftShift) ? 1f : 0.5f) : (Input.GetKey(KeyCode.LeftShift) ? 0.5f : 1f), ref this.speedVel, this.accelerationTime);
    float num = this.GetInputVector().magnitude * this.speed;
    this.animator.SetFloat("Speed", num);
    if ((this.animator.hasRootMotion ? 0 : (this.isGrounded ? 1 : 0)) == 0)
      return;
    Vector3 speed = this.transform.forward * num * this.moveSpeed;
    if ((UnityEngine.Object) this.characterController != (UnityEngine.Object) null)
      this.characterController.SimpleMove(speed);
    else
      this.transform.position += speed * Time.deltaTime;
  }

  private Vector3 GetInputVector()
  {
    Vector3 inputVector = new Vector3(Input.GetAxis("Horizontal"), 0.0f, Input.GetAxis("Vertical"));
    inputVector.z += Mathf.Abs(inputVector.x) * 0.05f;
    inputVector.x -= Mathf.Abs(inputVector.z) * 0.05f;
    return inputVector;
  }

  private Vector3 GetInputVectorRaw()
  {
    return new Vector3(Input.GetAxisRaw("Horizontal"), 0.0f, Input.GetAxisRaw("Vertical"));
  }

  [Serializable]
  public enum RotationMode
  {
    Smooth,
    Linear,
  }
}
