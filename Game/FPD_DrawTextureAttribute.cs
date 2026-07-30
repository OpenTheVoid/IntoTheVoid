// Decompiled with JetBrains decompiler
// Type: FPD_DrawTextureAttribute
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using UnityEngine;

#nullable disable
public class FPD_DrawTextureAttribute : PropertyAttribute
{
  public string path;
  public float width;
  public float height;
  public float labelWidth;
  public float fieldWidth;

  public FPD_DrawTextureAttribute(
    string path,
    float width,
    float height,
    float labelWidth = 0.0f,
    float fieldWidth = 0.0f)
  {
    this.path = path;
    this.width = width;
    this.height = height;
    this.labelWidth = labelWidth;
    this.fieldWidth = fieldWidth;
  }
}
