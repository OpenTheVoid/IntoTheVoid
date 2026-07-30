// Decompiled with JetBrains decompiler
// Type: Modify_EnemyInvincible
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using TPS.RunTime;

#nullable disable
public class Modify_EnemyInvincible : OnStateChangeTrigger
{
  private EnemyUnit beUnit;

  protected override bool CurState => this.beUnit.HasState(StateFlag.Invincible);

  public void Init(EnemyUnit beUnit) => this.beUnit = beUnit;

  public override void OnChange(bool curState)
  {
    GlobalEvent.DispatchEvent("EnemyInvincible", (object) this.beUnit, (object) curState);
  }

  public override void Clear()
  {
    base.Clear();
    this.beUnit = (EnemyUnit) null;
  }
}
