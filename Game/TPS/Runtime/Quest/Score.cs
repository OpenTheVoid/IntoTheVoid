// Decompiled with JetBrains decompiler
// Type: TPS.RunTime.Quest.Score
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using Opsive.Shared.Events;
using TPS.RunTime.Battle;

#nullable disable
namespace TPS.RunTime.Quest;

public class Score : StepListenerBase
{
  private int score;
  private int shootingRangeShotCount;
  private int shootingRangeShotScore;
  private int shootingRangeCriticalShot;
  private int shootingRangeCriticalScore;

  public override void RegisterEvent()
  {
    string monitorName = this._data.MonitorName;
    Score score = this;
    // ISSUE: virtual method pointer
    Action<int, int, int, int, int> action = new Action<int, int, int, int, int>(score.ActionEvent);
    Opsive.Shared.Events.EventHandler.RegisterEvent<int, int, int, int, int>(monitorName, action);
  }

  public override void UnRegisterEvent()
  {
    string monitorName = this._data.MonitorName;
    Score score = this;
    // ISSUE: virtual method pointer
    Action<int, int, int, int, int> action = new Action<int, int, int, int, int>(score.ActionEvent);
    Opsive.Shared.Events.EventHandler.UnregisterEvent<int, int, int, int, int>(monitorName, action);
  }

  public override bool CheckParams(int val1, int val2, int val3, int val4, int val5) => false;

  public override void ActionEvent(int val1, int val2, int val3, int val4, int val5)
  {
    this.score += val1;
    if (val2 == 1)
    {
      if (val1 >= 0)
        ++this.shootingRangeCriticalShot;
      this.shootingRangeCriticalScore += val1;
    }
    else
    {
      if (val1 >= 0)
        ++this.shootingRangeShotCount;
      this.shootingRangeShotScore += val1;
    }
    this.shootingRangeShotCount += val2;
    FightDataManager.InteractiveShootScore = this.score;
    FightDataManager.ShootingRangeShotCount = this.shootingRangeShotCount;
    FightDataManager.ShootingRangeShotScore = this.shootingRangeShotScore;
    FightDataManager.ShootingRangeCriticalShotCount = this.shootingRangeCriticalShot;
    FightDataManager.ShootingRangeCriticalShotScore = this.shootingRangeCriticalScore;
    GlobalEvent.DispatchEvent(nameof (Score), (object) this._stepID, (object) this.score);
  }

  public override void Clear()
  {
    this.score = 0;
    this.shootingRangeShotCount = 0;
    this.shootingRangeShotScore = 0;
    this.shootingRangeCriticalShot = 0;
    this.shootingRangeCriticalScore = 0;
    base.Clear();
  }
}
