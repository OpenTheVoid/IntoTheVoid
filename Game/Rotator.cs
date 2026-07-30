// Decompiled with JetBrains decompiler
// Type: Rotator
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using UnityEngine;

#nullable disable
public class Rotator : MonoBehaviour
{
  public float speed = 1f;
  public Vector3 direction = new Vector3(1f, 0.0f, 0.0f);

  private void Start()
  {
  }

  private void Update() => this.transform.Rotate(this.direction * this.speed * Time.deltaTime);
}
