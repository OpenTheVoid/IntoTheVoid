// Decompiled with JetBrains decompiler
// Type: SimpleProgress1
// Assembly: Assembly-CSharp-firstpass, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: CB63CE68-BE6B-4FA2-B734-3D1FD32F0277
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp-firstpass.dll

using UnityEngine;
using UnityEngine.UI;

#nullable disable
public class SimpleProgress1 : MonoBehaviour
{
  public bool b = true;
  public Image image;
  public float speed;
  private float time;

  public void Start() => this.image = this.GetComponent<Image>();

  private void Update()
  {
    if (!this.b)
      return;
    this.time += Time.deltaTime * this.speed;
    this.image.fillAmount = this.time;
    if ((double) this.time <= 1.0)
      return;
    this.time = 0.0f;
  }
}
