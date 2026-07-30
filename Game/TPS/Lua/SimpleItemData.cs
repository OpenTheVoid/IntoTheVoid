// Decompiled with JetBrains decompiler
// Type: TPS.Lua.SimpleItemData
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using XLua;

#nullable disable
namespace TPS.Lua;

[CSharpCallLua]
[LuaCallCSharp(GenFlag.No)]
[GCOptimize(OptimizeFlag.Default)]
public struct SimpleItemData
{
  public int SeqID;
  public int ItemID;
  public int PreinstallID;
  public int LevelLv;
  public int Exp;
  public int Rank;
  public int Amount;
  public int Lock;
  public int Electricity;
  public int ModSlot;
  public int GainTimeStamp;
  public int WeaponSeqID;
}
