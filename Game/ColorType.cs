// Decompiled with JetBrains decompiler
// Type: ColorType
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using TPS.RunTime;
using UnityEngine;

#nullable disable
public class ColorType : MaterialValueTypeBase
{
  public string startValue = "#FFFFFF";
  public string endValue = "#FFFFFF";

  public override void Play(BeObject beObject, string propertyName)
  {
    Color color1;
    Color color2;
    if (!ColorUtility.TryParseHtmlString(this.startValue, out color1) || !ColorUtility.TryParseHtmlString(this.endValue, out color2))
      return;
    if (this.changeMatWithNameConfig)
    {
      foreach (string childNameConfig in this.childNameConfigs)
        beObject.skinRenderGroup.ChangeChildMatProperty(childNameConfig, propertyName, color1, color2, this.duration, this.easeType);
    }
    else
      beObject.skinRenderGroup.ChangeMatProperty(propertyName, color1, color2, this.duration, this.easeType);
  }
}
