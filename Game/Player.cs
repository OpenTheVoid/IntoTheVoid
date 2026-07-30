// Decompiled with JetBrains decompiler
// Type: Player
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using UnityEngine;

#nullable disable
public class Player : MonoBehaviour
{
  public float movementspeed = 5f;

  private void Update()
  {
    float x = 0.0f;
    float z = 0.0f;
    if (Input.GetKey(KeyCode.D))
      x = 1f;
    if (Input.GetKey(KeyCode.A))
      x = -1f;
    if (Input.GetKey(KeyCode.W))
      z = 1f;
    if (Input.GetKey(KeyCode.S))
      z = -1f;
    this.transform.position += new Vector3(x, 0.0f, z) * Time.deltaTime * this.movementspeed;
  }

  private void OnGUI()
  {
    GUI.color = Color.white;
    GUI.Label(new Rect(10f, 10f, 200f, 25f), "WASD to move player");
    GUI.Label(new Rect(10f, 35f, 200f, 25f), "Arrow keys to move camera");
  }
}
