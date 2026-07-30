// Decompiled with JetBrains decompiler
// Type: GameEventInteractiveAttachPointGroup
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using TPS.RunTime;

#nullable disable
public class GameEventInteractiveAttachPointGroup : GameEventAttachPointGroupBase
{
  private InteractiveUnit interactiveUnit;

  public override string GameEventTag => nameof (GameEventInteractiveAttachPointGroup);

  public override void Init(BaseUnit baseUnit)
  {
    this.interactiveUnit = baseUnit as InteractiveUnit;
    if (this.interactiveUnit == null)
      return;
    base.Init(baseUnit);
  }

  public override void UnInit()
  {
    base.UnInit();
    this.interactiveUnit = (InteractiveUnit) null;
  }

  protected override BeUnit GetUnit() => (BeUnit) this.interactiveUnit;

  protected override int[] GetAttachPoints() => this.interactiveUnit?.InteractionSht.AttachPoints;
}
