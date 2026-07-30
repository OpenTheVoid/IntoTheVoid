// Decompiled with JetBrains decompiler
// Type: CameraController
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using UnityEngine;

#nullable disable
public class CameraController : MonoBehaviour
{
  public float movementspeed = 5f;

  private void Update()
  {
    float x = 0.0f;
    float z = 0.0f;
    if (Input.GetKey(KeyCode.RightArrow))
      x = 1f;
    if (Input.GetKey(KeyCode.LeftArrow))
      x = -1f;
    if (Input.GetKey(KeyCode.UpArrow))
      z = 1f;
    if (Input.GetKey(KeyCode.DownArrow))
      z = -1f;
    this.transform.position += new Vector3(x, 0.0f, z) * Time.deltaTime * this.movementspeed;
  }
}
