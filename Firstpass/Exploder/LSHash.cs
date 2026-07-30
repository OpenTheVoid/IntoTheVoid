// Decompiled with JetBrains decompiler
// Type: Exploder.LSHash
// Assembly: Assembly-CSharp-firstpass, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: CB63CE68-BE6B-4FA2-B734-3D1FD32F0277
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp-firstpass.dll

using UnityEngine;

#nullable disable
namespace Exploder;

public class LSHash
{
  private readonly Vector3[] buckets;
  private readonly float bucketSize2;
  private int count;

  public LSHash(float bucketSize, int allocSize)
  {
    this.bucketSize2 = bucketSize * bucketSize;
    this.buckets = new Vector3[allocSize];
    this.count = 0;
  }

  public int Capacity() => this.buckets.Length;

  public void Clear()
  {
    for (int index = 0; index < this.buckets.Length; ++index)
      this.buckets[index] = Vector3.zero;
    this.count = 0;
  }

  public int Hash(Vector3 p)
  {
    for (int index = 0; index < this.count; ++index)
    {
      Vector3 bucket = this.buckets[index];
      double num1 = (double) p.x - (double) bucket.x;
      float num2 = p.y - bucket.y;
      float num3 = p.z - bucket.z;
      if (num1 * num1 + (double) num2 * (double) num2 + (double) num3 * (double) num3 < (double) this.bucketSize2)
        return index;
    }
    if (this.count >= this.buckets.Length)
      return this.count - 1;
    this.buckets[this.count++] = p;
    return this.count - 1;
  }

  public void Hash(Vector3 p0, Vector3 p1, out int hash0, out int hash1)
  {
    hash0 = this.Hash(p0);
    hash1 = this.Hash(p1);
  }
}
