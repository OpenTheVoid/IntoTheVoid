// Decompiled with JetBrains decompiler
// Type: ChangeCharaStateBuffComponent
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using GameFramework;
using TPS.RunTime;

#nullable disable
public class ChangeCharaStateBuffComponent : BuffComponentBase
{
  public ChangeCharaStateBuffComponent.CharaFSMState targetState;

  public override IComponent Copy()
  {
    ChangeCharaStateBuffComponent stateBuffComponent = ReferencePool.Acquire<ChangeCharaStateBuffComponent>();
    stateBuffComponent.targetState = this.targetState;
    return (IComponent) stateBuffComponent;
  }

  public override void Clear()
  {
  }

  public override bool OnEnter()
  {
    Singleton<CharacterManager>.instance.Character?.SetStateMachine(this.targetState.EnumToString());
    return true;
  }

  public enum CharaFSMState : byte
  {
    STATE_SPAWNING,
    STATE_AIM8DIR,
    STATE_FREERUN,
    STATE_NOAIM8DIR,
  }
}
