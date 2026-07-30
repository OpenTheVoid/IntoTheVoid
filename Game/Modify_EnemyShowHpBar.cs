// Decompiled with JetBrains decompiler
// Type: Modify_EnemyShowHpBar
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using TPS.RunTime;

#nullable disable
public class Modify_EnemyShowHpBar : OnStateChangeTrigger
{
  private EnemyUnit beUnit;

  protected override bool CurState => this.beUnit.HasState(StateFlag.HideHpBar);

  public void Init(EnemyUnit beUnit) => this.beUnit = beUnit;

  public override void OnChange(bool curState)
  {
    GlobalEvent.DispatchEvent("EnemyHpBarFlag", (object) this.beUnit, (object) curState);
  }

  public override void Clear()
  {
    base.Clear();
    this.beUnit = (EnemyUnit) null;
  }
}
