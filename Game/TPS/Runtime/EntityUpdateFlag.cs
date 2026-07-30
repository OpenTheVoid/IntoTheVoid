// Decompiled with JetBrains decompiler
// Type: TPS.RunTime.EntityUpdateFlag
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System;

#nullable disable
namespace TPS.RunTime;

[Flags]
public enum EntityUpdateFlag : ushort
{
  None = 0,
  UpdateInterval = 1,
  UpdateInteractCd = 2,
  UpdateDuration = 4,
  TriggerEnter = 8,
  TriggerStay = 16, // 0x0010
  TriggerExit = 32, // 0x0020
  TriggerInterval = 64, // 0x0040
}
