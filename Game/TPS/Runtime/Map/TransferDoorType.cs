// Decompiled with JetBrains decompiler
// Type: TPS.RunTime.Map.TransferDoorType
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System;

#nullable disable
namespace TPS.RunTime.Map;

[Flags]
public enum TransferDoorType
{
  StartType = 1,
  EndType = 2,
  BothType = EndType | StartType, // 0x00000003
}
