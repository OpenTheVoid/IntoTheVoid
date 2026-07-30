// Decompiled with JetBrains decompiler
// Type: RootMotion.CameraControllerFPS
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using UnityEngine;

#nullable disable
namespace RootMotion;

public class CameraControllerFPS : MonoBehaviour
{
  public float rotationSensitivity = 3f;
  public float yMinLimit = -89f;
  public float yMaxLimit = 89f;
  private float x;
  private float y;

  private void Awake()
  {
    Vector3 eulerAngles = this.transform.eulerAngles;
    this.x = eulerAngles.y;
    this.y = eulerAngles.x;
  }

  public void LateUpdate()
  {
    Cursor.lockState = CursorLockMode.Locked;
    this.x += Input.GetAxis("Mouse X") * this.rotationSensitivity;
    this.y = this.ClampAngle(this.y - Input.GetAxis("Mouse Y") * this.rotationSensitivity, this.yMinLimit, this.yMaxLimit);
    this.transform.rotation = Quaternion.AngleAxis(this.x, Vector3.up) * Quaternion.AngleAxis(this.y, Vector3.right);
  }

  private float ClampAngle(float angle, float min, float max)
  {
    if ((double) angle < -360.0)
      angle += 360f;
    if ((double) angle > 360.0)
      angle -= 360f;
    return Mathf.Clamp(angle, min, max);
  }
}
