// Decompiled with JetBrains decompiler
// Type: Koenigz.PerfectCulling.Demos.FlyCamera
// Assembly: Assembly-CSharp-firstpass, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: CB63CE68-BE6B-4FA2-B734-3D1FD32F0277
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp-firstpass.dll

using UnityEngine;

#nullable disable
namespace Koenigz.PerfectCulling.Demos;

public class FlyCamera : MonoBehaviour
{
  [Range(30f, 150f)]
  [SerializeField]
  private float MouseSensitivity = 90f;
  private float m_rotationX;
  private float m_rotationY;

  private void LateUpdate()
  {
    float deltaTime = Time.deltaTime;
    float num = 15f;
    if (Input.GetKey(KeyCode.LeftShift))
      num *= 2f;
    this.transform.localPosition += this.transform.forward * Input.GetAxis("Vertical") * num * deltaTime + this.transform.right * Input.GetAxis("Horizontal") * num * deltaTime;
    this.m_rotationX += Input.GetAxis("Mouse X") * this.MouseSensitivity * deltaTime;
    this.m_rotationY += Input.GetAxis("Mouse Y") * this.MouseSensitivity * deltaTime;
    this.m_rotationY = Mathf.Clamp(this.m_rotationY, -90f, 90f);
    this.transform.localRotation = Quaternion.AngleAxis(this.m_rotationX, Vector3.up) * Quaternion.AngleAxis(this.m_rotationY, Vector3.left);
  }
}
