// Decompiled with JetBrains decompiler
// Type: TPS.Lua.ShareModBuildInfo
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System.Collections.Generic;
using XLua;

#nullable disable
namespace TPS.Lua;

[LuaCallCSharp(GenFlag.No)]
public struct ShareModBuildInfo
{
  public int id;
  public int linkID;
  public int Rank;
  public int LinkRank;
  public int PolarizationCount;
  public Dictionary<int, int> PolarityInfo;
  public Dictionary<int, ShareModInfo> Mods;
  public Dictionary<int, ShareModInfo> LinkMods;
  public string displayText;
}
