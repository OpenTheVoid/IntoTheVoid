// Decompiled with JetBrains decompiler
// Type: FloatType
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using TPS.RunTime;

#nullable disable
public class FloatType : MaterialValueTypeBase
{
  public float startValue;
  public float endValue = 1f;

  public override void Play(BeObject beObject, string propertyName)
  {
    if (this.changeMatWithNameConfig)
    {
      foreach (string childNameConfig in this.childNameConfigs)
        beObject.skinRenderGroup.ChangeChildMatProperty(childNameConfig, propertyName, this.startValue, this.endValue, this.duration, this.easeType);
    }
    else
      beObject.skinRenderGroup.ChangeMatProperty(propertyName, this.startValue, this.endValue, this.duration, this.easeType);
  }
}
