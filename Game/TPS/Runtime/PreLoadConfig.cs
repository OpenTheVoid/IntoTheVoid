// Decompiled with JetBrains decompiler
// Type: TPS.RunTime.PreLoadConfig
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System.Collections.Generic;

#nullable disable
namespace TPS.RunTime;

public static class PreLoadConfig
{
  public static int MaxCommonEntityPreloadCount = 20;
  public static int MaxEffectPreloadCount = 30;
  public static int BaseLoadLimit = 256 /*0x0100*/;
  public static int[] FixedCommonEntityIDs = new int[3]
  {
    61289905,
    61270051,
    61270166
  };
  public static int[] FixedCommonEntityCounts = new int[3]
  {
    5,
    5,
    5
  };
  public static int MinEnemyPreloadCount = 1;
  public static int ShieldEffectPreloadCount = 5;
  public static int[] ShieldEffectIDs = new int[3]
  {
    61234420,
    61234421,
    61234422
  };
  public static int DefaultDecalCount = 2;
  public static int SingleEffectCount = 1;
  public static readonly Dictionary<int, int> BattleEffectPreload = new Dictionary<int, int>()
  {
    {
      61232011,
      1
    },
    {
      61232012,
      1
    },
    {
      61232013,
      1
    },
    {
      61232014,
      1
    },
    {
      61232015,
      1
    }
  };
}
