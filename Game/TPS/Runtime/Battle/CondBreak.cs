// Decompiled with JetBrains decompiler
// Type: TPS.RunTime.Battle.CondBreak
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using GameFramework;

#nullable disable
namespace TPS.RunTime.Battle;

public class CondBreak : ConditionBase
{
  public BreakType type;
  public BreakInterface data;

  public override IConditionComponent Copy()
  {
    CondBreak condBreak = ReferencePool.Acquire<CondBreak>();
    condBreak.type = this.type;
    condBreak.data = this.data;
    return (IConditionComponent) condBreak;
  }

  public override bool OnCondition()
  {
    bool flag = false;
    switch (this.type)
    {
      case BreakType.DefeatBoss:
        flag = this.DefeatBoss((CondDefeatBossData) this.data);
        break;
      case BreakType.DefeatEnemy:
        flag = this.DefeatEnemy((CondDefeatEnemyData) this.data);
        break;
    }
    return flag;
  }

  private bool DefeatBoss(CondDefeatBossData data)
  {
    return Singleton<GameTagManager>.GetInstance().GetEnemyTag(data.bossID.Value) > 0;
  }

  private bool DefeatEnemy(CondDefeatEnemyData data)
  {
    return Singleton<GameTagManager>.GetInstance().GetEnemyTag(data.enemyID.Value) > data.count.Value;
  }
}
