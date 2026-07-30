// Decompiled with JetBrains decompiler
// Type: GameEventModifyEntityAttrComponent
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using GameFramework;
using TPS.RunTime;
using TPS.RunTime.GameEvent;
using TPSData;

#nullable disable
public class GameEventModifyEntityAttrComponent : EntityComponentBase
{
  public EntityFlag flag;
  public ElementFlag elementFlag;
  public SharedPFloat dmgMult;

  public override void EditorInit() => this.dmgMult = SharedPFloat.Acquire();

  public override void OnAwake(int uid) => this.dmgMult?.SafeSetReferenceID(uid);

  public override IComponent Copy()
  {
    GameEventModifyEntityAttrComponent entityAttrComponent = ReferencePool.Acquire<GameEventModifyEntityAttrComponent>();
    entityAttrComponent.flag = this.flag;
    entityAttrComponent.elementFlag = this.elementFlag;
    entityAttrComponent.dmgMult = this.dmgMult?.Copy();
    return (IComponent) entityAttrComponent;
  }

  public override void Clear()
  {
    SharedPFloat dmgMult = this.dmgMult;
    if (dmgMult == null)
      return;
    ((IReference) dmgMult).Release();
  }

  public override bool OnEnter()
  {
    this.GameEventModifyEntityAttrComponentOnEnter(this);
    return base.OnEnter();
  }

  public override bool OnExit()
  {
    this.GameEventModifyEntityAttrComponentOnExit(this);
    return base.OnExit();
  }

  private void GameEventModifyEntityAttrComponentOnEnter(GameEventModifyEntityAttrComponent com)
  {
    GameEventModifyEntityAttr modifyEntityAttr = new GameEventModifyEntityAttr();
    modifyEntityAttr.Create(com.dmgMult.Value, com.flag, com.elementFlag);
    GameEventManager.AddGameEvent((BaseUnit) com.m_Entity, (IGameEvent) modifyEntityAttr);
  }

  private void GameEventModifyEntityAttrComponentOnExit(GameEventModifyEntityAttrComponent com)
  {
  }
}
