// Decompiled with JetBrains decompiler
// Type: TPS.Lua.MilestoneInfo
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System.Collections.Generic;
using TPSData;
using XLua;

#nullable disable
namespace TPS.Lua;

[CSharpCallLua]
[GCOptimize(OptimizeFlag.Default)]
public class MilestoneInfo
{
  public int EventID;
  public int MileType;
  public int Progress;
  public List<int> ReceivedReward;
  public int SelfJoin;
  public bool isMyCamp;
  public EventCampSht sht;
}
