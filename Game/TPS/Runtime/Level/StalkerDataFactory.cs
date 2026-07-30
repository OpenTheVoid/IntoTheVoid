// Decompiled with JetBrains decompiler
// Type: TPS.RunTime.Level.StalkerDataFactory
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System;

#nullable disable
namespace TPS.RunTime.Level;

public static class StalkerDataFactory
{
  public static IStalkerData CreateStalkerData(int stalkerFlag, LevelStalkerData levelStalkerData)
  {
    if (stalkerFlag == 1)
      return (IStalkerData) new StalkerDel_1((ILevelStalkData) levelStalkerData);
    if (stalkerFlag == 2)
      return (IStalkerData) new StalkerDel_2((ILevelStalkData) levelStalkerData);
    throw new ArgumentException($"不支持的StalkerFlag: {stalkerFlag}");
  }
}
