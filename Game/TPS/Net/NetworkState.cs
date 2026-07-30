// Decompiled with JetBrains decompiler
// Type: TPS.Net.NetworkState
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System;
using XLua;

#nullable disable
namespace TPS.Net;

[LuaCallCSharp(GenFlag.No)]
[Flags]
public enum NetworkState
{
  ReadlyConnect = 1,
  Connecting = 2,
  Connected = 4,
  ConnectBreak = 8,
  FaildToConnect = 16, // 0x00000010
  NetworkError = 32, // 0x00000020
  HandShakeing = 64, // 0x00000040
  HandShaked = 128, // 0x00000080
  EntryConnected = 256, // 0x00000100
  InConnecting = HandShaked | HandShakeing | Connected | Connecting, // 0x000000C6
  NetBreaked = NetworkError | FaildToConnect | ConnectBreak, // 0x00000038
}
