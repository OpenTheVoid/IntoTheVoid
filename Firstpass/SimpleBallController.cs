// Decompiled with JetBrains decompiler
// Type: SimpleBallController
// Assembly: Assembly-CSharp-firstpass, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: CB63CE68-BE6B-4FA2-B734-3D1FD32F0277
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp-firstpass.dll

using UnityEngine;

#nullable disable
public class SimpleBallController : MonoBehaviour
{
  public Transform cameraTransform;
  public float movementSpeed = 10f;
  public float rotationSpeed = 10f;
  private Rigidbody rb;
  private Vector3 cameraOffset;

  private void Start()
  {
    this.cameraOffset = this.cameraTransform.position - this.transform.position;
    this.rb = this.GetComponent<Rigidbody>();
  }

  private void Update()
  {
    if (!Input.GetKeyDown(KeyCode.F))
      return;
    this.rb.isKinematic = !this.rb.isKinematic;
  }

  private void FixedUpdate()
  {
    this.rb.AddForce(this.cameraTransform.forward * Input.GetAxis("Vertical") * 0.1f, ForceMode.VelocityChange);
    this.rb.AddForce(this.cameraTransform.right * Input.GetAxis("Horizontal") * 0.1f, ForceMode.VelocityChange);
    this.cameraTransform.position = this.transform.position + this.cameraOffset;
    float num = 0.0f;
    if (Input.GetKey(KeyCode.E))
      num = 1f;
    if (Input.GetKey(KeyCode.Q))
      num = -1f;
    this.cameraTransform.rotation *= Quaternion.Euler(0.0f, num * this.rotationSpeed, 0.0f);
  }
}
