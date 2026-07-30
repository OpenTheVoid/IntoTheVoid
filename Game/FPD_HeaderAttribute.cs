// Decompiled with JetBrains decompiler
// Type: FPD_HeaderAttribute
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using UnityEngine;

#nullable disable
public class FPD_HeaderAttribute : PropertyAttribute
{
  public string HeaderText;
  public float UpperPadding;
  public float BottomPadding;
  public float Height;

  public FPD_HeaderAttribute(
    string headerText,
    float upperPadding = 3f,
    float bottomPadding = 3f,
    int addHeight = 2)
  {
    this.HeaderText = headerText;
    this.UpperPadding = upperPadding;
    this.BottomPadding = bottomPadding;
    this.Height = (float) addHeight;
  }
}
