// Decompiled with JetBrains decompiler
// Type: BF_BallPlayer
// Assembly: Assembly-CSharp-firstpass, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: CB63CE68-BE6B-4FA2-B734-3D1FD32F0277
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp-firstpass.dll

using UnityEngine;

#nullable disable
public class BF_BallPlayer : MonoBehaviour
{
  public Camera cam;
  private Rigidbody rb;
  private Quaternion camRot;
  private Vector3 moveDirection;
  private Vector3 inputDirection;

  private void Start()
  {
    this.rb = this.GetComponent<Rigidbody>();
    if (!((Object) this.cam == (Object) null))
      return;
    this.cam = Camera.main;
  }

  private void FixedUpdate()
  {
    this.inputDirection = Vector3.zero;
    if (Input.GetKey(KeyCode.Q) || Input.GetKey(KeyCode.A))
      this.inputDirection += new Vector3(0.0f, 0.0f, 1f);
    if (Input.GetKey(KeyCode.D))
      this.inputDirection += new Vector3(0.0f, 0.0f, -1f);
    if (Input.GetKey(KeyCode.Z) || Input.GetKey(KeyCode.W))
      this.inputDirection += new Vector3(1f, 0.0f, 0.0f);
    if (Input.GetKey(KeyCode.S))
      this.inputDirection += new Vector3(-1f, 0.0f, 0.0f);
    this.MoveBall();
  }

  private void MoveBall()
  {
    this.camRot = Quaternion.AngleAxis(this.cam.transform.rotation.eulerAngles.y, Vector3.up);
    this.moveDirection = this.camRot * new Vector3(Mathf.Clamp(this.inputDirection.x * 2f, -1f, 1f), 0.0f, Mathf.Clamp(this.inputDirection.z * 2f, -1f, 1f));
    this.rb.AddTorque(this.moveDirection * 7.5f);
  }
}
