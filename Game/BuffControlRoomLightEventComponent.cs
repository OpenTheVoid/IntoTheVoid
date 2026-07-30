// Decompiled with JetBrains decompiler
// Type: BuffControlRoomLightEventComponent
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using GameFramework;
using TPS.RunTime;
using TPS.RunTime.GameEvent;

#nullable disable
public class BuffControlRoomLightEventComponent : BuffComponentBase
{
  public override void OnAwake(int uid)
  {
  }

  public override IComponent Copy()
  {
    return (IComponent) ReferencePool.Acquire<BuffControlRoomLightEventComponent>();
  }

  public override bool OnEnter()
  {
    GameEventManager.AddGameEvent<GameEventTrunOnTheLight>((BaseUnit) Singleton<CharacterManager>.GetInstance().Character);
    return true;
  }

  public override bool OnExit()
  {
    GameEventManager.RemoveGameEvent<GameEventTrunOnTheLight>((BaseUnit) Singleton<CharacterManager>.GetInstance().Character);
    return true;
  }
}
