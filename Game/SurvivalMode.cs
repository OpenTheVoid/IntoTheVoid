// Decompiled with JetBrains decompiler
// Type: SurvivalMode
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System.Threading;
using TPS.RunTime;
using TPS.RunTime.Battle;
using TPS.RunTime.Map;
using TPSData;
using UniRx.Async;

#nullable disable
public class SurvivalMode : BattleModeData
{
  protected CancellationTokenSource m_source;

  public int allSecond { get; protected set; }

  public SurvivalMode(LevelSht levelSht)
    : base(levelSht)
  {
    this.allSecond = levelSht.Timer;
    if (this.allSecond <= 0)
      LogManager.LogError($"@策划 LevelSht ID={levelSht.ID} 的Timer={levelSht.Timer}");
    else
      this.TimeStart().Forget();
  }

  protected virtual async UniTaskVoid TimeStart()
  {
    this.m_source = this.m_source ?? new CancellationTokenSource();
    for (; this.allSecond > 0; --this.allSecond)
      await UniTask.Delay(1000, cancellationToken: GameGlobalManager.Token.Token);
    this.m_source?.Cancel();
    if (FightDataManager.FightIsEnd())
      return;
    Singleton<MapManager>.instance.SetBattlePass(true);
  }

  public override void Dispose()
  {
    base.Dispose();
    this.m_source?.Cancel();
  }
}
