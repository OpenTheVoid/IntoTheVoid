// Decompiled with JetBrains decompiler
// Type: AspectRatioFitterHelper
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using UnityEngine;
using UnityEngine.UI;

#nullable disable
[RequireComponent(typeof (AspectRatioFitter))]
[RequireComponent(typeof (Image))]
public class AspectRatioFitterHelper : MonoBehaviour
{
  [ContextMenu("Set Aspect Ratio")]
  private void Start()
  {
    Rect rect = this.GetComponent<Image>().sprite.rect;
    this.GetComponent<AspectRatioFitter>().aspectRatio = rect.width / rect.height;
  }
}
