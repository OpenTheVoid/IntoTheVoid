// Decompiled with JetBrains decompiler
// Type: GameFramework.Pool.ArrayAllocationInfo
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System;

#nullable disable
namespace GameFramework.Pool;

[Serializable]
public class ArrayAllocationInfo
{
  public int arrayHashCode;
  public int length;
  public int usedBucketIndex;
  public DateTime rentTime;
  public string stackTrace;
  public bool isReturned;

  public TimeSpan Age => DateTime.Now - this.rentTime;
}
