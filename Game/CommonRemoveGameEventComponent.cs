// Decompiled with JetBrains decompiler
// Type: CommonRemoveGameEventComponent
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using GameFramework;
using TPS.RunTime;
using TPS.RunTime.GameEvent;

#nullable disable
public class CommonRemoveGameEventComponent : CommonComponentBase
{
  public SharedPBeUnit TargetBeUnit;
  public IComponentGameEvent _gameEvent;

  public override void OnAwake(int uid) => this.TargetBeUnit?.SafeSetReferenceID(uid);

  public override IComponent Copy()
  {
    CommonRemoveGameEventComponent gameEventComponent = ReferencePool.Acquire<CommonRemoveGameEventComponent>();
    gameEventComponent.TargetBeUnit = this.TargetBeUnit?.Copy();
    gameEventComponent._gameEvent = this._gameEvent;
    return (IComponent) gameEventComponent;
  }

  public override void Clear()
  {
    SharedPBeUnit targetBeUnit = this.TargetBeUnit;
    if (targetBeUnit == null)
      return;
    ((IReference) targetBeUnit).Release();
  }

  public override bool OnEnter()
  {
    if (this.TargetBeUnit?.Value == null)
      return false;
    if (this._gameEvent is IGameEvent gameEvent)
      Singleton<GameEventManager>.GetInstance().RemoveByTag((BaseUnit) this.TargetBeUnit.Value, gameEvent.GameEventTag);
    return true;
  }

  public override bool OnExit() => true;
}
