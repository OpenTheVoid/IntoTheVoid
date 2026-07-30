// Decompiled with JetBrains decompiler
// Type: SoftMasking.MaskChannel
// Assembly: Assembly-CSharp-firstpass, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: CB63CE68-BE6B-4FA2-B734-3D1FD32F0277
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp-firstpass.dll

using UnityEngine;

#nullable disable
namespace SoftMasking;

public static class MaskChannel
{
  public static Color alpha = new Color(0.0f, 0.0f, 0.0f, 1f);
  public static Color red = new Color(1f, 0.0f, 0.0f, 0.0f);
  public static Color green = new Color(0.0f, 1f, 0.0f, 0.0f);
  public static Color blue = new Color(0.0f, 0.0f, 1f, 0.0f);
  public static Color gray = new Color(1f, 1f, 1f, 0.0f) / 3f;
}
