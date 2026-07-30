// Decompiled with JetBrains decompiler
// Type: FIMSpace.Basics.FBasic_FreeCameraBehaviour
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using UnityEngine;

#nullable disable
namespace FIMSpace.Basics;

public class FBasic_FreeCameraBehaviour : MonoBehaviour
{
  [Header("> Hold right mouse button to rotate camera <")]
  [Tooltip("How fast camera should fly")]
  public float SpeedMultiplier = 10f;
  [Tooltip("Value of acceleration smoothness")]
  public float AccelerationSmothnessValue = 10f;
  [Tooltip("Value of rotation smoothness")]
  public float RotationSmothnessValue = 10f;
  public float MouseSensitivity = 5f;
  public bool NeedRMB = true;
  private float turboModeMultiply = 5f;
  private Vector3 speeds;
  private float ySpeed;
  private Vector3 rotation;
  private float turbo = 1f;

  private void Start()
  {
    this.speeds = Vector3.zero;
    this.ySpeed = 0.0f;
    this.rotation = this.transform.rotation.eulerAngles;
  }

  private void Update()
  {
    double axis1 = (double) Input.GetAxis("Vertical");
    float axis2 = Input.GetAxis("Horizontal");
    double smoothDeltaTime = (double) Time.smoothDeltaTime;
    float num1 = (float) (axis1 * smoothDeltaTime) * this.SpeedMultiplier;
    float num2 = axis2 * Time.smoothDeltaTime * this.SpeedMultiplier;
    this.turbo = !Input.GetKey(KeyCode.LeftShift) ? Mathf.Lerp(this.turbo, 1f, Time.smoothDeltaTime * 5f) : Mathf.Lerp(this.turbo, this.turboModeMultiply, Time.smoothDeltaTime * 5f);
    float b1 = num1 * this.turbo;
    float b2 = num2 * this.turbo;
    if (Cursor.lockState != CursorLockMode.None && (Input.GetMouseButton(1) || !this.NeedRMB))
    {
      this.rotation.x -= Input.GetAxis("Mouse Y") * 1f * this.MouseSensitivity;
      this.rotation.y += Input.GetAxis("Mouse X") * 1f * this.MouseSensitivity;
    }
    this.speeds.z = Mathf.Lerp(this.speeds.z, b1, Time.smoothDeltaTime * this.AccelerationSmothnessValue);
    this.speeds.x = Mathf.Lerp(this.speeds.x, b2, Time.smoothDeltaTime * this.AccelerationSmothnessValue);
    this.transform.position += this.transform.forward * this.speeds.z;
    this.transform.position += this.transform.right * this.speeds.x;
    this.transform.position += this.transform.up * this.speeds.y;
    this.transform.rotation = Quaternion.Slerp(this.transform.rotation, Quaternion.Euler(this.rotation), Time.smoothDeltaTime * this.RotationSmothnessValue);
    this.ySpeed = !Input.GetKey(KeyCode.LeftControl) ? (!Input.GetButton("Jump") ? Mathf.Lerp(this.ySpeed, 0.0f, Time.smoothDeltaTime * this.AccelerationSmothnessValue) : Mathf.Lerp(this.ySpeed, -1f, Time.smoothDeltaTime * this.AccelerationSmothnessValue)) : Mathf.Lerp(this.ySpeed, 1f, Time.smoothDeltaTime * this.AccelerationSmothnessValue);
    this.transform.position += Vector3.down * this.ySpeed * this.turbo * Time.smoothDeltaTime * this.SpeedMultiplier;
  }

  public void FixedUpdate()
  {
    if (Input.GetMouseButton(1))
    {
      Cursor.lockState = CursorLockMode.Locked;
      Cursor.visible = false;
    }
    else
    {
      if (!this.NeedRMB)
        return;
      Cursor.lockState = CursorLockMode.None;
      Cursor.visible = true;
    }
  }
}
