// Decompiled with JetBrains decompiler
// Type: UI.ThreeDimensional.Examples.UIObject3DExampleCamera
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using UnityEngine;

#nullable disable
namespace UI.ThreeDimensional.Examples;

public class UIObject3DExampleCamera : MonoBehaviour
{
  public float xRotationSpeed = 5f;
  public float yRotationSpeed = 2.5f;
  public float moveSpeed = 10f;
  private float mouseX;
  private float mouseY;
  private float mouseZ;

  private void Start()
  {
    this.mouseX = this.transform.rotation.eulerAngles.y;
    this.mouseY = this.transform.rotation.eulerAngles.x;
    this.mouseZ = this.transform.rotation.eulerAngles.z;
  }

  private void Update()
  {
    if (Input.GetMouseButton(1) || Input.GetKey(KeyCode.LeftAlt) || Input.GetKey(KeyCode.RightAlt))
    {
      this.mouseX += Input.GetAxis("Mouse X") * this.xRotationSpeed;
      if ((double) this.mouseX <= -180.0)
        this.mouseX += 360f;
      else if ((double) this.mouseX > 180.0)
        this.mouseX -= 360f;
      this.mouseY -= Input.GetAxis("Mouse Y") * this.yRotationSpeed;
      if ((double) this.mouseY <= -180.0)
        this.mouseY += 360f;
      else if ((double) this.mouseY > 180.0)
        this.mouseY -= 360f;
    }
    this.transform.rotation = Quaternion.Euler(this.mouseY, this.mouseX, this.mouseZ);
    float moveSpeed = this.moveSpeed;
    if (Input.GetKey(KeyCode.LeftShift))
      moveSpeed *= 5f;
    if (Input.GetKey(KeyCode.W) || Input.GetKey(KeyCode.UpArrow))
      this.transform.position += this.transform.forward * (Time.deltaTime * moveSpeed);
    else if (Input.GetKey(KeyCode.S) || Input.GetKey(KeyCode.DownArrow))
      this.transform.position -= this.transform.forward * (Time.deltaTime * moveSpeed);
    if (Input.GetKey(KeyCode.A) || Input.GetKey(KeyCode.LeftArrow))
    {
      this.transform.position -= this.transform.right * (Time.deltaTime * moveSpeed);
    }
    else
    {
      if (!Input.GetKey(KeyCode.D) && !Input.GetKey(KeyCode.RightArrow))
        return;
      this.transform.position += this.transform.right * (Time.deltaTime * moveSpeed);
    }
  }
}
