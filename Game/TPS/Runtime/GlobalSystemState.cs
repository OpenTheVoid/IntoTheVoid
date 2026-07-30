// Decompiled with JetBrains decompiler
// Type: TPS.RunTime.GlobalSystemState
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

#nullable disable
namespace TPS.RunTime;

public static class GlobalSystemState
{
  public static GlobalSystemFlag SystemFlag;

  public static void AddFlag(GlobalSystemFlag flag) => GlobalSystemState.SystemFlag |= flag;

  public static void RemoveFlag(GlobalSystemFlag flag) => GlobalSystemState.SystemFlag &= ~flag;

  public static bool HasFlag(GlobalSystemFlag flag) => (GlobalSystemState.SystemFlag & flag) != 0;
}
