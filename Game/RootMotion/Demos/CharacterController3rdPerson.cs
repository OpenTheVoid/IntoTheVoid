// Decompiled with JetBrains decompiler
// Type: RootMotion.Demos.CharacterController3rdPerson
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using UnityEngine;

#nullable disable
namespace RootMotion.Demos;

[RequireComponent(typeof (AnimatorController3rdPerson))]
public class CharacterController3rdPerson : MonoBehaviour
{
  public CameraController cam;
  private AnimatorController3rdPerson animatorController;

  private void Start()
  {
    this.animatorController = this.GetComponent<AnimatorController3rdPerson>();
    this.cam.enabled = false;
  }

  private void LateUpdate()
  {
    this.cam.UpdateInput();
    this.cam.UpdateTransform();
    Vector3 inputVector = CharacterController3rdPerson.inputVector;
    bool isMoving = CharacterController3rdPerson.inputVector != Vector3.zero || CharacterController3rdPerson.inputVectorRaw != Vector3.zero;
    Vector3 forward = this.cam.transform.forward;
    Vector3 aimTarget = this.cam.transform.position + forward * 10f;
    this.animatorController.Move(inputVector, isMoving, forward, aimTarget);
  }

  private static Vector3 inputVector
  {
    get => new Vector3(Input.GetAxis("Horizontal"), 0.0f, Input.GetAxis("Vertical"));
  }

  private static Vector3 inputVectorRaw
  {
    get => new Vector3(Input.GetAxisRaw("Horizontal"), 0.0f, Input.GetAxisRaw("Vertical"));
  }
}
