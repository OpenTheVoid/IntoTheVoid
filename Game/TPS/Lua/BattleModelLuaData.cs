// Decompiled with JetBrains decompiler
// Type: TPS.Lua.BattleModelLuaData
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using TPSData;
using XLua;

#nullable disable
namespace TPS.Lua;

[LuaCallCSharp(GenFlag.No)]
[GCOptimize(OptimizeFlag.Default)]
public struct BattleModelLuaData
{
  public LevelType levelType;
  public int timer;
  public int emyCount;
  public bool isShow;

  public void Reset()
  {
    this.timer = 0;
    this.levelType = LevelType.Null;
    this.emyCount = 0;
    this.isShow = false;
  }
}
