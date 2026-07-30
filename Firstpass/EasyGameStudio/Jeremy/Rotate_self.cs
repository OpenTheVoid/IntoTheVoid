// Decompiled with JetBrains decompiler
// Type: EasyGameStudio.Jeremy.Rotate_self
// Assembly: Assembly-CSharp-firstpass, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: CB63CE68-BE6B-4FA2-B734-3D1FD32F0277
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp-firstpass.dll

using UnityEngine;

#nullable disable
namespace EasyGameStudio.Jeremy;

public class Rotate_self : MonoBehaviour
{
  public float speed;
  public Vector3 rotate_direction;

  private void Update()
  {
    this.transform.RotateAround(this.GetComponent<MeshRenderer>().bounds.center, this.rotate_direction, this.speed);
  }

  public void set_direction_and_speed(Vector3 rotate_direction, float speed)
  {
    this.rotate_direction = rotate_direction;
    this.speed = speed;
  }
}
