// Decompiled with JetBrains decompiler
// Type: AssassinateMode
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using Opsive.Shared.Events;
using System;
using TPS.RunTime;
using TPS.RunTime.Map;
using TPSData;

#nullable disable
public class AssassinateMode : BattleModeData
{
  private bool AssassinateSucess;

  public AssassinateMode(LevelSht levelSht)
    : base(levelSht)
  {
    Opsive.Shared.Events.EventHandler.RegisterEvent<bool>("FightEndAndCalculate", new Action<bool>(this.EvenFun));
  }

  private void EvenFun(bool isSucess)
  {
    this.AssassinateSucess = isSucess;
    Singleton<MapManager>.instance.SetBattlePass(isSucess);
  }

  public override void Dispose()
  {
    base.Dispose();
    Opsive.Shared.Events.EventHandler.UnregisterEvent<bool>("FightEndAndCalculate", new Action<bool>(this.EvenFun));
  }
}
