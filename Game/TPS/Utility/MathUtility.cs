// Decompiled with JetBrains decompiler
// Type: TPS.Utility.MathUtility
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using UnityEngine;

#nullable disable
namespace TPS.Utility;

public class MathUtility
{
  public static float LeftRightDir(Vector3 fwd, Vector3 targetDir, Vector3 up)
  {
    float num = Vector3.Dot(Vector3.Cross(fwd, targetDir), up);
    if ((double) num > 0.0)
      return 1f;
    return (double) num < 0.0 ? -1f : 0.0f;
  }
}
