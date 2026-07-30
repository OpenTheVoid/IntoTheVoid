// Decompiled with JetBrains decompiler
// Type: TextDestroyType
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System;

#nullable disable
[Flags]
public enum TextDestroyType
{
  OnInteract = 8,
  OnCharacterEnter = 16, // 0x00000010
  QuestEntityUniversalEvent1 = 32, // 0x00000020
  QuestEntityUniversalEvent2 = 64, // 0x00000040
  QuestEntityUniversalEvent3 = 128, // 0x00000080
  QuestEntityUniversalEvent4 = 256, // 0x00000100
  QuestEntityUniversalEvent5 = 512, // 0x00000200
  QuestEntityUniversalEvent6 = 1024, // 0x00000400
  OnCharacterExit = 2048, // 0x00000800
  QuestEntityUniversalEvent7 = 4096, // 0x00001000
  QuestEntityUniversalEvent8 = 8192, // 0x00002000
  OnCharacterStay = 16384, // 0x00004000
}
