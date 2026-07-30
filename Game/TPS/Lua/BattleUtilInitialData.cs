// Decompiled with JetBrains decompiler
// Type: TPS.Lua.BattleUtilInitialData
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System.Collections.Generic;
using TPS.RunTime;
using XLua;

#nullable disable
namespace TPS.Lua;

[LuaCallCSharp(GenFlag.No)]
public class BattleUtilInitialData
{
  public List<BuffDataUtil> m_buffs;
  public BeUnit m_beUnit;

  public BattleUtilInitialData() => this.m_buffs = new List<BuffDataUtil>();

  public BattleUtilInitialData(BeUnit unit, List<BuffDataUtil> buffs = null)
  {
    this.m_buffs = buffs;
    this.m_beUnit = unit;
  }
}
