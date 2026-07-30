// Decompiled with JetBrains decompiler
// Type: TPS.RunTime.Battle.NormalFightCalculate
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System.Collections.Generic;
using TPSData;

#nullable disable
namespace TPS.RunTime.Battle;

public class NormalFightCalculate : IFightCalculate
{
  private static readonly Dictionary<LevelContinue, IFightCalculate> FightCalTypeDict = new Dictionary<LevelContinue, IFightCalculate>()
  {
    {
      LevelContinue.Null,
      (IFightCalculate) new WinAutoBreak()
    },
    {
      LevelContinue.WinToHome,
      (IFightCalculate) new WinToHome()
    },
    {
      LevelContinue.WinAutoContinue,
      (IFightCalculate) new WinAutoContinue()
    },
    {
      LevelContinue.WinToMap,
      (IFightCalculate) new WinToMap()
    },
    {
      LevelContinue.WinToNextAfkLevel,
      (IFightCalculate) new WinToAFKWindow()
    },
    {
      LevelContinue.LoseAutoRestart,
      (IFightCalculate) new LoseAutoRestart()
    },
    {
      LevelContinue.LoseToHome,
      (IFightCalculate) new LoseToHome()
    },
    {
      LevelContinue.LoseToMap,
      (IFightCalculate) new LoseToMap()
    },
    {
      LevelContinue.LoseToAfkLevelSelect,
      (IFightCalculate) new LoseToAFKWindow()
    }
  };

  public void EnterStage()
  {
    LevelContinue key = FightDataManager.FightIsSuccess() ? Singleton<LevelManager>.instance.levelSht.WinContinue : Singleton<LevelManager>.instance.levelSht.LoseContinue;
    IFightCalculate fightCalculate;
    if (!NormalFightCalculate.FightCalTypeDict.TryGetValue(key, out fightCalculate))
    {
      LogManager.LogError($"Dont Find CalculateType = {key}");
      fightCalculate = (IFightCalculate) new WinAutoBreak();
    }
    fightCalculate?.EnterStage();
  }

  public void ExitStage()
  {
  }
}
