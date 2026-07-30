// Decompiled with JetBrains decompiler
// Type: TPS.RunTime.DynamicParmasKey
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System;

#nullable disable
namespace TPS.RunTime;

public struct DynamicParmasKey(int excelID, int uid, int hashKey) : IEquatable<DynamicParmasKey>
{
  public int ExcelID = excelID;
  public int Uid = uid;
  public int HashKey = hashKey;

  public override int GetHashCode()
  {
    return ((17 * 31 /*0x1F*/ + this.ExcelID.GetHashCode()) * 31 /*0x1F*/ + this.Uid.GetHashCode()) * 31 /*0x1F*/ + this.HashKey.GetHashCode();
  }

  public override bool Equals(object obj) => obj is DynamicParmasKey other && this.Equals(other);

  public bool Equals(DynamicParmasKey other)
  {
    return this.ExcelID == other.ExcelID && this.Uid == other.Uid && this.HashKey == other.HashKey;
  }
}
