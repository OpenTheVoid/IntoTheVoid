// Decompiled with JetBrains decompiler
// Type: TPS.RunTime.Battle.PracticeFightCalculate
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using TPS.Spawner;

#nullable disable
namespace TPS.RunTime.Battle;

public class PracticeFightCalculate : IFightCalculate
{
  public void EnterStage()
  {
    Singleton<RORSpawnManager>.instance.ClearAll();
    FightDataManager.ReadyToExitLevelBattle();
    FightDataManager.SetGameState(GameState.GameCalculate);
    this.ReadyNextStage();
  }

  public void ExitStage()
  {
  }

  private void ReadyNextStage()
  {
    Singleton<FightCalculateService>.instance.ClearBattleDataAndBackHome();
  }
}
