// Decompiled with JetBrains decompiler
// Type: ExampleTarget
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using UnityEngine;

#nullable disable
public class ExampleTarget : MonoBehaviour
{
  public float speed;
  public Vector3 direction = new Vector3(1f, 0.0f, 0.0f);

  private void Start()
  {
  }

  private void Update()
  {
    this.transform.position = this.direction * Mathf.Sin(Time.fixedTime * this.speed);
  }
}
