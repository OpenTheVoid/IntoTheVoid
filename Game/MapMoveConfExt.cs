// Decompiled with JetBrains decompiler
// Type: MapMoveConfExt
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using Unity.Mathematics;

#nullable disable
internal static class MapMoveConfExt
{
  public static float Clamp(this (float, float) range, float input)
  {
    return math.clamp(input, range.Item1, range.Item2);
  }

  public static float Min(this (float, float) range) => range.Item1;

  public static float Max(this (float, float) range) => range.Item2;
}
