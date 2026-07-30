// Decompiled with JetBrains decompiler
// Type: CharacterAniParameter
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using TPS.Lua;
using UnityEngine;
using XLua;

#nullable disable
[LuaCallCSharp(GenFlag.No)]
public class CharacterAniParameter
{
  public static int Bool_EnterMain = Animator.StringToHash("EnterMain");
  public static int Bool_SetDefault = Animator.StringToHash("SetDefault");
  public static int Bool_EnterTeamCharPanel = Animator.StringToHash("EnterTeamCharPanel");
  public static int Tri_EnterStatsPanel = Animator.StringToHash("EnterStatsPanel");
  public static int Tri_EnterState = Animator.StringToHash("EnterState");
  public static int Tri_EnterTeam = Animator.StringToHash("EnterTeam");
  public static int Tri_EnterLog = Animator.StringToHash("EnterLog");

  public static LuaTable WrapParameterToTable()
  {
    LuaTable table = LuaEnvironment.LuaEnv.NewTable();
    table.Set<string, int>("EnterMain", CharacterAniParameter.Bool_EnterMain);
    table.Set<string, int>("SetDefault", CharacterAniParameter.Bool_SetDefault);
    table.Set<string, int>("EnterStatsPanel", CharacterAniParameter.Tri_EnterStatsPanel);
    table.Set<string, int>("EnterState", CharacterAniParameter.Tri_EnterState);
    table.Set<string, int>("EnterTeam", CharacterAniParameter.Tri_EnterTeam);
    table.Set<string, int>("EnterTeamCharPanel", CharacterAniParameter.Bool_EnterTeamCharPanel);
    table.Set<string, int>("EnterLog", CharacterAniParameter.Tri_EnterLog);
    return table;
  }
}
