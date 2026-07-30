// Decompiled with JetBrains decompiler
// Type: GameEventAlliedAttachPointGroup
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using TPS.RunTime;

#nullable disable
public class GameEventAlliedAttachPointGroup : GameEventAttachPointGroupBase
{
  private AlliedUnit alliedUnit;

  public override string GameEventTag => nameof (GameEventAlliedAttachPointGroup);

  public override void Init(BaseUnit baseUnit)
  {
    this.alliedUnit = baseUnit as AlliedUnit;
    if (this.alliedUnit == null)
      return;
    base.Init(baseUnit);
  }

  public override void UnInit()
  {
    base.UnInit();
    this.alliedUnit = (AlliedUnit) null;
  }

  protected override BeUnit GetUnit() => (BeUnit) this.alliedUnit;

  protected override int[] GetAttachPoints() => this.alliedUnit?.AlliedSht.AttachPoints;
}
