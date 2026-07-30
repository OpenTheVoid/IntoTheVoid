// Decompiled with JetBrains decompiler
// Type: TPS.RunTime.AttributeValueType
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System;

#nullable disable
namespace TPS.RunTime;

[Flags]
public enum AttributeValueType
{
  Precision0 = 0,
  Precision1 = 1,
  Precision2 = 2,
  Precision3 = Precision2 | Precision1, // 0x00000003
  Precision4 = 4,
  Precision5 = Precision4 | Precision1, // 0x00000005
  HighCeiling = 256, // 0x00000100
  Percentage = 512, // 0x00000200
  Normal = Precision2, // 0x00000002
  HighPrecision = Precision5, // 0x00000005
}
