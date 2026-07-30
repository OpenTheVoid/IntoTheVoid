// Decompiled with JetBrains decompiler
// Type: Opsive.UltimateCharacterController.Character.BlockModify
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System;

#nullable disable
namespace Opsive.UltimateCharacterController.Character;

[Flags]
public enum BlockModify
{
  None = 0,
  BlockAddState = 1,
  BlockRemoveState = 2,
  BlockSetMonitorRotationType = 4,
  BlockAddSpecialAnim = 8,
  BlockRemoveSpecialAnim = 16, // 0x00000010
  ResetBlockSpecialAnim = 32, // 0x00000020
  LockFly = 64, // 0x00000040
}
