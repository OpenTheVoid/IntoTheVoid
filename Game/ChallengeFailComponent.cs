// Decompiled with JetBrains decompiler
// Type: ChallengeFailComponent
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using GameFramework;
using TPS.RunTime;
using TPS.RunTime.Battle;

#nullable disable
public class ChallengeFailComponent : EntityComponentBase
{
  public override void OnAwake(int uid)
  {
  }

  public override IComponent Copy() => (IComponent) ReferencePool.Acquire<ChallengeFailComponent>();

  public override bool OnEnter()
  {
    if (!FightDataManager.FightIsEnd())
      FightDataManager.SetGameState(GameState.GameDefeat);
    return true;
  }

  public override bool OnExit() => true;
}
