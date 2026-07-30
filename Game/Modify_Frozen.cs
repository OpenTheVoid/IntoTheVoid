// Decompiled with JetBrains decompiler
// Type: Modify_Frozen
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using TPS.RunTime;
using TPS.RunTime.GameEvent;

#nullable disable
public class Modify_Frozen : OnStateChangeTrigger
{
  private GameEventFrozen gameEventFrozen;
  private BeUnit beUnit;

  protected override bool CurState => this.beUnit.HasState(StateFlag.Frozen);

  public void Init(BeUnit beUnit) => this.beUnit = beUnit;

  public override void OnChange(bool curState)
  {
    if (curState)
    {
      if (this.gameEventFrozen != null)
        return;
      this.gameEventFrozen = new GameEventFrozen();
      GameEventManager.AddGameEvent((BaseUnit) this.beUnit, (IGameEvent) this.gameEventFrozen);
    }
    else
    {
      if (this.gameEventFrozen == null)
        return;
      this.gameEventFrozen = (GameEventFrozen) null;
      GameEventManager.RemoveGameEvent<GameEventFrozen>((BaseUnit) this.beUnit);
    }
  }

  public override void Clear()
  {
    base.Clear();
    this.beUnit = (BeUnit) null;
    this.gameEventFrozen = (GameEventFrozen) null;
  }
}
