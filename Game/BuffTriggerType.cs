// Decompiled with JetBrains decompiler
// Type: BuffTriggerType
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

#nullable disable
public enum BuffTriggerType : ushort
{
  None = 0,
  BuffCreat = 1,
  BuffAwake = 2,
  BuffStart = 4,
  OnInterval = 8,
  MaxCount = 11, // 0x000B
  BuffRefresh = 16, // 0x0010
  BuffRemove = 32, // 0x0020
  BuffDestroy = 64, // 0x0040
  BuffTrigger = 128, // 0x0080
  BuffDeadTime = 256, // 0x0100
  RemoveBefore = 512, // 0x0200
}
