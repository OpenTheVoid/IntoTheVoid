// Decompiled with JetBrains decompiler
// Type: TPS.RunTime.Battle.WinAutoBreak
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using MyInk;
using TPS.Spawner;
using TPSData;

#nullable disable
namespace TPS.RunTime.Battle;

public class WinAutoBreak : NormalCalculateBase, IFightCalculate
{
  public void EnterStage()
  {
    Singleton<RORSpawnManager>.instance.ClearAll();
    FightDataManager.ReadyToExitLevelBattle();
    this.SendCalculateNetMsg();
  }

  public void ExitStage()
  {
  }

  protected override void ReceiveSettleDateRes()
  {
    MonoSingleton<DialogueManager>.Instance.ExitDialogue(DialogueType.InsideBattle);
    MonoSingleton<DialogueManager>.Instance.ExitDialogue(DialogueType.Inside);
    Singleton<FightCalculateService>.instance.RegisterDialogueEndFun((CalculateDelegateEvent) (() => Singleton<FightCalculateService>.instance.ClearBattleDataAndBackHome()));
    FightDataManager.StartFightCalculateDialogue();
  }
}
