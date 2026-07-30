// Decompiled with JetBrains decompiler
// Type: TPS.Lua.ContractQuestData
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System.Collections.Generic;
using XLua;

#nullable disable
namespace TPS.Lua;

[LuaCallCSharp(GenFlag.No)]
[GCOptimize(OptimizeFlag.Default)]
public class ContractQuestData
{
  public List<QuestData> questData;
  public int timestamp;
  public List<int> refreshTimes;
}
