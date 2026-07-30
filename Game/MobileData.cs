// Decompiled with JetBrains decompiler
// Type: MobileData
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System;
using UnityEngine;

#nullable disable
[Serializable]
public class MobileData
{
  public RectTransform ctrlRT;
  public bool showOrHide;
  public bool ctrlPos;
  public Vector3 localPos;
  public bool ctrlRot;
  public Vector3 eulerAngle;

  public void DealWithObj()
  {
    if (!(bool) (UnityEngine.Object) this.ctrlRT)
      return;
    this.ctrlRT.gameObject.CustomActive(this.showOrHide);
    if (!this.showOrHide)
      return;
    if (this.ctrlPos)
      this.ctrlRT.localPosition = this.localPos;
    if (!this.ctrlRot)
      return;
    this.ctrlRT.localEulerAngles = this.eulerAngle;
  }
}
