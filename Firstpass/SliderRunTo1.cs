// Decompiled with JetBrains decompiler
// Type: SliderRunTo1
// Assembly: Assembly-CSharp-firstpass, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: CB63CE68-BE6B-4FA2-B734-3D1FD32F0277
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp-firstpass.dll

using UnityEngine;
using UnityEngine.UI;

#nullable disable
public class SliderRunTo1 : MonoBehaviour
{
  public bool b = true;
  public Slider slider;
  public float speed = 0.5f;
  private float time;

  private void Start() => this.slider = this.GetComponent<Slider>();

  private void Update()
  {
    if (!this.b)
      return;
    this.time += Time.deltaTime * this.speed;
    this.slider.value = this.time;
    if ((double) this.time <= 1.0)
      return;
    this.time = 0.0f;
  }
}
