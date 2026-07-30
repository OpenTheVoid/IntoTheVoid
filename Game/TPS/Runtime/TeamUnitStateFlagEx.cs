// Decompiled with JetBrains decompiler
// Type: TPS.RunTime.TeamUnitStateFlagEx
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

#nullable disable
namespace TPS.RunTime;

public static class TeamUnitStateFlagEx
{
  public static void AddFlag(this TeamUnit teamUnit, TeamStateFlag flag)
  {
    teamUnit.TeamStateFlag |= flag;
  }

  public static void RemoveFlag(this TeamUnit teamUnit, TeamStateFlag flag)
  {
    teamUnit.TeamStateFlag &= ~flag;
  }

  public static bool HasFlag(this TeamUnit teamUnit, TeamStateFlag flag)
  {
    return (teamUnit.TeamStateFlag & flag) != 0;
  }
}
