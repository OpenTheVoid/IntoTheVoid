// Decompiled with JetBrains decompiler
// Type: Modify_Ghost
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using TPS.RunTime;
using TPS.RunTime.GameEvent;

#nullable disable
public class Modify_Ghost : OnStateChangeTrigger
{
  private GameEventGhostState ghostState;
  private BeUnit beUnit;

  protected override bool CurState => this.beUnit.HasState(StateFlag.Ghost);

  public void Init(BeUnit beUnit) => this.beUnit = beUnit;

  public override void OnChange(bool curState)
  {
    if (curState)
    {
      if (this.ghostState != null)
        return;
      this.ghostState = new GameEventGhostState();
      GameEventManager.AddGameEvent((BaseUnit) this.beUnit, (IGameEvent) this.ghostState);
    }
    else
    {
      if (this.ghostState == null)
        return;
      GameEventManager.RemoveGameEvent((BaseUnit) this.beUnit, (IGameEvent) this.ghostState);
      this.ghostState = (GameEventGhostState) null;
    }
  }

  public override void Clear()
  {
    base.Clear();
    this.beUnit = (BeUnit) null;
    this.ghostState = (GameEventGhostState) null;
  }
}
