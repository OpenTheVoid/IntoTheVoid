// Decompiled with JetBrains decompiler
// Type: TPS.RunTime.GameEvent.GameEventFightStateChange
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using Opsive.Shared.Events;
using System;
using TPS.RunTime.Battle;

#nullable disable
namespace TPS.RunTime.GameEvent;

public class GameEventFightStateChange : IGameEvent
{
  private CharacterUnit characterUnit;

  public override string GameEventTag => nameof (GameEventFightStateChange);

  public override void Init(BaseUnit baseUnit)
  {
    this.target = baseUnit;
    this.characterUnit = baseUnit as CharacterUnit;
    if (this.characterUnit == null)
      LogManager.LogError("Character is Null");
    else
      Opsive.Shared.Events.EventHandler.RegisterEvent<GameState>("GameStateChange", new Action<GameState>(this.FightChangeState));
  }

  private void FightChangeState(GameState state)
  {
    if (FightDataManager.FightIsEnd())
    {
      this.characterUnit.CanBeHurt = false;
    }
    else
    {
      if (GlobalConfig.instance.bInvincible)
        return;
      this.characterUnit.CanBeHurt = true;
    }
  }

  public override void UnInit()
  {
    Opsive.Shared.Events.EventHandler.UnregisterEvent<GameState>("GameStateChange", new Action<GameState>(this.FightChangeState));
  }
}
