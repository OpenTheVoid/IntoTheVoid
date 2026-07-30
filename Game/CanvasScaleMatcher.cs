// Decompiled with JetBrains decompiler
// Type: CanvasScaleMatcher
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using UnityEngine;
using UnityEngine.UI;

#nullable disable
[RequireComponent(typeof (CanvasScaler))]
public class CanvasScaleMatcher : MonoBehaviour
{
  private CanvasScaler canvasScaler;
  private int width;
  private int height;
  private bool dirty;

  public void Awake()
  {
    this.canvasScaler = this.GetComponent<CanvasScaler>();
    this.Set();
  }

  public void Update()
  {
    if (Screen.width != this.width || Screen.height != this.height)
    {
      this.width = Screen.width;
      this.height = Screen.height;
      this.dirty = true;
    }
    this.TrySet();
  }

  public void TrySet()
  {
    if (!this.dirty)
      return;
    this.dirty = false;
    this.Set();
  }

  public void Set()
  {
    if (this.width * 9 >= this.height * 16 /*0x10*/)
      this.canvasScaler.matchWidthOrHeight = 1f;
    else
      this.canvasScaler.matchWidthOrHeight = 0.0f;
  }
}
