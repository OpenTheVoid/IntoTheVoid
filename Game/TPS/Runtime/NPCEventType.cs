// Decompiled with JetBrains decompiler
// Type: TPS.RunTime.NPCEventType
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System;

#nullable disable
namespace TPS.RunTime;

[Flags]
public enum NPCEventType
{
  Null = 0,
  NpcMove = 1,
  NpcFollow = 2,
  NpcStopFollow = 4,
  NpcTalk = NpcStopFollow | NpcMove, // 0x00000005
  FollowEven = NpcStopFollow | NpcFollow, // 0x00000006
}
