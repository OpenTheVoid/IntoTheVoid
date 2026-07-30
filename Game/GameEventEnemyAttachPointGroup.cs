// Decompiled with JetBrains decompiler
// Type: GameEventEnemyAttachPointGroup
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using TPS.RunTime;

#nullable disable
public class GameEventEnemyAttachPointGroup : GameEventAttachPointGroupBase
{
  private EnemyUnit enemyUnit;

  public override string GameEventTag => nameof (GameEventEnemyAttachPointGroup);

  public override void Init(BaseUnit baseUnit)
  {
    this.enemyUnit = baseUnit as EnemyUnit;
    if (this.enemyUnit == null)
      return;
    base.Init(baseUnit);
  }

  public override void UnInit()
  {
    base.UnInit();
    this.enemyUnit = (EnemyUnit) null;
  }

  protected override BeUnit GetUnit() => (BeUnit) this.enemyUnit;

  protected override int[] GetAttachPoints() => this.enemyUnit?.EnemySht.AttachPoints;
}
