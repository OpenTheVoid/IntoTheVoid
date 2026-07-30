// Decompiled with JetBrains decompiler
// Type: TPS.RunTime.LookOffset
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using UnityEngine;

#nullable disable
namespace TPS.RunTime;

public class LookOffset : ICameraAsset
{
  public Vector3 targetValue;
  public Vector3 endValue;

  public Vector3 GetLookOffset() => this.targetValue;

  public Vector3 GetEndOffset() => this.endValue;
}
