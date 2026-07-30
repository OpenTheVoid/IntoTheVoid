// Decompiled with JetBrains decompiler
// Type: BuffStatus
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System;

#nullable disable
[Flags]
public enum BuffStatus : ushort
{
  None = 0,
  Add = 1,
  Refresh = 4,
  Remove = 8,
  Create = 16, // 0x0010
  Awake = 32, // 0x0020
  Start = 64, // 0x0040
  InterVal = 128, // 0x0080
  BlockAfterAddBuff = 256, // 0x0100
}
