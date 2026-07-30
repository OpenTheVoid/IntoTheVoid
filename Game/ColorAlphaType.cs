// Decompiled with JetBrains decompiler
// Type: ColorAlphaType
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using TPS.RunTime;
using UnityEngine;

#nullable disable
public class ColorAlphaType : MaterialValueTypeBase
{
  [Range(0.0f, 255f)]
  public float startValue;
  [Range(0.0f, 255f)]
  public float endValue = (float) byte.MaxValue;

  public override void Play(BeObject beObject, string propertyName)
  {
    if (this.changeMatWithNameConfig)
    {
      foreach (string childNameConfig in this.childNameConfigs)
        beObject.skinRenderGroup.ChangeChildMatColorAlphaProperty(childNameConfig, propertyName, this.startValue, this.endValue, this.duration, this.easeType);
    }
    else
      beObject.skinRenderGroup.ChangeMatColorAlphaProperty(propertyName, this.startValue, this.endValue, this.duration, this.easeType);
  }
}
