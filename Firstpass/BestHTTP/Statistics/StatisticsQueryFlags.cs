// Decompiled with JetBrains decompiler
// Type: BestHTTP.Statistics.StatisticsQueryFlags
// Assembly: Assembly-CSharp-firstpass, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: CB63CE68-BE6B-4FA2-B734-3D1FD32F0277
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp-firstpass.dll

using System;

#nullable disable
namespace BestHTTP.Statistics;

[Flags]
public enum StatisticsQueryFlags : byte
{
  Connections = 1,
  Cache = 2,
  Cookies = 4,
  All = 255, // 0xFF
}
