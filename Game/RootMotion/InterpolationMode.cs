// Decompiled with JetBrains decompiler
// Type: RootMotion.InterpolationMode
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System;

#nullable disable
namespace RootMotion;

[Serializable]
public enum InterpolationMode
{
  None,
  InOutCubic,
  InOutQuintic,
  InOutSine,
  InQuintic,
  InQuartic,
  InCubic,
  InQuadratic,
  InElastic,
  InElasticSmall,
  InElasticBig,
  InSine,
  InBack,
  OutQuintic,
  OutQuartic,
  OutCubic,
  OutInCubic,
  OutInQuartic,
  OutElastic,
  OutElasticSmall,
  OutElasticBig,
  OutSine,
  OutBack,
  OutBackCubic,
  OutBackQuartic,
  BackInCubic,
  BackInQuartic,
}
